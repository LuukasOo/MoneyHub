import { ChartOptions } from 'chart.js';
import { provideCharts, withDefaultRegisterables } from 'ng2-charts';
import { formatarMoedaBrl } from '../utils/moeda';

/** Cores do tema replicadas para o canvas (Chart.js não lê variáveis CSS). */
export const CORES_GRAFICO = {
  destaque: '#F59E4B',
  destaqueTranslucido: 'rgba(245, 158, 75, 0.12)',
  receita: '#6FCF97',
  despesa: '#E57373',
  texto: '#A1A1AA',
  textoForte: '#F4F4F5',
  grade: 'rgba(42, 42, 47, 0.8)',
  superficie: '#18181B',
  tooltip: '#1F1F23',
  borda: '#2A2A2F',
} as const;

/**
 * Registra o Chart.js com o tema escuro. Usado nos providers das rotas que têm
 * gráficos, para manter o Chart.js fora do bundle inicial.
 */
export function provideGraficos() {
  return provideCharts(withDefaultRegisterables(), {
    defaults: {
      color: CORES_GRAFICO.texto,
      borderColor: CORES_GRAFICO.grade,
      font: { family: "'Inter Variable', Inter, system-ui, sans-serif", size: 12 },
      maintainAspectRatio: false,
      responsive: true,
      animation: { duration: 500 },
      plugins: {
        legend: {
          labels: { usePointStyle: true, pointStyle: 'circle', boxWidth: 8, boxHeight: 8, padding: 16 },
        },
        tooltip: {
          backgroundColor: CORES_GRAFICO.tooltip,
          borderColor: CORES_GRAFICO.borda,
          borderWidth: 1,
          titleColor: CORES_GRAFICO.textoForte,
          bodyColor: CORES_GRAFICO.texto,
          padding: 12,
          cornerRadius: 10,
          boxPadding: 6,
          usePointStyle: true,
        },
      },
    },
  });
}

/** Opções comuns para gráficos cartesianos com eixo Y monetário. */
export function opcoesCartesianas<T extends 'line' | 'bar'>(extra: ChartOptions<T> = {} as ChartOptions<T>): ChartOptions<T> {
  const base = {
    interaction: { mode: 'index', intersect: false },
    scales: {
      x: {
        grid: { display: false },
        border: { display: false },
        ticks: { color: CORES_GRAFICO.texto },
      },
      y: {
        grid: { color: CORES_GRAFICO.grade },
        border: { display: false },
        ticks: {
          color: CORES_GRAFICO.texto,
          maxTicksLimit: 5,
          callback: (valor: string | number) => formatarMoedaBrl(Number(valor), 'compacto'),
        },
      },
    },
    plugins: {
      legend: { display: false },
      tooltip: {
        callbacks: {
          label: (ctx: { dataset: { label?: string }; parsed: { y: number | null } }) =>
            ` ${ctx.dataset.label ?? ''}: ${formatarMoedaBrl(ctx.parsed.y ?? 0)}`,
        },
      },
    },
  } as unknown as ChartOptions<T>;
  return mesclar(base, extra);
}

function mesclar<T>(base: T, extra: T): T {
  if (typeof base !== 'object' || base === null || typeof extra !== 'object' || extra === null) {
    return (extra ?? base) as T;
  }
  const resultado: Record<string, unknown> = { ...(base as Record<string, unknown>) };
  for (const [chave, valor] of Object.entries(extra as Record<string, unknown>)) {
    const atual = resultado[chave];
    resultado[chave] =
      valor && typeof valor === 'object' && !Array.isArray(valor) && atual && typeof atual === 'object'
        ? mesclar(atual, valor)
        : valor;
  }
  return resultado as T;
}
