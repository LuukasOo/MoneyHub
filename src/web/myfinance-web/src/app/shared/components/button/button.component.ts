import { Component, booleanAttribute, computed, input } from '@angular/core';
import { LucideDynamicIcon } from '@lucide/angular';

export type VarianteBotao = 'primario' | 'secundario' | 'fantasma' | 'perigo';
export type TamanhoBotao = 'sm' | 'md' | 'lg';

const VARIANTES: Record<VarianteBotao, string> = {
  primario: 'bg-destaque text-[#1a1208] hover:bg-destaque-escuro shadow-sm',
  secundario: 'bg-superficie-alta text-conteudo border border-borda hover:border-[#3a3a41] hover:bg-[#26262b]',
  fantasma: 'text-conteudo-suave hover:text-conteudo hover:bg-superficie-alta',
  perigo: 'bg-despesa/12 text-despesa border border-despesa/25 hover:bg-despesa/20',
};

const TAMANHOS: Record<TamanhoBotao, string> = {
  sm: 'h-9 px-3 text-sm gap-1.5 rounded-[10px]',
  md: 'h-11 px-4 text-sm gap-2 rounded-controle',
  lg: 'h-12 px-5 text-base gap-2 rounded-controle',
};

const TAMANHOS_ICONE: Record<TamanhoBotao, string> = {
  sm: 'size-9 rounded-[10px]',
  md: 'size-11 rounded-controle',
  lg: 'size-12 rounded-controle',
};

/**
 * Botão do design system. Use em `<button>` ou `<a>`:
 * `<button appBotao variante="primario" icone="plus">Nova</button>`
 */
@Component({
  selector: 'button[appBotao], a[appBotao]',
  imports: [LucideDynamicIcon],
  host: {
    '[class]': 'classes()',
    '[attr.aria-busy]': 'carregando() || null',
  },
  template: `
    @if (carregando()) {
      <span
        class="size-4 animate-spin rounded-full border-2 border-current border-r-transparent"
        aria-hidden="true"
      ></span>
    } @else if (icone(); as nomeIcone) {
      <svg [lucideIcon]="nomeIcone" [size]="tamanho() === 'sm' ? 16 : 18" aria-hidden="true"></svg>
    }
    <ng-content />
  `,
})
export class ButtonComponent {
  readonly variante = input<VarianteBotao>('primario');
  readonly tamanho = input<TamanhoBotao>('md');
  readonly icone = input<string>();
  readonly carregando = input(false, { transform: booleanAttribute });
  /** Botão quadrado só com ícone. Exige `aria-label` no elemento. */
  readonly apenasIcone = input(false, { transform: booleanAttribute });
  readonly larguraTotal = input(false, { transform: booleanAttribute });

  protected readonly classes = computed(() =>
    [
      'inline-flex items-center justify-center font-medium whitespace-nowrap select-none',
      'transition-[background-color,border-color,color,opacity,transform] duration-150',
      'active:scale-[0.98] disabled:opacity-50 disabled:pointer-events-none',
      'focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-destaque',
      VARIANTES[this.variante()],
      this.apenasIcone() ? TAMANHOS_ICONE[this.tamanho()] : TAMANHOS[this.tamanho()],
      this.larguraTotal() ? 'w-full' : '',
      this.carregando() ? 'pointer-events-none opacity-80' : '',
    ].join(' '),
  );
}
