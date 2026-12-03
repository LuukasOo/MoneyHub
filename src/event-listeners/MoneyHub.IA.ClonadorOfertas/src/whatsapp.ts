import { mkdir } from 'node:fs/promises';
import makeWASocket, {
  Browsers,
  DisconnectReason,
  fetchLatestBaileysVersion,
  normalizeMessageContent,
  useMultiFileAuthState,
  type WAMessage,
} from 'baileys';
import type { Logger } from 'pino';
import qrcode from 'qrcode-terminal';
import type { Config } from './config.ts';

export interface MensagemDeGrupo {
  id: string;
  grupoId: string;
  texto: string;
}

const MAX_IDS_LEMBRADOS = 2_000;

function extrairTexto(mensagem: WAMessage): string | undefined {
  const conteudo = normalizeMessageContent(mensagem.message);
  const texto =
    conteudo?.conversation ??
    conteudo?.extendedTextMessage?.text ??
    conteudo?.imageMessage?.caption ??
    conteudo?.videoMessage?.caption ??
    conteudo?.documentMessage?.caption;
  return texto?.trim() ? texto : undefined;
}

/** Conecta ao WhatsApp, reconecta quando cai e entrega as mensagens novas dos grupos de origem. */
export async function iniciarWhatsApp(
  config: Config,
  logger: Logger,
  aoReceber: (mensagem: MensagemDeGrupo) => void,
): Promise<void> {
  await mkdir(config.authDir, { recursive: true });
  const { state, saveCreds } = await useMultiFileAuthState(config.authDir);
  const { version } = await fetchLatestBaileysVersion();
  const idsProcessados = new Set<string>();
  let tentativas = 0;

  const conectar = () => {
    const sock = makeWASocket({
      version,
      auth: state,
      logger: logger.child({ modulo: 'baileys' }, { level: 'warn' }),
      browser: Browsers.ubuntu('MoneyHub'),
      markOnlineOnConnect: false,
      syncFullHistory: false,
    });
    let pareamentoSolicitado = false;

    sock.ev.on('creds.update', saveCreds);

    sock.ev.on('connection.update', async ({ connection, lastDisconnect, qr }) => {
      if (qr) {
        if (config.numeroPareamento && !pareamentoSolicitado) {
          pareamentoSolicitado = true;
          const codigo = await sock.requestPairingCode(config.numeroPareamento);
          logger.info(`Código de pareamento: ${codigo} (WhatsApp > Aparelhos conectados > Conectar com número de telefone)`);
        } else if (!config.numeroPareamento) {
          logger.info('Escaneie o QR code em WhatsApp > Aparelhos conectados:');
          qrcode.generate(qr, { small: true });
        }
      }

      if (connection === 'open') {
        tentativas = 0;
        logger.info('Conectado ao WhatsApp.');
        await listarGrupos(sock, config, logger);
      }

      if (connection === 'close') {
        const status = (lastDisconnect?.error as { output?: { statusCode?: number } } | undefined)?.output?.statusCode;
        if (status === DisconnectReason.loggedOut) {
          logger.fatal(`Sessão desconectada pelo celular. Apague a pasta ${config.authDir} e conecte de novo.`);
          process.exit(1);
        }

        tentativas++;
        const espera = Math.min(60_000, 2_000 * tentativas);
        logger.warn({ status }, `Conexão fechada; reconectando em ${espera / 1000}s.`);
        setTimeout(conectar, espera);
      }
    });

    sock.ev.on('messages.upsert', ({ messages, type }) => {
      // 'append' é histórico/sincronização: só interessam mensagens novas
      if (type !== 'notify') return;

      const agora = Date.now() / 1000;
      for (const mensagem of messages) {
        const grupoId = mensagem.key.remoteJid;
        const id = mensagem.key.id;
        if (!grupoId || !id || mensagem.key.fromMe || !config.gruposOrigem.has(grupoId)) continue;
        if (agora - Number(mensagem.messageTimestamp ?? agora) > config.idadeMaximaMensagemSegundos) continue;

        const chave = `${grupoId}:${id}`;
        if (idsProcessados.has(chave)) continue;
        idsProcessados.add(chave);
        if (idsProcessados.size > MAX_IDS_LEMBRADOS) idsProcessados.delete(idsProcessados.values().next().value!);

        const texto = extrairTexto(mensagem);
        if (texto) aoReceber({ id, grupoId, texto });
      }
    });
  };

  conectar();
}

async function listarGrupos(sock: ReturnType<typeof makeWASocket>, config: Config, logger: Logger): Promise<void> {
  try {
    const grupos = Object.values(await sock.groupFetchAllParticipating());
    const linhas = grupos
      .sort((a, b) => (a.subject ?? '').localeCompare(b.subject ?? ''))
      .map((g) => `${config.gruposOrigem.has(g.id) ? '[escutando] ' : '            '}${g.id}  ${g.subject}`);
    logger.info(`Grupos da conta (${grupos.length}):\n${linhas.join('\n')}`);

    const faltando = [...config.gruposOrigem].filter((id) => !grupos.some((g) => g.id === id));
    if (faltando.length > 0) logger.warn(`A conta não participa destes grupos de GRUPOS_ORIGEM: ${faltando.join(', ')}`);
  } catch (erro) {
    logger.warn({ err: erro }, 'Não foi possível listar os grupos.');
  }
}
