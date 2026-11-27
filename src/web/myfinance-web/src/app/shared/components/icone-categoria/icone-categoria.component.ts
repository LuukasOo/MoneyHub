import { Component, computed, input } from '@angular/core';
import { LucideDynamicIcon } from '@lucide/angular';

const TAMANHOS = {
  sm: { caixa: 'size-8 rounded-[10px]', icone: 16 },
  md: { caixa: 'size-10 rounded-xl', icone: 18 },
  lg: { caixa: 'size-12 rounded-2xl', icone: 22 },
} as const;

/** Ícone dentro de um quadrado arredondado tingido com a cor da categoria. */
@Component({
  selector: 'app-icone-categoria',
  imports: [LucideDynamicIcon],
  host: { class: 'inline-flex shrink-0' },
  template: `
    <span
      class="inline-flex items-center justify-center"
      [class]="estilo().caixa"
      [style.background-color]="fundo()"
      [style.color]="cor()"
      aria-hidden="true"
    >
      <svg [lucideIcon]="icone()" [size]="estilo().icone"></svg>
    </span>
  `,
})
export class IconeCategoriaComponent {
  readonly icone = input.required<string>();
  readonly cor = input('#F59E4B');
  readonly tamanho = input<keyof typeof TAMANHOS>('md');

  protected readonly estilo = computed(() => TAMANHOS[this.tamanho()]);
  /** Cor com ~12% de opacidade (sufixo alfa em hexadecimal). */
  protected readonly fundo = computed(() => `${this.cor()}1F`);
}
