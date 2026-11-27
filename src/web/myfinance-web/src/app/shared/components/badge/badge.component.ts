import { Component, computed, input } from '@angular/core';

export type VarianteBadge = 'neutro' | 'destaque' | 'receita' | 'despesa' | 'aviso';

const VARIANTES: Record<VarianteBadge, string> = {
  neutro: 'bg-superficie-alta text-conteudo-suave border-borda',
  destaque: 'bg-destaque-suave text-destaque border-destaque/20',
  receita: 'bg-receita/10 text-receita border-receita/20',
  despesa: 'bg-despesa/10 text-despesa border-despesa/20',
  aviso: 'bg-[#FFD180]/10 text-[#FFD180] border-[#FFD180]/20',
};

@Component({
  selector: 'app-badge',
  host: { '[class]': 'classes()' },
  template: `
    @if (ponto()) {
      <span class="size-1.5 rounded-full bg-current" aria-hidden="true"></span>
    }
    <ng-content />
  `,
})
export class BadgeComponent {
  readonly variante = input<VarianteBadge>('neutro');
  readonly ponto = input(false);

  protected readonly classes = computed(
    () =>
      `inline-flex items-center gap-1.5 rounded-full border px-2.5 py-0.5 text-xs font-medium whitespace-nowrap ${VARIANTES[this.variante()]}`,
  );
}
