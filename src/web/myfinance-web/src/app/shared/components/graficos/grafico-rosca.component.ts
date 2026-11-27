import { Component, computed, input } from '@angular/core';
import { ChartData, ChartOptions, TooltipItem } from 'chart.js';
import { BaseChartDirective } from 'ng2-charts';
import { CORES_GRAFICO } from '../../../core/config/graficos';
import { formatarMoedaBrl } from '../../../core/utils/moeda';
import { MoedaBrlPipe } from '../../pipes/moeda-brl.pipe';
import { PercentualPipe } from '../../pipes/percentual.pipe';

export interface FatiaRosca {
  rotulo: string;
  valor: number;
  cor: string;
}

/** Rosca com total no centro e legenda em HTML (acessível e com valores). */
@Component({
  selector: 'app-grafico-rosca',
  imports: [BaseChartDirective, MoedaBrlPipe, PercentualPipe],
  host: { class: 'block' },
  template: `
    <div class="relative mx-auto" [style.height.px]="altura()" [style.max-width.px]="altura()">
      <canvas baseChart type="doughnut" [data]="dados()" [options]="opcoes" [attr.aria-label]="descricao()" role="img"></canvas>
      <div class="pointer-events-none absolute inset-0 flex flex-col items-center justify-center">
        <span class="text-xs text-conteudo-suave">{{ rotuloTotal() }}</span>
        <span class="tabular mt-0.5 text-lg font-semibold text-conteudo">{{ total() | moedaBrl }}</span>
      </div>
    </div>

    <ul class="mt-5 flex flex-col gap-2.5">
      @for (fatia of fatiasLegenda(); track fatia.rotulo) {
        <li class="flex items-center gap-3 text-sm">
          <span class="size-2.5 shrink-0 rounded-full" [style.background-color]="fatia.cor" aria-hidden="true"></span>
          <span class="min-w-0 flex-1 truncate text-conteudo-suave">{{ fatia.rotulo }}</span>
          <span class="tabular font-medium text-conteudo">{{ fatia.valor | moedaBrl }}</span>
          <span class="tabular w-12 text-right text-xs text-conteudo-suave">{{ fatia.percentual | percentual }}</span>
        </li>
      }
    </ul>
  `,
})
export class GraficoRoscaComponent {
  readonly fatias = input.required<FatiaRosca[]>();
  readonly rotuloTotal = input('Total');
  readonly altura = input(200);
  readonly limiteLegenda = input(6);
  readonly descricao = input('Gráfico de rosca');

  protected readonly total = computed(() => this.fatias().reduce((s, f) => s + f.valor, 0));

  protected readonly fatiasLegenda = computed(() => {
    const total = this.total();
    return this.fatias()
      .slice(0, this.limiteLegenda())
      .map((f) => ({ ...f, percentual: total ? (f.valor / total) * 100 : 0 }));
  });

  protected readonly opcoes: ChartOptions<'doughnut'> = {
    cutout: '74%',
    plugins: {
      legend: { display: false },
      tooltip: {
        callbacks: {
          label: (ctx: TooltipItem<'doughnut'>) => ` ${ctx.label}: ${formatarMoedaBrl(ctx.parsed)}`,
        },
      },
    },
  };

  protected readonly dados = computed<ChartData<'doughnut'>>(() => ({
    labels: this.fatias().map((f) => f.rotulo),
    datasets: [
      {
        data: this.fatias().map((f) => f.valor),
        backgroundColor: this.fatias().map((f) => f.cor),
        borderColor: CORES_GRAFICO.superficie,
        borderWidth: 3,
        hoverOffset: 6,
        borderRadius: 4,
      },
    ],
  }));
}
