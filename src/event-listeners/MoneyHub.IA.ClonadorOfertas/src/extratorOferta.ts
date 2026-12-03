export interface OfertaExtraida {
  nome?: string;
  preco: number;
  precoOriginal?: number;
  descontoPercentual?: number;
}

const REGEX_PRECO = /R\$\s*(\d{1,3}(?:\.\d{3})+(?:,\d{1,2})?|\d+(?:,\d{1,2})?)/gi;
const REGEX_URL = /(?:https?:\/\/|www\.)\S+|\b(?:meli\.la|mercadolivre\.com(?:\.br)?)\/\S+/gi;
// Linhas com esses termos trazem valores que não são o preço do produto (cupom, frete, parcela...)
const REGEX_LINHA_SEM_PRECO = /cupom|frete|acima de|\boff\b|economi|cashback|parcela|\d+\s*x\s*(de\s*)?R\$|\d+\s*x\s*sem juros/i;
const REGEX_PREFIXO_ORIGINAL = /(\bde\b|\bantes\b|\bera\b|❌|~)\s*:?\s*$/i;
const REGEX_PREFIXO_FINAL = /(\bpor\b|\bapenas\b|\bsó\b|\bhoje\b|\bagora\b|✅|🔥|💰|💵|💸)\s*:?\s*$/iu;
const REGEX_LINHA_ORIGINAL = /^\W*(de|antes|era)\b|❌|^~/iu;
const REGEX_LINHA_FINAL = /^\W*(por|apenas|só|hoje|agora)\b|✅/iu;
// Chamadas para ação, avisos e cabeçalhos que não são o nome do produto
const REGEX_NAO_E_NOME =
  /\b(compre|comprar|link|aproveite|corre|cupom|frete|sujeit[ao]|grupo|clique|acesse|vendido por|loja oficial|estoque|promo[çc][aã]o|oferta|achadinho|imperd[ií]vel|desconto|garanta|resgate|pix)\b/i;

export function converterPreco(valor: string): number {
  return Number(valor.replace(/\./g, '').replace(',', '.'));
}

function limparLinha(linha: string): string {
  return linha
    .replace(REGEX_URL, ' ')
    .replace(/[\p{Extended_Pictographic}\u{FE0F}\u{200D}\u{20E3}]/gu, ' ')
    .replace(/[*_~`]/g, ' ')
    .replace(/\s+/g, ' ')
    .replace(/^[\s\-–—:|•·>]+|[\s\-–—:|•·]+$/g, '')
    .trim();
}

function extrairNome(linhas: string[]): string | undefined {
  const candidatos = linhas
    .filter((linha) => !/R\$/i.test(linha))
    .map(limparLinha)
    .filter((linha) => {
      const letras = linha.match(/\p{L}/gu)?.length ?? 0;
      return letras >= 8 && linha.split(' ').length >= 2 && !REGEX_NAO_E_NOME.test(linha);
    });

  if (candidatos.length === 0) return undefined;

  // Nomes de produto costumam ser a linha descritiva mais longa da mensagem
  return candidatos.reduce((maior, atual) => (atual.length > maior.length ? atual : maior)).slice(0, 200);
}

/**
 * Extrai nome e preços de uma mensagem de oferta em texto livre.
 * Retorna undefined quando não encontra o preço.
 */
export function extrairOferta(texto: string): OfertaExtraida | undefined {
  const linhas = texto.split(/\r?\n/).map((l) => l.trim()).filter((l) => l.length > 0);

  const finais: number[] = [];
  const originais: number[] = [];
  const semRotulo: number[] = [];

  for (const linha of linhas) {
    if (REGEX_LINHA_SEM_PRECO.test(linha)) continue;

    let inicioTrecho = 0;
    for (const match of linha.matchAll(REGEX_PRECO)) {
      const valor = converterPreco(match[1]);
      const prefixo = linha.slice(inicioTrecho, match.index);
      inicioTrecho = match.index + match[0].length;

      if (!(valor > 0)) continue;

      if (REGEX_PREFIXO_ORIGINAL.test(prefixo) || (REGEX_LINHA_ORIGINAL.test(prefixo) && !REGEX_PREFIXO_FINAL.test(prefixo))) {
        originais.push(valor);
      } else if (REGEX_PREFIXO_FINAL.test(prefixo) || REGEX_LINHA_FINAL.test(prefixo)) {
        finais.push(valor);
      } else {
        semRotulo.push(valor);
      }
    }
  }

  let preco: number | undefined;
  if (finais.length > 0) preco = finais[0];
  else if (semRotulo.length > 0) preco = Math.min(...semRotulo);

  if (preco === undefined) return undefined;

  const candidatosOriginal = [...originais, ...(finais.length === 0 ? semRotulo : [])].filter((v) => v > preco);
  const precoOriginal = candidatosOriginal.length > 0 ? Math.max(...candidatosOriginal) : undefined;

  let descontoPercentual: number | undefined;
  if (precoOriginal !== undefined) {
    const desconto = Math.round((1 - preco / precoOriginal) * 100);
    if (desconto >= 1 && desconto <= 99) descontoPercentual = desconto;
  }

  return { nome: extrairNome(linhas), preco, precoOriginal, descontoPercentual };
}
