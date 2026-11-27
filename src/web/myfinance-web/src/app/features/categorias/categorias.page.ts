import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { LucideDynamicIcon } from '@lucide/angular';
import { Categoria, TipoTransacao } from '../../core/models';
import { ReferenciasService } from '../../core/services/referencias.service';
import { TransacaoService } from '../../core/services/transacao.service';
import { chaveMes, hoje, nomeMes } from '../../core/utils/datas';
import { doMes, efetivadas } from '../../core/utils/financeiro';
import { BadgeComponent } from '../../shared/components/badge/badge.component';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { CardComponent } from '../../shared/components/card/card.component';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';
import { IconeCategoriaComponent } from '../../shared/components/icone-categoria/icone-categoria.component';
import { ProgressBarComponent } from '../../shared/components/progress-bar/progress-bar.component';
import { MoedaBrlPipe } from '../../shared/pipes/moeda-brl.pipe';
import { PercentualPipe } from '../../shared/pipes/percentual.pipe';
import { CategoriaFormComponent } from './components/categoria-form/categoria-form.component';

interface CategoriaComUso {
  categoria: Categoria;
  total: number;
  percentual: number | null;
  excedido: boolean;
}

@Component({
  selector: 'app-categorias-page',
  imports: [
    LucideDynamicIcon,
    CardComponent,
    ButtonComponent,
    BadgeComponent,
    EmptyStateComponent,
    IconeCategoriaComponent,
    ProgressBarComponent,
    CategoriaFormComponent,
    MoedaBrlPipe,
    PercentualPipe,
  ],
  template: `
    <div class="flex flex-col gap-6">
      <!-- Resumo do orçamento -->
      <section aria-label="Resumo do orçamento" class="grid gap-4 md:grid-cols-3">
        <app-card>
          <p class="text-sm text-conteudo-suave">Orçamento de {{ nomeMesAtual }}</p>
          <p class="tabular mt-2 text-2xl font-semibold">{{ resumo().orcamento | moedaBrl }}</p>
          <p class="mt-1 text-xs text-conteudo-suave">Soma dos limites das categorias</p>
        </app-card>
        <app-card>
          <p class="text-sm text-conteudo-suave">Gasto até agora</p>
          <p class="tabular mt-2 text-2xl font-semibold">{{ resumo().gasto | moedaBrl }}</p>
          <app-progress-bar
            class="mt-3"
            [valor]="resumo().percentual"
            [alertarExcesso]="true"
            rotulo="Uso do orçamento total"
            altura="fina"
          />
        </app-card>
        <app-card>
          <p class="text-sm text-conteudo-suave">Categorias acima do limite</p>
          <p class="tabular mt-2 text-2xl font-semibold" [class.text-despesa]="resumo().excedidas > 0">
            {{ resumo().excedidas }}
          </p>
          <p class="mt-1 text-xs text-conteudo-suave">
            @if (resumo().excedidas) {
              Revise os gastos dessas categorias
            } @else {
              Tudo dentro do planejado
            }
          </p>
        </app-card>
      </section>

      <div class="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <div role="group" aria-label="Tipo de categoria" class="inline-flex self-start rounded-controle border border-borda bg-superficie p-1">
          @for (aba of abas; track aba.valor) {
            <button
              type="button"
              [attr.aria-pressed]="tipo() === aba.valor"
              class="h-9 rounded-[10px] px-4 text-sm font-medium transition-colors duration-150"
              [class]="tipo() === aba.valor ? 'bg-destaque-suave text-destaque' : 'text-conteudo-suave hover:text-conteudo'"
              (click)="tipo.set(aba.valor)"
            >
              {{ aba.rotulo }}
            </button>
          }
        </div>
        <button type="button" appBotao icone="plus" (click)="abrirNova()">Nova categoria</button>
      </div>

      @if (lista().length) {
        <section class="grid gap-4 sm:grid-cols-2 xl:grid-cols-3 2xl:grid-cols-4" [attr.aria-label]="tipo() === 'despesa' ? 'Categorias de despesa' : 'Categorias de receita'">
          @for (item of lista(); track item.categoria.id) {
            <app-card interativo>
              <div class="flex items-start gap-3">
                <app-icone-categoria [icone]="item.categoria.icone" [cor]="item.categoria.cor" tamanho="lg" />
                <div class="min-w-0 flex-1">
                  <h3 class="truncate font-semibold">{{ item.categoria.nome }}</h3>
                  <p class="text-xs text-conteudo-suave">
                    {{ item.categoria.tipo === 'despesa' ? 'Gasto em ' : 'Recebido em ' }}{{ nomeMesAtual }}
                  </p>
                </div>
                <button
                  type="button"
                  appBotao
                  variante="fantasma"
                  tamanho="sm"
                  apenasIcone
                  icone="pencil"
                  [attr.aria-label]="'Editar categoria ' + item.categoria.nome"
                  (click)="abrirEdicao(item.categoria)"
                ></button>
              </div>

              <div class="mt-5 flex items-end justify-between gap-2">
                <p class="tabular text-xl font-semibold" [class]="item.categoria.tipo === 'receita' ? 'text-receita' : 'text-conteudo'">
                  {{ item.total | moedaBrl }}
                </p>
                @if (item.categoria.limiteMensal) {
                  <p class="tabular text-xs text-conteudo-suave">de {{ item.categoria.limiteMensal | moedaBrl }}</p>
                }
              </div>

              @if (item.percentual !== null) {
                <app-progress-bar
                  class="mt-3"
                  [valor]="item.percentual"
                  [alertarExcesso]="true"
                  [rotulo]="'Uso do limite de ' + item.categoria.nome"
                />
                <div class="mt-2.5 flex items-center justify-between text-xs">
                  @if (item.excedido) {
                    <span class="font-medium text-despesa">
                      Excedeu {{ item.total - (item.categoria.limiteMensal ?? 0) | moedaBrl }}
                    </span>
                    <app-badge variante="despesa">{{ item.percentual | percentual }}</app-badge>
                  } @else {
                    <span class="text-conteudo-suave">
                      Restam {{ (item.categoria.limiteMensal ?? 0) - item.total | moedaBrl }}
                    </span>
                    <span class="tabular font-medium" [class]="item.percentual >= 85 ? 'text-[#FFD180]' : 'text-conteudo-suave'">
                      {{ item.percentual | percentual }}
                    </span>
                  }
                </div>
              } @else if (item.categoria.tipo === 'despesa') {
                <button
                  type="button"
                  class="mt-3 inline-flex items-center gap-1.5 self-start rounded-md text-xs font-medium text-destaque transition-colors duration-150 hover:text-destaque-escuro"
                  (click)="abrirEdicao(item.categoria)"
                >
                  <svg lucideIcon="plus" [size]="14" aria-hidden="true"></svg>
                  Definir limite mensal
                </button>
              }
            </app-card>
          }
        </section>
      } @else {
        <app-card>
          <app-empty-state icone="tags" titulo="Nenhuma categoria" descricao="Crie categorias para organizar suas transações.">
            <button type="button" appBotao icone="plus" (click)="abrirNova()">Nova categoria</button>
          </app-empty-state>
        </app-card>
      }
    </div>

    <app-categoria-form [aberto]="formAberto()" [categoria]="emEdicao()" (fechar)="formAberto.set(false)" />
  `,
})
export class CategoriasPage {
  private readonly refs = inject(ReferenciasService);
  private readonly transacoes = toSignal(inject(TransacaoService).listar(), { initialValue: [] });

  protected readonly nomeMesAtual = nomeMes(hoje().getMonth(), 'longo');
  protected readonly abas: { valor: TipoTransacao; rotulo: string }[] = [
    { valor: 'despesa', rotulo: 'Despesas' },
    { valor: 'receita', rotulo: 'Receitas' },
  ];
  protected readonly tipo = signal<TipoTransacao>('despesa');
  protected readonly formAberto = signal(false);
  protected readonly emEdicao = signal<Categoria | null>(null);

  private readonly totaisDoMes = computed(() => {
    const mapa = new Map<string, number>();
    for (const t of efetivadas(doMes(this.transacoes(), chaveMes(hoje())))) {
      mapa.set(t.categoriaId, (mapa.get(t.categoriaId) ?? 0) + t.valor);
    }
    return mapa;
  });

  private readonly comUso = computed<CategoriaComUso[]>(() =>
    this.refs.categorias().map((categoria) => {
      const total = this.totaisDoMes().get(categoria.id) ?? 0;
      const limite = categoria.tipo === 'despesa' ? categoria.limiteMensal : undefined;
      const percentual = limite ? (total / limite) * 100 : null;
      return { categoria, total, percentual, excedido: percentual !== null && percentual > 100 };
    }),
  );

  protected readonly lista = computed(() =>
    this.comUso()
      .filter((c) => c.categoria.tipo === this.tipo())
      .sort((a, b) => (b.percentual ?? -1) - (a.percentual ?? -1) || b.total - a.total),
  );

  protected readonly resumo = computed(() => {
    const despesas = this.comUso().filter((c) => c.categoria.tipo === 'despesa');
    const orcamento = despesas.reduce((s, c) => s + (c.categoria.limiteMensal ?? 0), 0);
    const gasto = despesas.reduce((s, c) => s + c.total, 0);
    return {
      orcamento,
      gasto,
      percentual: orcamento ? (gasto / orcamento) * 100 : 0,
      excedidas: despesas.filter((c) => c.excedido).length,
    };
  });

  protected abrirNova(): void {
    this.emEdicao.set(null);
    this.formAberto.set(true);
  }

  protected abrirEdicao(categoria: Categoria): void {
    this.emEdicao.set(categoria);
    this.formAberto.set(true);
  }
}
