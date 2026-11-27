import { Component } from '@angular/core';
import { CampoBase } from '../../forms/campo-base';

/** Interruptor acessível (role="switch") integrado a Reactive Forms. */
@Component({
  selector: 'app-toggle',
  host: { class: 'block' },
  template: `
    <div class="flex items-center justify-between gap-4">
      <div class="min-w-0">
        <label [for]="campoId()" class="block cursor-pointer text-sm font-medium text-conteudo">{{ rotulo() }}</label>
        @if (dica()) {
          <p [id]="campoId() + '-dica'" class="mt-0.5 text-xs text-conteudo-suave">{{ dica() }}</p>
        }
      </div>
      <button
        type="button"
        role="switch"
        [id]="campoId()"
        [attr.aria-checked]="!!valor()"
        [attr.aria-describedby]="dica() ? campoId() + '-dica' : null"
        [disabled]="desabilitado()"
        (click)="alternar()"
        class="relative inline-flex h-6 w-11 shrink-0 items-center rounded-full border transition-colors duration-200 disabled:opacity-50"
        [class]="valor() ? 'border-destaque bg-destaque' : 'border-borda bg-superficie-alta'"
      >
        <span
          class="inline-block size-4 rounded-full shadow-sm transition-transform duration-200"
          [class]="valor() ? 'translate-x-6 bg-fundo' : 'translate-x-1 bg-conteudo-suave'"
        ></span>
      </button>
    </div>
  `,
})
export class ToggleComponent extends CampoBase<boolean> {
  protected alternar(): void {
    this.emitir(!this.valor());
    this.tocar();
  }
}
