const FORMATADOR = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' });
const FORMATADOR_COMPACTO = new Intl.NumberFormat('pt-BR', {
  style: 'currency',
  currency: 'BRL',
  notation: 'compact',
  maximumFractionDigits: 1,
});

export type ModoMoeda = 'padrao' | 'sinal' | 'compacto';

/**
 * Formata em Real brasileiro (`R$ 1.234,56`).
 * - `sinal`: prefixa `+` ou `−` (útil em listas de transações)
 * - `compacto`: `R$ 12,5 mil` (eixos de gráficos)
 */
export function formatarMoedaBrl(valor: number, modo: ModoMoeda = 'padrao'): string {
  // Intl usa espaço não separável após "R$"; trocamos por espaço comum para leitura consistente.
  const normalizar = (texto: string) => texto.replace(/\u00a0/g, ' ');
  if (modo === 'compacto') return normalizar(FORMATADOR_COMPACTO.format(valor));
  const texto = normalizar(FORMATADOR.format(Math.abs(valor)));
  if (modo === 'sinal') return `${valor < 0 ? '−' : '+'} ${texto}`;
  return valor < 0 ? `-${texto}` : texto;
}
