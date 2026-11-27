import { Component, computed, input } from '@angular/core';
import { LucideDynamicIcon } from '@lucide/angular';
import { CLASSES_CONTROLE, CampoBase } from '../../forms/campo-base';

export interface OpcaoSelect {
  valor: string;
  rotulo: string;
  grupo?: string;
}

interface GrupoOpcoes {
  nome: string | null;
  opcoes: OpcaoSelect[];
}

@Component({
  selector: 'app-select',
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
        <select
          [id]="campoId()"
          [class]="classes()"
          [disabled]="desabilitado()"
          [attr.aria-invalid]="!!erro()"
          [attr.aria-describedby]="descricaoId()"
          [attr.aria-required]="obrigatorio() || null"
          [attr.aria-label]="rotulo() ? null : ariaLabel()"
          (change)="aoSelecionar($event)"
          (blur)="tocar()"
        >
          @if (placeholder()) {
            <option value="" [selected]="!valor()">{{ placeholder() }}</option>
          }
          @for (grupo of grupos(); track grupo.nome) {
            @if (grupo.nome) {
              <optgroup [label]="grupo.nome">
                @for (opcao of grupo.opcoes; track opcao.valor) {
                  <option [value]="opcao.valor" [selected]="opcao.valor === valor()">{{ opcao.rotulo }}</option>
                }
              </optgroup>
            } @else {
              @for (opcao of grupo.opcoes; track opcao.valor) {
                <option [value]="opcao.valor" [selected]="opcao.valor === valor()">{{ opcao.rotulo }}</option>
              }
            }
          }
        </select>
        <svg
          lucideIcon="chevron-down"
          [size]="16"
          class="pointer-events-none absolute right-3.5 top-1/2 -translate-y-1/2 text-conteudo-suave"
          aria-hidden="true"
        ></svg>
      </div>
      @if (erro()) {
        <p [id]="campoId() + '-erro'" class="text-xs text-despesa" role="alert">{{ erro() }}</p>
      } @else if (dica()) {
        <p [id]="campoId() + '-dica'" class="text-xs text-conteudo-suave">{{ dica() }}</p>
      }
    </div>
  `,
})
export class SelectComponent extends CampoBase<string> {
  readonly opcoes = input<readonly OpcaoSelect[]>([]);
  readonly placeholder = input<string>();
  readonly icone = input<string>();
  readonly ariaLabel = input<string>();

  protected readonly grupos = computed<GrupoOpcoes[]>(() => {
    const mapa = new Map<string | null, OpcaoSelect[]>();
    for (const opcao of this.opcoes()) {
      const chave = opcao.grupo ?? null;
      mapa.set(chave, [...(mapa.get(chave) ?? []), opcao]);
    }
    return [...mapa.entries()].map(([nome, opcoes]) => ({ nome, opcoes }));
  });

  protected readonly classes = computed(() => {
    const recuo = this.icone() ? 'pl-10' : 'pl-3.5';
    const borda = this.erro() ? 'border-despesa/70' : 'border-borda';
    return `${CLASSES_CONTROLE} ${recuo} pr-10 h-11 appearance-none cursor-pointer ${borda}`;
  });

  protected aoSelecionar(evento: Event): void {
    this.emitir((evento.target as HTMLSelectElement).value);
  }
}
