import { Component, input } from '@angular/core';
import { LucideDynamicIcon } from '@lucide/angular';
import { ICONES_SELECIONAVEIS } from '../../../core/config/icones';
import { CampoBase } from '../../forms/campo-base';

/** Grade de ícones selecionáveis (radiogroup), integrada a Reactive Forms. */
@Component({
  selector: 'app-seletor-icone',
  imports: [LucideDynamicIcon],
  host: { class: 'block' },
  template: `
    <fieldset>
      <legend class="mb-1.5 text-sm font-medium text-conteudo">{{ rotulo() ?? 'Ícone' }}</legend>
      <div
        role="radiogroup"
        [attr.aria-label]="rotulo() ?? 'Ícone'"
        class="grid grid-cols-7 gap-1.5 sm:grid-cols-10"
        (keydown)="aoTeclar($event)"
      >
        @for (icone of icones(); track icone; let i = $index) {
          <button
            type="button"
            role="radio"
            [attr.aria-checked]="valor() === icone"
            [attr.aria-label]="icone"
            [tabindex]="valor() === icone || (!valor() && i === 0) ? 0 : -1"
            [disabled]="desabilitado()"
            class="flex aspect-square items-center justify-center rounded-[10px] border transition-colors duration-150"
            [class]="
              valor() === icone
                ? 'border-destaque/60 bg-destaque-suave text-destaque'
                : 'border-transparent bg-superficie-alta text-conteudo-suave hover:text-conteudo hover:border-borda'
            "
            [style.color]="valor() === icone ? cor() : null"
            (click)="selecionar(icone)"
          >
            <svg [lucideIcon]="icone" [size]="18" aria-hidden="true"></svg>
          </button>
        }
      </div>
    </fieldset>
  `,
})
export class SeletorIconeComponent extends CampoBase<string> {
  readonly icones = input<readonly string[]>(ICONES_SELECIONAVEIS);
  readonly cor = input<string>();

  protected selecionar(icone: string): void {
    this.emitir(icone);
    this.tocar();
  }

  /** Navegação por setas, como em um grupo de rádio nativo. */
  protected aoTeclar(evento: KeyboardEvent): void {
    const passos: Record<string, number> = { ArrowRight: 1, ArrowDown: 1, ArrowLeft: -1, ArrowUp: -1 };
    const passo = passos[evento.key];
    if (!passo) return;
    evento.preventDefault();
    const lista = this.icones();
    const atual = Math.max(0, lista.indexOf(this.valor() ?? ''));
    const proximo = lista[(atual + passo + lista.length) % lista.length];
    this.selecionar(proximo);
    const grupo = evento.currentTarget as HTMLElement;
    queueMicrotask(() => grupo.querySelector<HTMLButtonElement>('[aria-checked="true"]')?.focus());
  }
}
