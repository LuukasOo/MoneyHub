import { Component, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { LucideDynamicIcon } from '@lucide/angular';
import { CORES_GRAFICO } from '../../core/config/graficos';
import { MetaService } from '../../core/services/meta.service';
import { ReferenciasService } from '../../core/services/referencias.service';
import { TransacaoModalService } from '../../core/services/transacao-modal.service';
import { TransacaoService } from '../../core/services/transacao.service';
import { chaveMes, deIso, diasEntre, hoje, nomeMes, ultimosMeses } from '../../core/utils/datas';
import {
  doMes,
  evolucaoSaldo,
  gastosPorCategoria,
  resumoPorMes,
  variacaoPercentual,
} from '../../core/utils/financeiro';
import { BadgeComponent, VarianteBadge } from '../../shared/components/badge/badge.component';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { CardComponent } from '../../shared/components/card/card.component';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';
import { GraficoBarrasComponent, SerieBarras } from '../../shared/components/graficos/grafico-barras.component';
import { GraficoLinhaComponent } from '../../shared/components/graficos/grafico-linha.component';
import { FatiaRosca, GraficoRoscaComponent } from '../../shared/components/graficos/grafico-rosca.component';
import { IconeCategoriaComponent } from '../../shared/components/icone-categoria/icone-categoria.component';
import { ItemTransacaoComponent } from '../../shared/components/item-transacao/item-transacao.component';
import { ProgressBarComponent } from '../../shared/components/progress-bar/progress-bar.component';
import { DataBrPipe } from '../../shared/pipes/data-br.pipe';
import { MoedaBrlPipe } from '../../shared/pipes/moeda-brl.pipe';
import { PercentualPipe } from '../../shared/pipes/percentual.pipe';
import { CardResumoComponent } from './components/card-resumo/card-resumo.component';

const DIAS_CONTAS_A_VENCER = 15;

@Component({
  selector: 'app-dashboard-page',
  imports: [
    RouterLink,
    LucideDynamicIcon,
    CardComponent,
    CardResumoComponent,
    ButtonComponent,
    BadgeComponent,
    EmptyStateComponent,
    ProgressBarComponent,
    IconeCategoriaComponent,
    ItemTransacaoComponent,
    GraficoLinhaComponent,
    GraficoRoscaComponent,
    GraficoBarrasComponent,
    MoedaBrlPipe,
    DataBrPipe,
    PercentualPipe,
  ],
  template: `
    <div class="flex flex-col gap-6">
      <!-- Resumo -->
      <section aria-label="Resumo do mês" class="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <app-card-resumo
          rotulo="Saldo total"
          icone="wallet"
          [valor]="saldoTotal()"
          [variacao]="variacoes().saldo"
          [destacado]="true"
        />
        <app-card-resumo
          rotulo="Receitas do mês"
          icone="arrow-down-left"
          tom="receita"
          [valor]="mesAtual().receitas"
          [variacao]="variacoes().receitas"
        />
        <app-card-resumo
          rotulo="Despesas do mês"
          icone="arrow-up-right"
          tom="despesa"
          [valor]="mesAtual().despesas"
          [variacao]="variacoes().despesas"
          [invertido]="true"
        />
        <app-card-resumo
          rotulo="Economia do mês"
          icone="piggy-bank"
          [valor]="mesAtual().economia"
          [variacao]="variacoes().economia"
        />
      </section>

      <!-- Saldo + Categorias -->
      <section class="grid gap-6 xl:grid-cols-3">
        <app-card class="xl:col-span-2" titulo="Evolução do saldo" subtitulo="Saldo consolidado das contas nos últimos 6 meses">
          <app-badge card-acoes variante="destaque">6 meses</app-badge>
          <app-grafico-linha
            [rotulos]="rotulosMeses()"
            [valores]="saldos()"
            [altura]="360"
            descricao="Evolução do saldo nos últimos 6 meses"
          />
        </app-card>

        <app-card titulo="Despesas por categoria" [subtitulo]="'Em ' + nomeMesAtual">
          @if (fatiasCategoria().length) {
            <app-grafico-rosca
              [fatias]="fatiasCategoria()"
              rotuloTotal="Gasto no mês"
              descricao="Distribuição das despesas do mês por categoria"
            />
          } @else {
            <app-empty-state compacto icone="chart-pie" titulo="Sem despesas no mês" descricao="As despesas aparecerão aqui." />
          }
        </app-card>
      </section>

      <!-- Receitas x despesas + Metas -->
      <section class="grid gap-6 xl:grid-cols-3">
        <app-card class="xl:col-span-2" titulo="Receitas x despesas" subtitulo="Comparativo mensal">
          <app-grafico-barras
            [rotulos]="rotulosMeses()"
            [series]="seriesBarras()"
            [altura]="260"
            descricao="Receitas e despesas por mês nos últimos 6 meses"
          />
        </app-card>

        <app-card titulo="Metas" subtitulo="Seu progresso">
          <a card-acoes routerLink="/metas" class="text-sm font-medium text-destaque transition-colors duration-150 hover:text-destaque-escuro">
            Ver todas
          </a>
          @if (metas().length) {
            <ul class="flex flex-col gap-5">
              @for (meta of metasResumo(); track meta.id) {
                <li>
                  <div class="mb-2 flex items-center gap-3">
                    <app-icone-categoria [icone]="meta.icone" tamanho="sm" />
                    <div class="min-w-0 flex-1">
                      <p class="truncate text-sm font-medium">{{ meta.nome }}</p>
                      <p class="tabular text-xs text-conteudo-suave">
                        {{ meta.valorAtual | moedaBrl }} de {{ meta.valorAlvo | moedaBrl }}
                      </p>
                    </div>
                    <span class="tabular text-sm font-semibold text-destaque">{{ meta.progresso | percentual }}</span>
                  </div>
                  <app-progress-bar [valor]="meta.progresso" [rotulo]="'Progresso da meta ' + meta.nome" altura="fina" />
                </li>
              }
            </ul>
          } @else {
            <app-empty-state compacto icone="target" titulo="Nenhuma meta" descricao="Crie metas para acompanhar seus objetivos." />
          }
        </app-card>
      </section>

      <!-- Últimas transações + Contas a vencer -->
      <section class="grid gap-6 xl:grid-cols-3">
        <app-card class="xl:col-span-2" titulo="Últimas transações" subtitulo="As 5 movimentações mais recentes">
          <a card-acoes routerLink="/transacoes" class="text-sm font-medium text-destaque transition-colors duration-150 hover:text-destaque-escuro">
            Ver todas
          </a>
          @if (ultimasTransacoes().length) {
            <ul class="-my-3 divide-y divide-borda">
              @for (t of ultimasTransacoes(); track t.id) {
                <li>
                  <app-item-transacao
                    [transacao]="t"
                    [categoria]="refs.categoriaPorId().get(t.categoriaId)"
                    [nomeConta]="refs.nomeContaPorId().get(t.contaId)"
                  />
                </li>
              }
            </ul>
          } @else {
            <app-empty-state compacto titulo="Nenhuma transação" descricao="Registre sua primeira movimentação.">
              <button type="button" appBotao icone="plus" tamanho="sm" (click)="modal.abrirNova()">Nova transação</button>
            </app-empty-state>
          }
        </app-card>

        <app-card titulo="Contas a vencer" [subtitulo]="'Próximos ' + diasContasAVencer + ' dias'">
          <svg card-acoes lucideIcon="calendar-clock" [size]="20" class="text-conteudo-suave" aria-hidden="true"></svg>
          @if (contasAVencer().length) {
            <ul class="flex flex-col gap-2">
              @for (conta of contasAVencer(); track conta.transacao.id) {
                <li class="flex items-center gap-3 rounded-controle border border-borda bg-superficie-alta/60 p-3">
                  <div class="flex w-11 shrink-0 flex-col items-center rounded-[10px] bg-superficie py-1.5" aria-hidden="true">
                    <span class="text-[10px] font-medium uppercase text-conteudo-suave">{{ conta.transacao.data | dataBr: 'MMM' }}</span>
                    <span class="tabular text-base font-semibold leading-none">{{ conta.transacao.data | dataBr: 'dd' }}</span>
                  </div>
                  <div class="min-w-0 flex-1">
                    <p class="truncate text-sm font-medium">{{ conta.transacao.descricao }}</p>
                    <p class="tabular text-xs text-conteudo-suave">{{ conta.transacao.valor | moedaBrl }}</p>
                  </div>
                  <app-badge [variante]="conta.variante">{{ conta.rotulo }}</app-badge>
                </li>
              }
            </ul>
          } @else {
            <app-empty-state compacto icone="circle-check" titulo="Tudo em dia" descricao="Nenhuma conta vence nos próximos dias." />
          }
        </app-card>
      </section>
    </div>
  `,
})
export class DashboardPage {
  protected readonly refs = inject(ReferenciasService);
  protected readonly modal = inject(TransacaoModalService);
  private readonly transacoes = toSignal(inject(TransacaoService).listar(), { initialValue: [] });
  protected readonly metas = toSignal(inject(MetaService).listar(), { initialValue: [] });

  protected readonly diasContasAVencer = DIAS_CONTAS_A_VENCER;
  protected readonly nomeMesAtual = nomeMes(hoje().getMonth(), 'longo');
  private readonly meses = ultimosMeses(6);

  protected readonly rotulosMeses = computed(() => this.meses.map((m) => m.rotulo));
  private readonly resumoMensal = computed(() => resumoPorMes(this.transacoes(), this.meses));
  protected readonly mesAtual = computed(() => this.resumoMensal()[this.resumoMensal().length - 1]!);
  private readonly mesAnterior = computed(() => this.resumoMensal()[this.resumoMensal().length - 2]!);

  protected readonly saldoTotal = computed(() => this.refs.contas().reduce((s, c) => s + c.saldo, 0));
  protected readonly saldos = computed(() => evolucaoSaldo(this.refs.contas(), this.transacoes(), this.meses));

  protected readonly variacoes = computed(() => {
    const atual = this.mesAtual();
    const anterior = this.mesAnterior();
    const saldos = this.saldos();
    return {
      saldo: variacaoPercentual(saldos[saldos.length - 1] ?? 0, saldos[saldos.length - 2] ?? 0),
      receitas: variacaoPercentual(atual.receitas, anterior.receitas),
      despesas: variacaoPercentual(atual.despesas, anterior.despesas),
      economia: variacaoPercentual(atual.economia, anterior.economia),
    };
  });

  protected readonly fatiasCategoria = computed<FatiaRosca[]>(() =>
    gastosPorCategoria(doMes(this.transacoes(), chaveMes(hoje())), this.refs.categorias()).map((g) => ({
      rotulo: g.categoria.nome,
      valor: g.total,
      cor: g.categoria.cor,
    })),
  );

  protected readonly seriesBarras = computed<SerieBarras[]>(() => [
    { rotulo: 'Receitas', valores: this.resumoMensal().map((r) => r.receitas), cor: CORES_GRAFICO.receita },
    { rotulo: 'Despesas', valores: this.resumoMensal().map((r) => r.despesas), cor: CORES_GRAFICO.despesa },
  ]);

  protected readonly metasResumo = computed(() =>
    this.metas()
      .map((m) => ({ ...m, progresso: m.valorAlvo ? (m.valorAtual / m.valorAlvo) * 100 : 0 }))
      .slice(0, 3),
  );

  protected readonly ultimasTransacoes = computed(() => {
    const ref = hoje().getTime();
    return this.transacoes()
      .filter((t) => deIso(t.data).getTime() <= ref)
      .slice()
      .sort((a, b) => b.data.localeCompare(a.data))
      .slice(0, 5);
  });

  protected readonly contasAVencer = computed(() => {
    const ref = hoje();
    return this.transacoes()
      .filter((t) => t.tipo === 'despesa' && t.status === 'pendente')
      .map((transacao) => ({ transacao, dias: diasEntre(ref, deIso(transacao.data)) }))
      .filter((c) => c.dias <= DIAS_CONTAS_A_VENCER)
      .sort((a, b) => a.dias - b.dias)
      .slice(0, 5)
      .map((c) => ({ ...c, ...this.descreverVencimento(c.dias) }));
  });

  private descreverVencimento(dias: number): { rotulo: string; variante: VarianteBadge } {
    if (dias < 0) return { rotulo: 'Vencida', variante: 'despesa' };
    if (dias === 0) return { rotulo: 'Hoje', variante: 'aviso' };
    if (dias === 1) return { rotulo: 'Amanhã', variante: 'aviso' };
    return { rotulo: `Em ${dias} dias`, variante: dias <= 3 ? 'aviso' : 'neutro' };
  }
}
