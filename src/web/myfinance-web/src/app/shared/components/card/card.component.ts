import { Component, booleanAttribute, computed, input } from '@angular/core';

/**
 * Superfície padrão. Título e subtítulo são opcionais; ações do cabeçalho
 * podem ser projetadas com o atributo `card-acoes`.
 */
@Component({
  selector: 'app-card',
  host: { '[class]': 'classes()' },
  template: `
    @if (titulo()) {
      <header class="mb-5 flex items-start justify-between gap-3" [class.px-5]="semPadding()" [class.pt-5]="semPadding()">
        <div class="min-w-0">
          <h2 class="text-base font-semibold text-conteudo">{{ titulo() }}</h2>
          @if (subtitulo()) {
            <p class="mt-0.5 text-sm text-conteudo-suave">{{ subtitulo() }}</p>
          }
        </div>
        <ng-content select="[card-acoes]" />
      </header>
    }
    <ng-content />
  `,
})
export class CardComponent {
  readonly titulo = input<string>();
  readonly subtitulo = input<string>();
  readonly semPadding = input(false, { transform: booleanAttribute });
  readonly interativo = input(false, { transform: booleanAttribute });

  protected readonly classes = computed(() =>
    [
      // min-w-0 evita que o conteúdo (gráficos, textos longos) alargue a coluna do grid
      'flex min-w-0 flex-col rounded-card border border-borda bg-superficie shadow-suave',
      this.semPadding() ? '' : 'p-5 sm:p-6',
      this.interativo() ? 'transition-colors duration-200 hover:border-[#3a3a41]' : '',
    ].join(' '),
  );
}
