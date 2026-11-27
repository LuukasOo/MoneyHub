import { Component, effect, inject, input, output, signal, untracked } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { LucideDynamicIcon } from '@lucide/angular';
import { map } from 'rxjs';
import { Categoria, NovaCategoria, TipoTransacao } from '../../../../core/models';
import { CategoriaService } from '../../../../core/services/categoria.service';
import { ToastService } from '../../../../core/services/toast.service';
import { ButtonComponent } from '../../../../shared/components/button/button.component';
import { InputComponent } from '../../../../shared/components/input/input.component';
import { ModalComponent } from '../../../../shared/components/modal/modal.component';
import { SeletorIconeComponent } from '../../../../shared/components/seletor-icone/seletor-icone.component';
import { AutofocoDirective } from '../../../../shared/directives/autofoco.directive';

/** Paleta suave para categorias (sem tons saturados). */
export const CORES_CATEGORIA = [
  '#F59E4B',
  '#FFD180',
  '#E57373',
  '#F48FB1',
  '#B39DDB',
  '#8AB4F8',
  '#80CBC4',
  '#6FCF97',
  '#A5D6A7',
  '#BCAAA4',
  '#90A4AE',
  '#CFD8DC',
] as const;

@Component({
  selector: 'app-categoria-form',
  imports: [
    ReactiveFormsModule,
    LucideDynamicIcon,
    ModalComponent,
    InputComponent,
    ButtonComponent,
    SeletorIconeComponent,
    AutofocoDirective,
  ],
  template: `
    <app-modal
      [aberto]="aberto()"
      [titulo]="categoria() ? 'Editar categoria' : 'Nova categoria'"
      descricao="Defina nome, aparência e limite mensal."
      (fechar)="fechar.emit()"
    >
      <form id="form-categoria" [formGroup]="form" (ngSubmit)="salvar()" class="flex flex-col gap-5" novalidate>
        <div class="flex items-start gap-4">
          <span
            class="mt-7 flex size-11 shrink-0 items-center justify-center rounded-xl transition-colors duration-200"
            [style.background-color]="valores().cor + '1F'"
            [style.color]="valores().cor"
            aria-hidden="true"
          >
            <svg [lucideIcon]="valores().icone" [size]="20"></svg>
          </span>
          <app-input
            class="flex-1"
            formControlName="nome"
            rotulo="Nome"
            placeholder="Ex.: Mercado, Pets, Viagens"
            [maxlength]="40"
            autocomplete="off"
            [appAutofoco]="true"
          />
        </div>

        <fieldset>
          <legend class="mb-1.5 text-sm font-medium">Tipo</legend>
          <div class="grid grid-cols-2 gap-1 rounded-controle border border-borda bg-superficie-alta p-1">
            @for (opcao of tipos; track opcao.valor) {
              <label
                class="flex h-10 cursor-pointer items-center justify-center rounded-[10px] text-sm font-medium transition-colors duration-150 has-[input:focus-visible]:outline-2 has-[input:focus-visible]:outline-destaque"
                [class]="valores().tipo === opcao.valor ? 'bg-superficie text-conteudo shadow-sm' : 'text-conteudo-suave hover:text-conteudo'"
              >
                <input type="radio" class="sr-only" formControlName="tipo" [value]="opcao.valor" />
                {{ opcao.rotulo }}
              </label>
            }
          </div>
        </fieldset>

        <app-seletor-icone formControlName="icone" [cor]="valores().cor" />

        <fieldset>
          <legend class="mb-1.5 text-sm font-medium">Cor</legend>
          <div class="flex flex-wrap gap-2">
            @for (cor of cores; track cor) {
              <label
                class="relative flex size-8 cursor-pointer items-center justify-center rounded-full ring-offset-2 ring-offset-superficie transition-shadow duration-150 has-[input:focus-visible]:ring-2 has-[input:focus-visible]:ring-conteudo"
                [style.background-color]="cor"
                [class.ring-2]="valores().cor === cor"
                [class.ring-conteudo]="valores().cor === cor"
              >
                <input type="radio" class="sr-only" formControlName="cor" [value]="cor" [attr.aria-label]="'Cor ' + cor" />
                @if (valores().cor === cor) {
                  <svg lucideIcon="check" [size]="16" class="text-fundo" aria-hidden="true"></svg>
                }
              </label>
            }
          </div>
        </fieldset>

        @if (valores().tipo === 'despesa') {
          <app-input
            formControlName="limiteMensal"
            rotulo="Limite mensal"
            tipo="number"
            prefixo="R$"
            placeholder="0,00"
            passo="0.01"
            minimo="0"
            dica="Deixe vazio para não definir orçamento."
          />
        }
      </form>

      <ng-container modal-rodape>
        <button type="button" appBotao variante="secundario" (click)="fechar.emit()">Cancelar</button>
        <button type="submit" form="form-categoria" appBotao icone="check" [carregando]="salvando()">
          {{ categoria() ? 'Salvar alterações' : 'Criar categoria' }}
        </button>
      </ng-container>
    </app-modal>
  `,
})
export class CategoriaFormComponent {
  readonly aberto = input.required<boolean>();
  readonly categoria = input<Categoria | null>(null);
  readonly fechar = output<void>();

  private readonly service = inject(CategoriaService);
  private readonly toast = inject(ToastService);
  private readonly fb = inject(NonNullableFormBuilder);

  protected readonly cores = CORES_CATEGORIA;
  protected readonly salvando = signal(false);
  protected readonly tipos: { valor: TipoTransacao; rotulo: string }[] = [
    { valor: 'despesa', rotulo: 'Despesa' },
    { valor: 'receita', rotulo: 'Receita' },
  ];

  protected readonly form = this.fb.group({
    nome: this.fb.control('', [Validators.required, Validators.minLength(2), Validators.maxLength(40)]),
    tipo: this.fb.control<TipoTransacao>('despesa'),
    icone: this.fb.control('shopping-bag', Validators.required),
    cor: this.fb.control<string>(CORES_CATEGORIA[0]),
    limiteMensal: this.fb.control<number | null>(null, Validators.min(0)),
  });

  protected readonly valores = toSignal(this.form.valueChanges.pipe(map(() => this.form.getRawValue())), {
    initialValue: this.form.getRawValue(),
  });

  constructor() {
    effect(() => {
      if (!this.aberto()) return;
      const c = this.categoria();
      untracked(() =>
        this.form.reset(
          c
            ? { nome: c.nome, tipo: c.tipo, icone: c.icone, cor: c.cor, limiteMensal: c.limiteMensal ?? null }
            : undefined,
        ),
      );
    });
  }

  protected salvar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const v = this.form.getRawValue();
    const dados: NovaCategoria = {
      nome: v.nome.trim(),
      tipo: v.tipo,
      icone: v.icone,
      cor: v.cor,
      limiteMensal: v.tipo === 'despesa' && v.limiteMensal ? v.limiteMensal : undefined,
    };
    const edicao = this.categoria();
    this.salvando.set(true);
    (edicao ? this.service.atualizar(edicao.id, dados) : this.service.criar(dados)).subscribe({
      next: () => {
        this.salvando.set(false);
        this.toast.sucesso(edicao ? 'Categoria atualizada.' : 'Categoria criada.');
        this.fechar.emit();
      },
      error: () => {
        this.salvando.set(false);
        this.toast.erro('Não foi possível salvar a categoria.');
      },
    });
  }
}
