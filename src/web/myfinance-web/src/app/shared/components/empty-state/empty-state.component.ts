import { Component, booleanAttribute, input } from '@angular/core';
import { LucideDynamicIcon } from '@lucide/angular';

@Component({
  selector: 'app-empty-state',
  imports: [LucideDynamicIcon],
  host: { class: 'flex flex-col items-center justify-center text-center', '[class]': 'compacto() ? "py-8 px-4" : "py-14 px-6"' },
  template: `
    <div
      class="mb-4 flex items-center justify-center rounded-2xl border border-borda bg-superficie-alta text-destaque"
      [class]="compacto() ? 'size-11' : 'size-14'"
      aria-hidden="true"
    >
      <svg [lucideIcon]="icone()" [size]="compacto() ? 20 : 26"></svg>
    </div>
    <h3 class="text-base font-semibold text-conteudo">{{ titulo() }}</h3>
    @if (descricao()) {
      <p class="mt-1.5 max-w-sm text-sm text-conteudo-suave">{{ descricao() }}</p>
    }
    <div class="mt-5 empty:hidden">
      <ng-content />
    </div>
  `,
})
export class EmptyStateComponent {
  readonly icone = input('inbox');
  readonly titulo = input.required<string>();
  readonly descricao = input<string>();
  readonly compacto = input(false, { transform: booleanAttribute });
}
