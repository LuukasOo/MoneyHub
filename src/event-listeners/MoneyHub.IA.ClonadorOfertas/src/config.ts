export interface Config {
  apiBaseUrl: string;
  gruposOrigem: Set<string>;
  mattWord?: string;
  mattTool?: string;
  linkAfiliadoReferencia?: string;
  categoriaId?: number;
  authDir: string;
  numeroPareamento?: string;
  idadeMaximaMensagemSegundos: number;
  logLevel: string;
}

function texto(nome: string): string | undefined {
  const valor = process.env[nome]?.trim();
  return valor ? valor : undefined;
}

function inteiro(nome: string, padrao: number): number {
  const valor = texto(nome);
  if (valor === undefined) return padrao;
  const numero = Number(valor);
  if (!Number.isInteger(numero) || numero <= 0) throw new Error(`${nome} deve ser um inteiro positivo.`);
  return numero;
}

export function carregarConfig(): Config {
  const grupos = (texto('GRUPOS_ORIGEM') ?? '')
    .split(/[,;\s]+/)
    .map((g) => g.trim())
    .filter((g) => g.length > 0);

  for (const grupo of grupos) {
    if (!grupo.endsWith('@g.us')) throw new Error(`GRUPOS_ORIGEM: '${grupo}' não é um JID de grupo (termina com @g.us).`);
  }

  const apiBaseUrl = texto('MONEYHUB_API_URL') ?? 'http://localhost:5208/';

  return {
    apiBaseUrl: apiBaseUrl.endsWith('/') ? apiBaseUrl : `${apiBaseUrl}/`,
    gruposOrigem: new Set(grupos),
    mattWord: texto('ML_MATT_WORD'),
    mattTool: texto('ML_MATT_TOOL'),
    linkAfiliadoReferencia: texto('ML_LINK_AFILIADO'),
    categoriaId: texto('ML_CATEGORIA_ID') === undefined ? undefined : inteiro('ML_CATEGORIA_ID', 0),
    authDir: texto('WHATSAPP_AUTH_DIR') ?? './auth',
    numeroPareamento: texto('WHATSAPP_NUMERO_PAREAMENTO')?.replace(/\D/g, ''),
    idadeMaximaMensagemSegundos: inteiro('IDADE_MAXIMA_MENSAGEM_MINUTOS', 10) * 60,
    logLevel: texto('LOG_LEVEL') ?? 'info',
  };
}
