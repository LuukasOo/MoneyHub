import { Component, computed, input } from '@angular/core';
import { ChartData, ChartOptions } from 'chart.js';
import { BaseChartDirective } from 'ng2-charts';
import { opcoesCartesianas } from '../../../core/config/graficos';

export interface SerieBarras {
  rotulo: string;
  valores: number[];
  cor: string;
}

/** Barras agrupadas (ex.: receitas x despesas) ou empilhadas. */
@Component({
  selector: 'app-grafico-barras',
  imports: [BaseChartDirective],
  host: { class: 'block' },
  template: `
    @if (mostrarLegenda()) {
      <ul class="mb-4 flex flex-wrap gap-x-5 gap-y-2 text-xs text-conteudo-suave">
        @for (serie of series(); track serie.rotulo) {
          <li class="flex items-center gap-2">
            <span class="size-2 rounded-full" [style.background-color]="serie.cor" aria-hidden="true"></span>
            {{ serie.rotulo }}
          </li>
        }
      </ul>
    }
    <div class="relative" [style.height.px]="altura()">
      <canvas baseChart type="bar" [data]="dados()" [options]="opcoes()" [attr.aria-label]="descricao()" role="img"></canvas>
    </div>
  `,
})
export class GraficoBarrasComponent {
  readonly rotulos = input.required<string[]>();
  readonly series = input.required<SerieBarras[]>();
  readonly empilhado = input(false);
  readonly mostrarLegenda = input(true);
  readonly altura = input(260);
  readonly descricao = input('Gráfico de barras');

  protected readonly opcoes = computed<ChartOptions<'bar'>>(() => {
    const opcoes = opcoesCartesianas<'bar'>({
      datasets: { bar: { borderRadius: 6, borderSkipped: false, maxBarThickness: 28, categoryPercentage: 0.6, barPercentage: 0.85 } },
    });
    if (this.empilhado() && opcoes.scales) {
      opcoes.scales['x'] = { ...opcoes.scales['x'], stacked: true };
      opcoes.scales['y'] = { ...opcoes.scales['y'], stacked: true };
    }
    return opcoes;
  });

  protected readonly dados = computed<ChartData<'bar'>>(() => ({
    labels: this.rotulos(),
    datasets: this.series().map((s) => ({
      label: s.rotulo,
      data: s.valores,
      backgroundColor: s.cor,
      hoverBackgroundColor: s.cor,
    })),
  }));
}
