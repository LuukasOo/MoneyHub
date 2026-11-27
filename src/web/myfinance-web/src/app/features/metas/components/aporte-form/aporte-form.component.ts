import { Component, computed, effect, inject, input, output, signal, untracked } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Meta } from '../../../../core/models';
import { MetaService } from '../../../../core/services/meta.service';
import { ToastService } from '../../../../core/services/toast.service';
import { ButtonComponent } from '../../../../shared/components/button/button.component';
import { InputComponent } from '../../../../shared/components/input/input.component';
import { ModalComponent } from '../../../../shared/components/modal/modal.component';
import { ProgressBarComponent } from '../../../../shared/components/progress-bar/progress-bar.component';
import { AutofocoDirective } from '../../../../shared/directives/autofoco.directive';
import { MoedaBrlPipe } from '../../../../shared/pipes/moeda-brl.pipe';
import { PercentualPipe } from '../../../../shared/pipes/percentual.pipe';

/** Modal para adicionar um valor (aporte) a uma meta. */
@Component({
  selector: 'app-aporte-form',
  imports: [
    ReactiveFormsModule,
    ModalComponent,
    InputComponent,
    ButtonComponent,
    ProgressBarComponent,
    AutofocoDirective,
    MoedaBrlPipe,
    PercentualPipe,
  ],
  template: `
    <app-modal [aberto]="!!meta()" titulo="Adicionar valor" [descricao]="meta()?.nome" tamanho="sm" (fechar)="fechar.emit()">
      @if (meta(); as m) {
        <form id="form-aporte" [formGroup]="form" (ngSubmit)="salvar()" class="flex flex-col gap-5" novalidate>
          <app-input
            formControlName="valor"
            rotulo="Valor do aporte"
            tipo="number"
            prefixo="R$"
            placeholder="0,00"
            passo="0.01"
            minimo="0"
            [appAutofoco]="true"
          />
          <div class="flex flex-wrap gap-2" role="group" aria-label="Valores sugeridos">
            @for (sugestao of sugestoes; track sugestao) {
              <button
                type="button"
                class="tabular h-8 rounded-full border border-borda bg-superficie-alta px-3 text-xs font-medium text-conteudo-suave transition-colors duration-150 hover:border-destaque/40 hover:text-conteudo"
                (click)="form.controls.valor.setValue(sugestao)"
              >
                + {{ sugestao | moedaBrl }}
              </button>
            }
          </div>
          <div class="rounded-controle border border-borda bg-superficie-alta/60 p-4">
            <div class="mb-2 flex items-center justify-between text-sm">
              <span class="text-conteudo-suave">Após o aporte</span>
              <span class="tabular font-semibold text-destaque">{{ progressoPrevisto() | percentual }}</span>
            </div>
            <app-progress-bar [valor]="progressoPrevisto()" rotulo="Progresso previsto da meta" />
            <p class="tabular mt-2 text-xs text-conteudo-suave">
              {{ m.valorAtual + (valor() ?? 0) | moedaBrl }} de {{ m.valorAlvo | moedaBrl }}
            </p>
          </div>
        </form>
      }
      <ng-container modal-rodape>
        <button type="button" appBotao variante="secundario" (click)="fechar.emit()">Cancelar</button>
        <button type="submit" form="form-aporte" appBotao icone="plus" [carregando]="salvando()">Adicionar</button>
      </ng-container>
    </app-modal>
  `,
})
export class AporteFormComponent {
  readonly meta = input<Meta | null>(null);
  readonly fechar = output<void>();

  private readonly service = inject(MetaService);
  private readonly toast = inject(ToastService);
  protected readonly salvando = signal(false);
  protected readonly sugestoes = [100, 250, 500, 1000];

  protected readonly form = inject(NonNullableFormBuilder).group({
    valor: [null as number | null, [Validators.required, Validators.min(0.01)]],
  });

  protected readonly valor = toSignal(this.form.controls.valor.valueChanges, { initialValue: null });

  protected readonly progressoPrevisto = computed(() => {
    const m = this.meta();
    if (!m?.valorAlvo) return 0;
    return ((m.valorAtual + (this.valor() ?? 0)) / m.valorAlvo) * 100;
  });

  constructor() {
    effect(() => {
      if (this.meta()) untracked(() => this.form.reset());
    });
  }

  protected salvar(): void {
    const meta = this.meta();
    if (!meta) return;
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const valor = this.form.getRawValue().valor ?? 0;
    this.salvando.set(true);
    this.service.adicionarValor(meta.id, valor).subscribe({
      next: (atualizada) => {
        this.salvando.set(false);
        const concluida = atualizada.valorAtual >= atualizada.valorAlvo;
        this.toast.sucesso(concluida ? `Parabéns! Meta “${atualizada.nome}” atingida.` : 'Valor adicionado à meta.');
        this.fechar.emit();
      },
      error: () => {
        this.salvando.set(false);
        this.toast.erro('Não foi possível adicionar o valor.');
      },
    });
  }
}
