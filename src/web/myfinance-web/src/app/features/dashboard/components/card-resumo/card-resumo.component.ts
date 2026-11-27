import { Component, computed, input } from '@angular/core';
import { LucideDynamicIcon } from '@lucide/angular';
import { CardComponent } from '../../../../shared/components/card/card.component';
import { MoedaBrlPipe } from '../../../../shared/pipes/moeda-brl.pipe';
import { PercentualPipe } from '../../../../shared/pipes/percentual.pipe';

/** Card de indicador com valor e variação em relação ao mês anterior. */
@Component({
  selector: 'app-card-resumo',
  imports: [CardComponent, LucideDynamicIcon, MoedaBrlPipe, PercentualPipe],
  host: { class: 'block min-w-0' },
  template: `
    <app-card interativo class="h-full">
      <div class="flex items-start justify-between gap-3">
        <p class="text-sm font-medium text-conteudo-suave">{{ rotulo() }}</p>
        <span
          class="flex size-10 items-center justify-center rounded-xl"
          [class]="destacado() ? 'bg-destaque-suave text-destaque' : 'bg-superficie-alta text-conteudo-suave'"
          aria-hidden="true"
        >
          <svg [lucideIcon]="icone()" [size]="20"></svg>
        </span>
      </div>
      <p class="tabular mt-3 text-2xl font-semibold tracking-tight" [class]="corValor()">
        {{ valor() | moedaBrl }}
      </p>
      <div class="mt-3 flex items-center gap-2 text-xs">
        @if (variacao() !== null) {
          <span
            class="inline-flex items-center gap-1 rounded-full px-2 py-0.5 font-medium"
            [class]="positivo() ? 'bg-receita/10 text-receita' : 'bg-despesa/10 text-despesa'"
          >
            <svg [lucideIcon]="(variacao() ?? 0) >= 0 ? 'trending-up' : 'trending-down'" [size]="14" aria-hidden="true"></svg>
            {{ variacao() | percentual: true }}
          </span>
          <span class="text-conteudo-suave">vs. mês anterior</span>
        } @else {
          <span class="text-conteudo-suave">Sem dados do mês anterior</span>
        }
      </div>
    </app-card>
  `,
})
export class CardResumoComponent {
  readonly rotulo = input.required<string>();
  readonly valor = input.required<number>();
  readonly icone = input.required<string>();
  readonly variacao = input<number | null>(null);
  /** Quando verdadeiro, aumento é ruim (ex.: despesas). */
  readonly invertido = input(false);
  readonly destacado = input(false);
  readonly tom = input<'neutro' | 'receita' | 'despesa'>('neutro');

  protected readonly positivo = computed(() => {
    const v = this.variacao() ?? 0;
    return this.invertido() ? v <= 0 : v >= 0;
  });

  protected readonly corValor = computed(
    () => ({ neutro: 'text-conteudo', receita: 'text-receita', despesa: 'text-despesa' })[this.tom()],
  );
}
