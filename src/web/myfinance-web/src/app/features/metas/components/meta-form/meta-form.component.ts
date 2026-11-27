import { Component, effect, inject, input, output, signal, untracked } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Meta, NovaMeta } from '../../../../core/models';
import { MetaService } from '../../../../core/services/meta.service';
import { ToastService } from '../../../../core/services/toast.service';
import { paraIso, somarMeses, hoje } from '../../../../core/utils/datas';
import { ButtonComponent } from '../../../../shared/components/button/button.component';
import { InputComponent } from '../../../../shared/components/input/input.component';
import { ModalComponent } from '../../../../shared/components/modal/modal.component';
import { SeletorIconeComponent } from '../../../../shared/components/seletor-icone/seletor-icone.component';
import { AutofocoDirective } from '../../../../shared/directives/autofoco.directive';
import { dataFutura } from '../../../../shared/forms/validadores';

@Component({
  selector: 'app-meta-form',
  imports: [ReactiveFormsModule, ModalComponent, InputComponent, ButtonComponent, SeletorIconeComponent, AutofocoDirective],
  template: `
    <app-modal
      [aberto]="aberto()"
      [titulo]="meta() ? 'Editar meta' : 'Nova meta'"
      descricao="Defina o objetivo, o valor e o prazo."
      (fechar)="fechar.emit()"
    >
      <form id="form-meta" [formGroup]="form" (ngSubmit)="salvar()" class="flex flex-col gap-5" novalidate>
        <app-input
          formControlName="nome"
          rotulo="Nome da meta"
          placeholder="Ex.: Viagem, reserva de emergência"
          [maxlength]="50"
          autocomplete="off"
          [appAutofoco]="true"
        />
        <app-input formControlName="descricao" rotulo="Descrição" placeholder="Opcional" [maxlength]="80" />
        <div class="grid gap-4 sm:grid-cols-2">
          <app-input
            formControlName="valorAlvo"
            rotulo="Valor alvo"
            tipo="number"
            prefixo="R$"
            placeholder="0,00"
            passo="0.01"
            minimo="0"
          />
          <app-input
            formControlName="valorAtual"
            rotulo="Valor já guardado"
            tipo="number"
            prefixo="R$"
            placeholder="0,00"
            passo="0.01"
            minimo="0"
          />
        </div>
        <app-input formControlName="prazo" rotulo="Prazo" tipo="date" />
        <app-seletor-icone formControlName="icone" />
      </form>

      <ng-container modal-rodape>
        <button type="button" appBotao variante="secundario" (click)="fechar.emit()">Cancelar</button>
        <button type="submit" form="form-meta" appBotao icone="check" [carregando]="salvando()">
          {{ meta() ? 'Salvar alterações' : 'Criar meta' }}
        </button>
      </ng-container>
    </app-modal>
  `,
})
export class MetaFormComponent {
  readonly aberto = input.required<boolean>();
  readonly meta = input<Meta | null>(null);
  readonly fechar = output<void>();

  private readonly service = inject(MetaService);
  private readonly toast = inject(ToastService);
  private readonly fb = inject(NonNullableFormBuilder);
  protected readonly salvando = signal(false);

  protected readonly form = this.fb.group({
    nome: this.fb.control('', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]),
    descricao: this.fb.control('', Validators.maxLength(80)),
    valorAlvo: this.fb.control<number | null>(null, [Validators.required, Validators.min(1)]),
    valorAtual: this.fb.control<number | null>(0, [Validators.min(0)]),
    prazo: this.fb.control('', [Validators.required, dataFutura]),
    icone: this.fb.control('target', Validators.required),
  });

  constructor() {
    effect(() => {
      if (!this.aberto()) return;
      const m = this.meta();
      untracked(() =>
        this.form.reset(
          m
            ? {
                nome: m.nome,
                descricao: m.descricao ?? '',
                valorAlvo: m.valorAlvo,
                valorAtual: m.valorAtual,
                prazo: m.prazo,
                icone: m.icone,
              }
            : { prazo: paraIso(somarMeses(hoje(), 12)), icone: 'piggy-bank' },
        ),
      );
    });
  }

  protected salvar(): void {
    const { valorAlvo, valorAtual } = this.form.getRawValue();
    if (valorAlvo && (valorAtual ?? 0) > valorAlvo) {
      this.form.controls.valorAtual.setErrors({ valorAcimaDoAlvo: true });
      this.form.controls.valorAtual.markAsTouched();
    }
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const v = this.form.getRawValue();
    const dados: NovaMeta = {
      nome: v.nome.trim(),
      descricao: v.descricao.trim() || undefined,
      valorAlvo: v.valorAlvo ?? 0,
      valorAtual: v.valorAtual ?? 0,
      prazo: v.prazo,
      icone: v.icone,
    };
    const edicao = this.meta();
    this.salvando.set(true);
    (edicao ? this.service.atualizar(edicao.id, dados) : this.service.criar(dados)).subscribe({
      next: () => {
        this.salvando.set(false);
        this.toast.sucesso(edicao ? 'Meta atualizada.' : 'Meta criada.');
        this.fechar.emit();
      },
      error: () => {
        this.salvando.set(false);
        this.toast.erro('Não foi possível salvar a meta.');
      },
    });
  }
}
