import { Component, computed, input } from '@angular/core';
import { LucideDynamicIcon } from '@lucide/angular';
import { CLASSES_CONTROLE, CampoBase } from '../../forms/campo-base';

type TipoInput = 'text' | 'email' | 'number' | 'date' | 'tel' | 'search' | 'password' | 'textarea';

@Component({
  selector: 'app-input',
  imports: [LucideDynamicIcon],
  host: { class: 'block' },
  template: `
    <div class="flex flex-col gap-1.5">
      @if (rotulo()) {
        <label [for]="campoId()" class="text-sm font-medium text-conteudo">
          {{ rotulo() }}
          @if (obrigatorio()) {
            <span class="text-destaque" aria-hidden="true">*</span>
          }
        </label>
      }

      <div class="relative">
        @if (icone(); as nomeIcone) {
          <svg
            [lucideIcon]="nomeIcone"
            [size]="18"
            class="pointer-events-none absolute left-3.5 top-1/2 -translate-y-1/2 text-conteudo-suave"
            aria-hidden="true"
          ></svg>
        }
        @if (prefixo()) {
          <span
            class="pointer-events-none absolute left-3.5 top-1/2 -translate-y-1/2 text-sm text-conteudo-suave"
            aria-hidden="true"
            >{{ prefixo() }}</span
          >
        }

        @if (tipo() === 'textarea') {
          <textarea
            [id]="campoId()"
            [class]="classes()"
            [placeholder]="placeholder()"
            [disabled]="desabilitado()"
            [value]="valor() ?? ''"
            [attr.aria-invalid]="!!erro()"
            [attr.aria-describedby]="descricaoId()"
            [attr.aria-required]="obrigatorio() || null"
            [attr.maxlength]="maxlength()"
            rows="3"
            (input)="aoDigitar($event)"
            (blur)="tocar()"
          ></textarea>
        } @else {
          <input
            [id]="campoId()"
            [type]="tipo()"
            [class]="classes()"
            [placeholder]="placeholder()"
            [disabled]="desabilitado()"
            [value]="valor() ?? ''"
            [attr.aria-invalid]="!!erro()"
            [attr.aria-describedby]="descricaoId()"
            [attr.aria-required]="obrigatorio() || null"
            [attr.step]="passo()"
            [attr.min]="minimo()"
            [attr.inputmode]="tipo() === 'number' ? 'decimal' : null"
            [attr.autocomplete]="autocomplete()"
            [attr.maxlength]="maxlength()"
            (input)="aoDigitar($event)"
            (blur)="tocar()"
          />
        }
      </div>

      @if (erro()) {
        <p [id]="campoId() + '-erro'" class="text-xs text-despesa" role="alert">{{ erro() }}</p>
      } @else if (dica()) {
        <p [id]="campoId() + '-dica'" class="text-xs text-conteudo-suave">{{ dica() }}</p>
      }
    </div>
  `,
})
export class InputComponent extends CampoBase<string | number> {
  readonly tipo = input<TipoInput>('text');
  readonly placeholder = input('');
  readonly icone = input<string>();
  readonly prefixo = input<string>();
  readonly passo = input<string | number>();
  readonly minimo = input<string | number>();
  readonly maxlength = input<number>();
  readonly autocomplete = input<string>();

  protected readonly classes = computed(() => {
    const recuo = this.icone() || this.prefixo() ? 'pl-10' : 'pl-3.5';
    const altura = this.tipo() === 'textarea' ? 'py-2.5 min-h-24 resize-y' : 'h-11';
    const borda = this.erro() ? 'border-despesa/70' : 'border-borda';
    return `${CLASSES_CONTROLE} ${recuo} pr-3.5 ${altura} ${borda}`;
  });

  protected aoDigitar(evento: Event): void {
    const alvo = evento.target as HTMLInputElement | HTMLTextAreaElement;
    if (this.tipo() === 'number') {
      const numero = (alvo as HTMLInputElement).valueAsNumber;
      this.emitir(Number.isNaN(numero) ? null : numero);
    } else {
      this.emitir(alvo.value);
    }
  }
}
