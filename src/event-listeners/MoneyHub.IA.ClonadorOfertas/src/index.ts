import { pino } from 'pino';
import { clonarOferta } from './clonador.ts';
import { carregarConfig } from './config.ts';
import { desembrulharUrl, lerIdentificacaoAfiliado, resolverPaginaHttp, type IdentificacaoAfiliado } from './mercadoLivre.ts';
import { MoneyHubApi } from './moneyHubApi.ts';
import { iniciarWhatsApp } from './whatsapp.ts';

const config = carregarConfig();
const logger = pino({ level: config.logLevel });

async function obterIdentificacaoAfiliado(): Promise<IdentificacaoAfiliado | undefined> {
  if (config.mattWord && config.mattTool) return { mattWord: config.mattWord, mattTool: config.mattTool };
  if (!config.linkAfiliadoReferencia) return undefined;

  // O link do Gerador de links pode vir encurtado (mercadolivre.com/sec/...): os parâmetros aparecem nos redirecionamentos
  const direto = lerIdentificacaoAfiliado(config.linkAfiliadoReferencia);
  if (direto) return direto;
  const pagina = await resolverPaginaHttp(config.linkAfiliadoReferencia);
  return [...(pagina.redirecionamentos ?? []), pagina.urlFinal]
    .flatMap((u) => desembrulharUrl(u))
    .map(lerIdentificacaoAfiliado)
    .find((id) => id !== undefined);
}

const afiliado = await obterIdentificacaoAfiliado();
if (!afiliado && config.gruposOrigem.size > 0) {
  logger.fatal('Configure ML_MATT_WORD e ML_MATT_TOOL (ou ML_LINK_AFILIADO com um link gerado no painel de afiliados).');
  process.exit(1);
}

if (config.gruposOrigem.size === 0)
  logger.warn('GRUPOS_ORIGEM vazio: nenhuma oferta será clonada. Use a lista de grupos abaixo para escolher os JIDs.');
else logger.info({ afiliado, grupos: [...config.gruposOrigem] }, 'Clonador de ofertas iniciado.');

const api = new MoneyHubApi(config.apiBaseUrl);
let fila = Promise.resolve();

await iniciarWhatsApp(config, logger, (mensagem) => {
  // Uma oferta por vez: evita rajadas na API e no Mercado Livre
  fila = fila.then(async () => {
    try {
      const resultado = await clonarOferta(mensagem.texto, {
        afiliado: afiliado!,
        categoriaId: config.categoriaId,
        cadastrar: (o) => api.cadastrarOferta(o),
      });
      if (resultado.status === 'ignorada') logger.info({ grupo: mensagem.grupoId, motivo: resultado.motivo, texto: mensagem.texto.slice(0, 300) }, 'Mensagem ignorada.');
      else logger.info({ grupo: mensagem.grupoId, status: resultado.status, oferta: resultado.oferta }, `Oferta ${resultado.status}.`);
    } catch (erro) {
      logger.error({ err: erro, grupo: mensagem.grupoId, mensagem: mensagem.id }, 'Falha ao clonar oferta.');
    }
  });
});
