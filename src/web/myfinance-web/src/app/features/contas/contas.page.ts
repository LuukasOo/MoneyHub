import { Component, computed, inject } from '@angular/core';
import { LucideDynamicIcon } from '@lucide/angular';
import { TIPO_CONTA_ROTULO, TipoConta } from '../../core/models';
import { ReferenciasService } from '../../core/services/referencias.service';
import { hoje } from '../../core/utils/datas';
import { CardComponent } from '../../shared/components/card/card.component';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';
import { ProgressBarComponent } from '../../shared/components/progress-bar/progress-bar.component';
import { DataBrPipe } from '../../shared/pipes/data-br.pipe';
import { MoedaBrlPipe } from '../../shared/pipes/moeda-brl.pipe';
import { PercentualPipe } from '../../shared/pipes/percentual.pipe';
import { CartaoVisualComponent } from './components/cartao-visual/cartao-visual.component';

const ICONE_TIPO_CONTA: Record<TipoConta, string> = {
  corrente: 'landmark',
  poupanca: 'piggy-bank',
  investimento: 'trending-up',
  carteira: 'wallet',
};

/** Próxima ocorrência de um dia do mês a partir de hoje. */
function proximaData(dia: number): Date {
  const ref = hoje();
  const candidata = new Date(ref.getFullYear(), ref.getMonth(), dia);
  return candidata >= ref ? candidata : new Date(ref.getFullYear(), ref.getMonth() + 1, dia);
}

@Component({
  selector: 'app-contas-page',
  imports: [
    LucideDynamicIcon,
    CardComponent,
    EmptyStateComponent,
    ProgressBarComponent,
    CartaoVisualComponent,
    MoedaBrlPipe,
    DataBrPipe,
    PercentualPipe,
  ],
  template: `
    <div class="flex flex-col gap-8">
      <section aria-label="Resumo" class="grid gap-4 md:grid-cols-3">
        <app-card>
          <p class="flex items-center gap-2 text-sm text-conteudo-suave">
            <svg lucideIcon="wallet" [size]="16" class="text-destaque" aria-hidden="true"></svg> Saldo em contas
          </p>
          <p class="tabular mt-2 text-2xl font-semibold">{{ resumo().saldo | moedaBrl }}</p>
        </app-card>
        <app-card>
          <p class="flex items-center gap-2 text-sm text-conteudo-suave">
            <svg lucideIcon="receipt" [size]="16" class="text-destaque" aria-hidden="true"></svg> Faturas em aberto
          </p>
          <p class="tabular mt-2 text-2xl font-semibold text-despesa">{{ resumo().faturas | moedaBrl }}</p>
        </app-card>
        <app-card>
          <p class="flex items-center gap-2 text-sm text-conteudo-suave">
            <svg lucideIcon="credit-card" [size]="16" class="text-destaque" aria-hidden="true"></svg> Limite disponível
          </p>
          <p class="tabular mt-2 text-2xl font-semibold">{{ resumo().disponivel | moedaBrl }}</p>
        </app-card>
      </section>

      <section aria-labelledby="titulo-contas">
        <h2 id="titulo-contas" class="mb-4 text-base font-semibold">Contas bancárias</h2>
        @if (contas().length) {
          <div class="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
            @for (conta of contas(); track conta.id) {
              <app-card interativo>
                <div class="flex items-center gap-3">
                  <span class="flex size-11 items-center justify-center rounded-xl bg-destaque-suave text-destaque" aria-hidden="true">
                    <svg [lucideIcon]="conta.icone" [size]="20"></svg>
                  </span>
                  <div class="min-w-0">
                    <h3 class="truncate font-semibold">{{ conta.nome }}</h3>
                    <p class="truncate text-xs text-conteudo-suave">{{ conta.rotuloTipo }}</p>
                  </div>
                </div>
                <p class="mt-5 text-xs text-conteudo-suave">Saldo disponível</p>
                <p class="tabular mt-0.5 text-xl font-semibold">{{ conta.saldo | moedaBrl }}</p>
                <div class="mt-4 flex items-center gap-3">
                  <app-progress-bar class="flex-1" [valor]="conta.participacao" altura="fina" [rotulo]="'Participação de ' + conta.nome + ' no saldo total'" />
                  <span class="tabular text-xs text-conteudo-suave">{{ conta.participacao | percentual }}</span>
                </div>
                <p class="tabular mt-4 border-t border-borda pt-3 text-xs text-conteudo-suave">
                  {{ conta.banco }}
                  @if (conta.agencia) {
                    · Ag. {{ conta.agencia }} · CC {{ conta.numero }}
                  }
                </p>
              </app-card>
            }
          </div>
        } @else {
          <app-card><app-empty-state icone="landmark" titulo="Nenhuma conta cadastrada" /></app-card>
        }
      </section>

      <section aria-labelledby="titulo-cartoes">
        <h2 id="titulo-cartoes" class="mb-4 text-base font-semibold">Cartões de crédito</h2>
        @if (cartoes().length) {
          <div class="grid gap-6 lg:grid-cols-2">
            @for (cartao of cartoes(); track cartao.id) {
              <app-card>
                <div class="grid gap-6 sm:grid-cols-[minmax(0,1fr)_minmax(0,1fr)] sm:items-center lg:grid-cols-1 2xl:grid-cols-[minmax(0,1fr)_minmax(0,1fr)]">
                  <app-cartao-visual [cartao]="cartao" />
                  <div class="flex flex-col gap-4">
                    <div>
                      <p class="text-xs text-conteudo-suave">Fatura atual</p>
                      <p class="tabular mt-0.5 text-2xl font-semibold">{{ cartao.faturaAtual | moedaBrl }}</p>
                    </div>
                    <div>
                      <div class="mb-2 flex justify-between text-xs">
                        <span class="text-conteudo-suave">Limite utilizado</span>
                        <span class="tabular font-medium" [class]="cartao.uso > 80 ? 'text-despesa' : 'text-conteudo'">
                          {{ cartao.uso | percentual }}
                        </span>
                      </div>
                      <app-progress-bar [valor]="cartao.uso" [alertarExcesso]="true" [rotulo]="'Uso do limite do ' + cartao.nome" />
                    </div>
                    <dl class="grid grid-cols-2 gap-3 text-sm">
                      <div>
                        <dt class="text-xs text-conteudo-suave">Limite total</dt>
                        <dd class="tabular font-medium">{{ cartao.limite | moedaBrl }}</dd>
                      </div>
                      <div>
                        <dt class="text-xs text-conteudo-suave">Disponível</dt>
                        <dd class="tabular font-medium text-receita">{{ cartao.disponivel | moedaBrl }}</dd>
                      </div>
                      <div>
                        <dt class="text-xs text-conteudo-suave">Fechamento</dt>
                        <dd class="tabular font-medium">{{ cartao.fechamento | dataBr }}</dd>
                      </div>
                      <div>
                        <dt class="text-xs text-conteudo-suave">Vencimento</dt>
                        <dd class="tabular font-medium">{{ cartao.vencimento | dataBr }}</dd>
                      </div>
                    </dl>
                  </div>
                </div>
              </app-card>
            }
          </div>
        } @else {
          <app-card><app-empty-state icone="credit-card" titulo="Nenhum cartão cadastrado" /></app-card>
        }
      </section>
    </div>
  `,
})
export class ContasPage {
  private readonly refs = inject(ReferenciasService);

  private readonly saldoTotal = computed(() => this.refs.contas().reduce((s, c) => s + c.saldo, 0));

  protected readonly contas = computed(() =>
    this.refs.contas().map((c) => ({
      ...c,
      icone: ICONE_TIPO_CONTA[c.tipo],
      rotuloTipo: TIPO_CONTA_ROTULO[c.tipo],
      participacao: this.saldoTotal() ? (c.saldo / this.saldoTotal()) * 100 : 0,
    })),
  );

  protected readonly cartoes = computed(() =>
    this.refs.cartoes().map((c) => ({
      ...c,
      uso: c.limite ? (c.faturaAtual / c.limite) * 100 : 0,
      disponivel: Math.max(0, c.limite - c.faturaAtual),
      fechamento: proximaData(c.diaFechamento),
      vencimento: proximaData(c.diaVencimento),
    })),
  );

  protected readonly resumo = computed(() => ({
    saldo: this.saldoTotal(),
    faturas: this.refs.cartoes().reduce((s, c) => s + c.faturaAtual, 0),
    disponivel: this.refs.cartoes().reduce((s, c) => s + Math.max(0, c.limite - c.faturaAtual), 0),
  }));
}
