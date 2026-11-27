import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { LucideDynamicIcon } from '@lucide/angular';
import { Meta } from '../../core/models';
import { MetaService } from '../../core/services/meta.service';
import { ToastService } from '../../core/services/toast.service';
import { deIso, hoje, mesesEntre } from '../../core/utils/datas';
import { BadgeComponent } from '../../shared/components/badge/badge.component';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { CardComponent } from '../../shared/components/card/card.component';
import { DialogoConfirmacaoComponent } from '../../shared/components/dialogo-confirmacao/dialogo-confirmacao.component';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';
import { IconeCategoriaComponent } from '../../shared/components/icone-categoria/icone-categoria.component';
import { ProgressBarComponent } from '../../shared/components/progress-bar/progress-bar.component';
import { DataBrPipe } from '../../shared/pipes/data-br.pipe';
import { MoedaBrlPipe } from '../../shared/pipes/moeda-brl.pipe';
import { PercentualPipe } from '../../shared/pipes/percentual.pipe';
import { AporteFormComponent } from './components/aporte-form/aporte-form.component';
import { MetaFormComponent } from './components/meta-form/meta-form.component';

interface MetaDetalhada extends Meta {
  progresso: number;
  restante: number;
  mesesRestantes: number;
  aporteMensal: number;
  concluida: boolean;
}

@Component({
  selector: 'app-metas-page',
  imports: [
    LucideDynamicIcon,
    CardComponent,
    ButtonComponent,
    BadgeComponent,
    EmptyStateComponent,
    IconeCategoriaComponent,
    ProgressBarComponent,
    DialogoConfirmacaoComponent,
    MetaFormComponent,
    AporteFormComponent,
    MoedaBrlPipe,
    DataBrPipe,
    PercentualPipe,
  ],
  template: `
    <div class="flex flex-col gap-6">
      <app-card>
        <div class="flex flex-col gap-6 lg:flex-row lg:items-center">
          <div class="flex-1">
            <p class="text-sm text-conteudo-suave">Total guardado em metas</p>
            <p class="tabular mt-1 text-3xl font-semibold tracking-tight">{{ resumo().guardado | moedaBrl }}</p>
            <p class="tabular mt-1 text-sm text-conteudo-suave">de {{ resumo().alvo | moedaBrl }} planejados</p>
            <app-progress-bar class="mt-4 max-w-xl" [valor]="resumo().progresso" rotulo="Progresso geral das metas" />
          </div>
          <dl class="grid grid-cols-3 gap-4 lg:w-auto lg:gap-8">
            <div>
              <dt class="text-xs text-conteudo-suave">Metas ativas</dt>
              <dd class="tabular mt-1 text-xl font-semibold">{{ resumo().ativas }}</dd>
            </div>
            <div>
              <dt class="text-xs text-conteudo-suave">Concluídas</dt>
              <dd class="tabular mt-1 text-xl font-semibold text-receita">{{ resumo().concluidas }}</dd>
            </div>
            <div>
              <dt class="text-xs text-conteudo-suave">Progresso</dt>
              <dd class="tabular mt-1 text-xl font-semibold text-destaque">{{ resumo().progresso | percentual }}</dd>
            </div>
          </dl>
          <button type="button" appBotao icone="plus" class="lg:self-center" (click)="abrirNova()">Nova meta</button>
        </div>
      </app-card>

      @if (metas().length) {
        <section class="grid gap-4 md:grid-cols-2 2xl:grid-cols-3" aria-label="Lista de metas">
          @for (meta of metas(); track meta.id) {
            <app-card interativo>
              <div class="flex items-start gap-3">
                <app-icone-categoria [icone]="meta.icone" tamanho="lg" />
                <div class="min-w-0 flex-1">
                  <div class="flex items-center gap-2">
                    <h3 class="truncate font-semibold">{{ meta.nome }}</h3>
                    @if (meta.concluida) {
                      <app-badge variante="receita">Concluída</app-badge>
                    }
                  </div>
                  @if (meta.descricao) {
                    <p class="truncate text-sm text-conteudo-suave">{{ meta.descricao }}</p>
                  }
                </div>
                <div class="flex shrink-0">
                  <button
                    type="button"
                    appBotao
                    variante="fantasma"
                    tamanho="sm"
                    apenasIcone
                    icone="pencil"
                    [attr.aria-label]="'Editar meta ' + meta.nome"
                    (click)="abrirEdicao(meta)"
                  ></button>
                  <button
                    type="button"
                    appBotao
                    variante="fantasma"
                    tamanho="sm"
                    apenasIcone
                    icone="trash"
                    [attr.aria-label]="'Excluir meta ' + meta.nome"
                    (click)="paraExcluir.set(meta)"
                  ></button>
                </div>
              </div>

              <div class="mt-6 flex items-end justify-between gap-3">
                <div>
                  <p class="text-xs text-conteudo-suave">Valor atual</p>
                  <p class="tabular text-2xl font-semibold">{{ meta.valorAtual | moedaBrl }}</p>
                </div>
                <div class="text-right">
                  <p class="text-xs text-conteudo-suave">Meta</p>
                  <p class="tabular text-sm font-medium">{{ meta.valorAlvo | moedaBrl }}</p>
                </div>
              </div>

              <div class="mt-3 flex items-center gap-3">
                <app-progress-bar class="flex-1" [valor]="meta.progresso" [rotulo]="'Progresso da meta ' + meta.nome" />
                <span class="tabular w-12 text-right text-sm font-semibold text-destaque">{{ meta.progresso | percentual }}</span>
              </div>

              <dl class="mt-5 grid grid-cols-2 gap-3 rounded-controle border border-borda bg-superficie-alta/50 p-3.5 text-sm">
                <div>
                  <dt class="flex items-center gap-1.5 text-xs text-conteudo-suave">
                    <svg lucideIcon="calendar" [size]="14" aria-hidden="true"></svg> Prazo
                  </dt>
                  <dd class="tabular mt-1 font-medium">{{ meta.prazo | dataBr }}</dd>
                  <dd class="text-xs text-conteudo-suave">
                    @if (meta.mesesRestantes > 1) {
                      {{ meta.mesesRestantes }} meses restantes
                    } @else if (meta.mesesRestantes === 1) {
                      1 mês restante
                    } @else {
                      Prazo encerrado
                    }
                  </dd>
                </div>
                <div>
                  <dt class="flex items-center gap-1.5 text-xs text-conteudo-suave">
                    <svg lucideIcon="coins" [size]="14" aria-hidden="true"></svg>
                    {{ meta.concluida ? 'Status' : 'Guardar por mês' }}
                  </dt>
                  @if (meta.concluida) {
                    <dd class="mt-1 font-medium text-receita">Objetivo atingido</dd>
                  } @else {
                    <dd class="tabular mt-1 font-medium">{{ meta.aporteMensal | moedaBrl }}</dd>
                    <dd class="tabular text-xs text-conteudo-suave">Faltam {{ meta.restante | moedaBrl }}</dd>
                  }
                </div>
              </dl>

              <button
                type="button"
                appBotao
                variante="secundario"
                icone="plus"
                larguraTotal
                class="mt-5"
                [disabled]="meta.concluida"
                (click)="paraAporte.set(meta)"
              >
                Adicionar valor
              </button>
            </app-card>
          }
        </section>
      } @else {
        <app-card>
          <app-empty-state icone="target" titulo="Nenhuma meta criada" descricao="Defina objetivos como uma viagem ou uma reserva de emergência.">
            <button type="button" appBotao icone="plus" (click)="abrirNova()">Criar primeira meta</button>
          </app-empty-state>
        </app-card>
      }
    </div>

    <app-meta-form [aberto]="formAberto()" [meta]="emEdicao()" (fechar)="formAberto.set(false)" />
    <app-aporte-form [meta]="paraAporte()" (fechar)="paraAporte.set(null)" />
    <app-dialogo-confirmacao
      [aberto]="!!paraExcluir()"
      titulo="Excluir meta?"
      [mensagem]="'A meta “' + (paraExcluir()?.nome ?? '') + '” e seu histórico serão removidos.'"
      [carregando]="excluindo()"
      (confirmar)="excluir()"
      (cancelar)="paraExcluir.set(null)"
    />
  `,
})
export class MetasPage {
  private readonly service = inject(MetaService);
  private readonly toast = inject(ToastService);
  private readonly lista = toSignal(this.service.listar(), { initialValue: [] });

  protected readonly formAberto = signal(false);
  protected readonly emEdicao = signal<Meta | null>(null);
  protected readonly paraAporte = signal<Meta | null>(null);
  protected readonly paraExcluir = signal<Meta | null>(null);
  protected readonly excluindo = signal(false);

  protected readonly metas = computed<MetaDetalhada[]>(() => {
    const ref = hoje();
    return this.lista().map((m) => {
      const restante = Math.max(0, m.valorAlvo - m.valorAtual);
      const mesesRestantes = Math.max(0, mesesEntre(ref, deIso(m.prazo)));
      return {
        ...m,
        progresso: m.valorAlvo ? (m.valorAtual / m.valorAlvo) * 100 : 0,
        restante,
        mesesRestantes,
        aporteMensal: restante / Math.max(1, mesesRestantes),
        concluida: m.valorAtual >= m.valorAlvo,
      };
    });
  });

  protected readonly resumo = computed(() => {
    const metas = this.metas();
    const guardado = metas.reduce((s, m) => s + m.valorAtual, 0);
    const alvo = metas.reduce((s, m) => s + m.valorAlvo, 0);
    const concluidas = metas.filter((m) => m.concluida).length;
    return {
      guardado,
      alvo,
      progresso: alvo ? (guardado / alvo) * 100 : 0,
      concluidas,
      ativas: metas.length - concluidas,
    };
  });

  protected abrirNova(): void {
    this.emEdicao.set(null);
    this.formAberto.set(true);
  }

  protected abrirEdicao(meta: Meta): void {
    this.emEdicao.set(meta);
    this.formAberto.set(true);
  }

  protected excluir(): void {
    const alvo = this.paraExcluir();
    if (!alvo) return;
    this.excluindo.set(true);
    this.service.excluir(alvo.id).subscribe({
      next: () => {
        this.excluindo.set(false);
        this.paraExcluir.set(null);
        this.toast.sucesso('Meta excluída.');
      },
      error: () => {
        this.excluindo.set(false);
        this.toast.erro('Não foi possível excluir a meta.');
      },
    });
  }
}
