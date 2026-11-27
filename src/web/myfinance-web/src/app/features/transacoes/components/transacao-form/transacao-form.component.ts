import { Component, computed, effect, inject, signal, untracked } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { LucideDynamicIcon } from '@lucide/angular';
import { NovaTransacao, TipoTransacao } from '../../../../core/models';
import { CartaoService } from '../../../../core/services/cartao.service';
import { CategoriaService } from '../../../../core/services/categoria.service';
import { ContaService } from '../../../../core/services/conta.service';
import { ToastService } from '../../../../core/services/toast.service';
import { TransacaoModalService } from '../../../../core/services/transacao-modal.service';
import { TransacaoService } from '../../../../core/services/transacao.service';
import { hoje, paraIso } from '../../../../core/utils/datas';
import { ButtonComponent } from '../../../../shared/components/button/button.component';
import { InputComponent } from '../../../../shared/components/input/input.component';
import { ModalComponent } from '../../../../shared/components/modal/modal.component';
import { OpcaoSelect, SelectComponent } from '../../../../shared/components/select/select.component';
import { ToggleComponent } from '../../../../shared/components/toggle/toggle.component';
import { AutofocoDirective } from '../../../../shared/directives/autofoco.directive';

interface OpcaoTipo {
  valor: TipoTransacao;
  rotulo: string;
  icone: string;
  classeAtiva: string;
}

/** Modal de criação/edição de transação. Controlado pelo TransacaoModalService. */
@Component({
  selector: 'app-transacao-form',
  imports: [
    ReactiveFormsModule,
    LucideDynamicIcon,
    ModalComponent,
    InputComponent,
    SelectComponent,
    ToggleComponent,
    ButtonComponent,
    AutofocoDirective,
  ],
  template: `
    <app-modal
      [aberto]="modal.aberto()"
      [titulo]="emEdicao() ? 'Editar transação' : 'Nova transação'"
      [descricao]="emEdicao() ? 'Altere os dados e salve.' : 'Registre uma receita ou despesa.'"
      (fechar)="fechar()"
    >
      <form id="form-transacao" [formGroup]="form" (ngSubmit)="salvar()" class="flex flex-col gap-5" novalidate>
        <fieldset>
          <legend class="sr-only">Tipo de transação</legend>
          <div class="grid grid-cols-2 gap-1 rounded-controle border border-borda bg-superficie-alta p-1">
            @for (opcao of tipos; track opcao.valor) {
              <label
                class="flex h-10 cursor-pointer items-center justify-center gap-2 rounded-[10px] text-sm font-medium transition-colors duration-150 has-[input:focus-visible]:outline-2 has-[input:focus-visible]:outline-destaque"
                [class]="tipo() === opcao.valor ? opcao.classeAtiva : 'text-conteudo-suave hover:text-conteudo'"
              >
                <input type="radio" class="sr-only" formControlName="tipo" [value]="opcao.valor" />
                <svg [lucideIcon]="opcao.icone" [size]="16" aria-hidden="true"></svg>
                {{ opcao.rotulo }}
              </label>
            }
          </div>
        </fieldset>

        <div class="grid gap-4 sm:grid-cols-2">
          <app-input
            formControlName="valor"
            rotulo="Valor"
            tipo="number"
            prefixo="R$"
            placeholder="0,00"
            passo="0.01"
            minimo="0"
            [appAutofoco]="true"
          />
          <app-input formControlName="data" rotulo="Data" tipo="date" />
        </div>

        <app-input
          formControlName="descricao"
          rotulo="Descrição"
          placeholder="Ex.: Supermercado, salário..."
          [maxlength]="80"
          autocomplete="off"
        />

        <div class="grid gap-4 sm:grid-cols-2">
          <app-select
            formControlName="categoriaId"
            rotulo="Categoria"
            placeholder="Selecione"
            [opcoes]="opcoesCategoria()"
          />
          <app-select formControlName="contaId" rotulo="Conta ou cartão" placeholder="Selecione" [opcoes]="opcoesConta()" />
        </div>

        <app-input
          formControlName="observacao"
          rotulo="Observação"
          tipo="textarea"
          placeholder="Opcional"
          [maxlength]="200"
          dica="Até 200 caracteres."
        />

        <app-toggle
          formControlName="efetivada"
          [rotulo]="tipo() === 'receita' ? 'Já recebido' : 'Já pago'"
          dica="Desative para registrar como pendente (ex.: conta a vencer)."
        />
      </form>

      <ng-container modal-rodape>
        <button type="button" appBotao variante="secundario" (click)="fechar()">Cancelar</button>
        <button type="submit" form="form-transacao" appBotao [carregando]="salvando()" icone="check">
          {{ emEdicao() ? 'Salvar alterações' : 'Adicionar transação' }}
        </button>
      </ng-container>
    </app-modal>
  `,
})
export class TransacaoFormComponent {
  protected readonly modal = inject(TransacaoModalService);
  private readonly transacoes = inject(TransacaoService);
  private readonly toast = inject(ToastService);
  private readonly fb = inject(NonNullableFormBuilder);

  private readonly categorias = toSignal(inject(CategoriaService).listar(), { initialValue: [] });
  private readonly contas = toSignal(inject(ContaService).listar(), { initialValue: [] });
  private readonly cartoes = toSignal(inject(CartaoService).listar(), { initialValue: [] });

  protected readonly salvando = signal(false);
  protected readonly emEdicao = this.modal.emEdicao;

  protected readonly tipos: OpcaoTipo[] = [
    { valor: 'despesa', rotulo: 'Despesa', icone: 'arrow-up-right', classeAtiva: 'bg-despesa/12 text-despesa' },
    { valor: 'receita', rotulo: 'Receita', icone: 'arrow-down-left', classeAtiva: 'bg-receita/12 text-receita' },
  ];

  protected readonly form = this.fb.group({
    tipo: this.fb.control<TipoTransacao>('despesa'),
    valor: this.fb.control<number | null>(null, [Validators.required, Validators.min(0.01)]),
    descricao: this.fb.control('', [Validators.required, Validators.minLength(3), Validators.maxLength(80)]),
    categoriaId: this.fb.control('', Validators.required),
    data: this.fb.control(paraIso(hoje()), Validators.required),
    contaId: this.fb.control('', Validators.required),
    observacao: this.fb.control('', Validators.maxLength(200)),
    efetivada: this.fb.control(true),
  });

  protected readonly tipo = toSignal(this.form.controls.tipo.valueChanges, {
    initialValue: this.form.controls.tipo.value,
  });

  protected readonly opcoesCategoria = computed<OpcaoSelect[]>(() =>
    this.categorias()
      .filter((c) => c.tipo === this.tipo())
      .map((c) => ({ valor: c.id, rotulo: c.nome })),
  );

  protected readonly opcoesConta = computed<OpcaoSelect[]>(() => [
    ...this.contas().map((c) => ({ valor: c.id, rotulo: c.nome, grupo: 'Contas' })),
    ...this.cartoes().map((c) => ({ valor: c.id, rotulo: `${c.nome} •••• ${c.ultimosDigitos}`, grupo: 'Cartões de crédito' })),
  ]);

  constructor() {
    // Preenche o formulário a cada abertura do modal.
    effect(() => {
      if (!this.modal.aberto()) return;
      const transacao = this.modal.emEdicao();
      const tipoInicial = this.modal.tipoInicial();
      untracked(() => {
        if (transacao) {
          this.form.reset({
            tipo: transacao.tipo,
            valor: transacao.valor,
            descricao: transacao.descricao,
            categoriaId: transacao.categoriaId,
            data: transacao.data,
            contaId: transacao.contaId,
            observacao: transacao.observacao ?? '',
            efetivada: transacao.status === 'efetivada',
          });
        } else {
          this.form.reset({ tipo: tipoInicial, data: paraIso(hoje()), efetivada: true });
        }
      });
    });

    // Ao trocar o tipo, limpa a categoria se ela não pertencer ao novo tipo.
    this.form.controls.tipo.valueChanges.subscribe((tipo) => {
      const categoria = this.categorias().find((c) => c.id === this.form.controls.categoriaId.value);
      if (categoria && categoria.tipo !== tipo) this.form.controls.categoriaId.setValue('');
    });
  }

  protected fechar(): void {
    if (this.salvando()) return;
    this.modal.fechar();
  }

  protected salvar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const v = this.form.getRawValue();
    const dados: NovaTransacao = {
      tipo: v.tipo,
      valor: Math.round((v.valor ?? 0) * 100) / 100,
      descricao: v.descricao.trim(),
      categoriaId: v.categoriaId,
      contaId: v.contaId,
      data: v.data,
      status: v.efetivada ? 'efetivada' : 'pendente',
      observacao: v.observacao.trim() || undefined,
    };
    const edicao = this.emEdicao();
    const operacao$ = edicao ? this.transacoes.atualizar(edicao.id, dados) : this.transacoes.criar(dados);

    this.salvando.set(true);
    operacao$.subscribe({
      next: () => {
        this.salvando.set(false);
        this.toast.sucesso(edicao ? 'Transação atualizada.' : 'Transação adicionada.');
        this.modal.fechar();
      },
      error: () => {
        this.salvando.set(false);
        this.toast.erro('Não foi possível salvar a transação.');
      },
    });
  }
}
