import { Categoria, Conta, Transacao } from '../models';
import { chaveMes, deIso, MesReferencia } from './datas';

/** Valor com sinal: positivo para receitas, negativo para despesas. */
export function valorComSinal(t: Transacao): number {
  return t.tipo === 'receita' ? t.valor : -t.valor;
}

export function somar(transacoes: readonly Transacao[], tipo?: Transacao['tipo']): number {
  return transacoes
    .filter((t) => (tipo ? t.tipo === tipo : true))
    .reduce((total, t) => total + t.valor, 0);
}

export function efetivadas(transacoes: readonly Transacao[]): Transacao[] {
  return transacoes.filter((t) => t.status === 'efetivada');
}

export function doMes(transacoes: readonly Transacao[], chave: string): Transacao[] {
  return transacoes.filter((t) => chaveMes(t.data) === chave);
}

export function noPeriodo(transacoes: readonly Transacao[], inicio: Date, fim: Date): Transacao[] {
  const i = inicio.getTime();
  const f = fim.getTime();
  return transacoes.filter((t) => {
    const d = deIso(t.data).getTime();
    return d >= i && d <= f;
  });
}

/** Variação percentual entre dois valores. Retorna `null` quando não há base de comparação. */
export function variacaoPercentual(atual: number, anterior: number): number | null {
  if (anterior === 0) return null;
  return ((atual - anterior) / Math.abs(anterior)) * 100;
}

export interface ResumoMensal {
  mes: MesReferencia;
  receitas: number;
  despesas: number;
  economia: number;
}

export function resumoPorMes(transacoes: readonly Transacao[], meses: readonly MesReferencia[]): ResumoMensal[] {
  const validas = efetivadas(transacoes);
  return meses.map((mes) => {
    const doMesAtual = doMes(validas, mes.chave);
    const receitas = somar(doMesAtual, 'receita');
    const despesas = somar(doMesAtual, 'despesa');
    return { mes, receitas, despesas, economia: receitas - despesas };
  });
}

/**
 * Reconstrói o saldo das contas no fim de cada mês a partir do saldo atual,
 * desfazendo as transações efetivadas posteriores.
 */
export function evolucaoSaldo(
  contas: readonly Conta[],
  transacoes: readonly Transacao[],
  meses: readonly MesReferencia[],
): number[] {
  const idsContas = new Set(contas.map((c) => c.id));
  const saldoAtual = contas.reduce((total, c) => total + c.saldo, 0);
  const movimentos = efetivadas(transacoes).filter((t) => idsContas.has(t.contaId));

  return meses.map((mes) => {
    const fim = mes.fim.getTime();
    const posteriores = movimentos
      .filter((t) => deIso(t.data).getTime() > fim)
      .reduce((total, t) => total + valorComSinal(t), 0);
    return saldoAtual - posteriores;
  });
}

export interface GastoCategoria {
  categoria: Categoria;
  total: number;
  percentual: number;
}

export function gastosPorCategoria(
  transacoes: readonly Transacao[],
  categorias: readonly Categoria[],
): GastoCategoria[] {
  const despesas = efetivadas(transacoes).filter((t) => t.tipo === 'despesa');
  const totalGeral = somar(despesas);
  const porId = new Map<string, number>();
  for (const t of despesas) {
    porId.set(t.categoriaId, (porId.get(t.categoriaId) ?? 0) + t.valor);
  }
  return categorias
    .filter((c) => porId.has(c.id))
    .map((categoria) => {
      const total = porId.get(categoria.id) ?? 0;
      return { categoria, total, percentual: totalGeral ? (total / totalGeral) * 100 : 0 };
    })
    .sort((a, b) => b.total - a.total);
}
