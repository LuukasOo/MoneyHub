import { Component, computed, input } from '@angular/core';
import { ChartData, ChartOptions, ScriptableContext } from 'chart.js';
import { BaseChartDirective } from 'ng2-charts';
import { CORES_GRAFICO, opcoesCartesianas } from '../../../core/config/graficos';

/** Gráfico de área com preenchimento laranja translúcido. */
@Component({
  selector: 'app-grafico-linha',
  imports: [BaseChartDirective],
  host: { class: 'block relative' },
  template: `
    <div class="relative" [style.height.px]="altura()">
      <canvas baseChart type="line" [data]="dados()" [options]="opcoes" [attr.aria-label]="descricao()" role="img"></canvas>
    </div>
  `,
})
export class GraficoLinhaComponent {
  readonly rotulos = input.required<string[]>();
  readonly valores = input.required<number[]>();
  readonly rotuloSerie = input('Saldo');
  readonly altura = input(260);
  readonly descricao = input('Gráfico de linha');

  protected readonly opcoes: ChartOptions<'line'> = opcoesCartesianas<'line'>({
    elements: {
      line: { tension: 0.4, borderWidth: 2 },
      point: { radius: 0, hoverRadius: 5, hitRadius: 20 },
    },
  });

  protected readonly dados = computed<ChartData<'line'>>(() => ({
    labels: this.rotulos(),
    datasets: [
      {
        label: this.rotuloSerie(),
        data: this.valores(),
        borderColor: CORES_GRAFICO.destaque,
        pointBackgroundColor: CORES_GRAFICO.destaque,
        pointBorderColor: CORES_GRAFICO.superficie,
        pointHoverBorderWidth: 2,
        fill: true,
        backgroundColor: (ctx: ScriptableContext<'line'>) => {
          const { chart } = ctx;
          const area = chart.chartArea;
          if (!area) return CORES_GRAFICO.destaqueTranslucido;
          const gradiente = chart.ctx.createLinearGradient(0, area.top, 0, area.bottom);
          gradiente.addColorStop(0, 'rgba(245, 158, 75, 0.16)');
          gradiente.addColorStop(1, 'rgba(245, 158, 75, 0)');
          return gradiente;
        },
      },
    ],
  }));
}
