import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';
import { LucideDynamicIcon } from '@lucide/angular';
import { map } from 'rxjs';
import { CORES_GRAFICO } from '../../core/config/graficos';
import { ReferenciasService } from '../../core/services/referencias.service';
import { ToastService } from '../../core/services/toast.service';
import { TransacaoService } from '../../core/services/transacao.service';
import { MesReferencia, deIso, hoje, mesesEntre, ultimosMeses } from '../../core/utils/datas';
import { efetivadas, gastosPorCategoria, noPeriodo, resumoPorMes, somar } from '../../core/utils/financeiro';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { CardComponent } from '../../shared/components/card/card.component';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';
import { GraficoBarrasComponent, SerieBarras } from '../../shared/components/graficos/grafico-barras.component';
import { FatiaRosca, GraficoRoscaComponent } from '../../shared/components/graficos/grafico-rosca.component';
import { IconeCategoriaComponent } from '../../shared/components/icone-categoria/icone-categoria.component';
import { InputComponent } from '../../shared/components/input/input.component';
import { ProgressBarComponent } from '../../shared/components/progress-bar/progress-bar.component';
import { OpcaoSelect, SelectComponent } from '../../shared/components/select/select.component';
import { CliqueForaDirective } from '../../shared/directives/clique-fora.directive';
import { MoedaBrlPipe } from '../../shared/pipes/moeda-brl.pipe';
import { PercentualPipe } from '../../shared/pipes/percentual.pipe';

type PeriodoRelatorio = '3' | '6' | '1' | 'anterior' | 'personalizado';

const OPCOES_PERIODO: OpcaoSelect[] = [
  { valor: '6', rotulo: 'Últimos 6 meses' },
  { valor: '3', rotulo: 'Últimos 3 meses' },
  { valor: '1', rotulo: 'Este mês' },
  { valor: 'anterior', rotulo: 'Mês anterior' },
  { valor: 'personalizado', rotulo: 'Personalizado' },
];

const MAX_CATEGORIAS_EMPILHADAS = 5;

@Component({
  selector: 'app-relatorios-page',
  imports: [
    ReactiveFormsModule,
    LucideDynamicIcon,
    CardComponent,
    ButtonComponent,
    InputComponent,
    SelectComponent,
    EmptyStateComponent,
    IconeCategoriaComponent,
    ProgressBarComponent,
    GraficoBarrasComponent,
    GraficoRoscaComponent,
    CliqueForaDirective,
    MoedaBrlPipe,
    PercentualPipe,
  ],
  template: `
    <div class="flex flex-col gap-6">
      <!-- Filtros e exportação -->
      <app-card>
        <form [formGroup]="filtros" class="flex flex-col gap-4 md:flex-row md:items-end" (submit)="$event.preventDefault()">
          <app-select class="md:w-60" formControlName="periodo" rotulo="Período" icone="calendar-days" [opcoes]="opcoesPeriodo" />
          @if (valores().periodo === 'personalizado') {
            <app-input class="md:w-44" formControlName="de" rotulo="De" tipo="date" />
            <app-input class="md:w-44" formControlName="ate" rotulo="Até" tipo="date" />
          }
          <p class="text-sm text-conteudo-suave md:mb-3 md:flex-1">
            {{ meses().length }} {{ meses().length === 1 ? 'mês' : 'meses' }} analisados
            @if (meses().length) {
              · {{ meses()[0]!.rotulo }} a {{ meses()[meses().length - 1]!.rotulo }}
            }
          </p>
          <div class="relative" (appCliqueFora)="menuExportar.set(false)" (keydown.escape)="menuExportar.set(false)">
            <button
              type="button"
              appBotao
              variante="secundario"
              icone="download"
              aria-haspopup="menu"
              [attr.aria-expanded]="menuExportar()"
              aria-controls="menu-exportar"
              (click)="menuExportar.set(!menuExportar())"
            >
              Exportar
              <svg lucideIcon="chevron-down" [size]="16" aria-hidden="true"></svg>
            </button>
            @if (menuExportar()) {
              <ul
                id="menu-exportar"
                role="menu"
                class="surgir absolute right-0 z-20 mt-2 w-52 rounded-controle border border-borda bg-superficie-alta p-1.5 shadow-elevada"
              >
                @for (formato of formatosExportacao; track formato.rotulo) {
                  <li role="none">
                    <button
                      type="button"
                      role="menuitem"
                      class="flex w-full items-center gap-2.5 rounded-lg px-3 py-2 text-left text-sm text-conteudo transition-colors duration-150 hover:bg-superficie"
                      (click)="exportar(formato.rotulo)"
                    >
                      <svg [lucideIcon]="formato.icone" [size]="16" class="text-destaque" aria-hidden="true"></svg>
                      {{ formato.rotulo }}
                    </button>
                  </li>
                }
              </ul>
            }
          </div>
        </form>
      </app-card>

      <!-- Indicadores -->
      <section aria-label="Indicadores do período" class="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <app-card>
          <p class="text-sm text-conteudo-suave">Receitas</p>
          <p class="tabular mt-2 text-2xl font-semibold text-receita">{{ indicadores().receitas | moedaBrl }}</p>
          <p class="tabular mt-1 text-xs text-conteudo-suave">Média de {{ indicadores().mediaReceitas | moedaBrl }}/mês</p>
        </app-card>
        <app-card>
          <p class="text-sm text-conteudo-suave">Despesas</p>
          <p class="tabular mt-2 text-2xl font-semibold text-despesa">{{ indicadores().despesas | moedaBrl }}</p>
          <p class="tabular mt-1 text-xs text-conteudo-suave">Média de {{ indicadores().mediaDespesas | moedaBrl }}/mês</p>
        </app-card>
        <app-card>
          <p class="text-sm text-conteudo-suave">Resultado do período</p>
          <p class="tabular mt-2 text-2xl font-semibold" [class]="indicadores().resultado >= 0 ? 'text-conteudo' : 'text-despesa'">
            {{ indicadores().resultado | moedaBrl }}
          </p>
          <p class="mt-1 text-xs text-conteudo-suave">Receitas menos despesas</p>
        </app-card>
        <app-card>
          <p class="text-sm text-conteudo-suave">Taxa de poupança</p>
          <p class="tabular mt-2 text-2xl font-semibold text-destaque">{{ indicadores().taxaPoupanca | percentual }}</p>
          <app-progress-bar class="mt-3" [valor]="indicadores().taxaPoupanca" altura="fina" rotulo="Taxa de poupança do período" />
        </app-card>
      </section>

      @if (doPeriodo().length) {
        <section class="grid gap-6 xl:grid-cols-2">
          <app-card titulo="Receitas x despesas" subtitulo="Comparativo mês a mês">
            <app-grafico-barras
              [rotulos]="rotulosMeses()"
              [series]="seriesComparativo()"
              [altura]="280"
              descricao="Receitas e despesas por mês no período selecionado"
            />
          </app-card>
          <app-card titulo="Despesas por categoria" subtitulo="Principais categorias em cada mês">
            <app-grafico-barras
              [rotulos]="rotulosMeses()"
              [series]="seriesCategorias()"
              [empilhado]="true"
              [altura]="280"
              descricao="Despesas por categoria em cada mês do período"
            />
          </app-card>
        </section>

        <section class="grid gap-6 xl:grid-cols-3">
          <app-card titulo="Distribuição" subtitulo="Participação das despesas">
            <app-grafico-rosca
              [fatias]="fatias()"
              rotuloTotal="Total gasto"
              [limiteLegenda]="5"
              descricao="Distribuição das despesas do período por categoria"
            />
          </app-card>

          <app-card class="xl:col-span-2" titulo="Resumo por categoria" subtitulo="Despesas efetivadas no período" semPadding>
            <div class="overflow-x-auto">
              <table class="w-full text-left text-sm">
                <caption class="sr-only">Resumo de despesas por categoria</caption>
                <thead>
                  <tr class="border-y border-borda text-xs uppercase tracking-wide text-conteudo-suave">
                    <th scope="col" class="px-6 py-3 font-medium">Categoria</th>
                    <th scope="col" class="px-4 py-3 text-right font-medium">Total</th>
                    <th scope="col" class="hidden px-4 py-3 text-right font-medium sm:table-cell">Média/mês</th>
                    <th scope="col" class="hidden px-4 py-3 text-right font-medium md:table-cell">Limite/mês</th>
                    <th scope="col" class="px-6 py-3 font-medium">Participação</th>
                  </tr>
                </thead>
                <tbody class="divide-y divide-borda">
                  @for (linha of resumoCategorias(); track linha.categoria.id) {
                    <tr class="transition-colors duration-150 hover:bg-superficie-alta/60">
                      <td class="px-6 py-3">
                        <span class="flex items-center gap-2.5">
                          <app-icone-categoria [icone]="linha.categoria.icone" [cor]="linha.categoria.cor" tamanho="sm" />
                          <span class="font-medium">{{ linha.categoria.nome }}</span>
                        </span>
                      </td>
                      <td class="tabular whitespace-nowrap px-4 py-3 text-right font-semibold">{{ linha.total | moedaBrl }}</td>
                      <td class="tabular hidden whitespace-nowrap px-4 py-3 text-right text-conteudo-suave sm:table-cell">
                        {{ linha.media | moedaBrl }}
                      </td>
                      <td
                        class="tabular hidden whitespace-nowrap px-4 py-3 text-right md:table-cell"
                        [class]="linha.acimaDoLimite ? 'text-despesa' : 'text-conteudo-suave'"
                      >
                        {{ linha.categoria.limiteMensal ? (linha.categoria.limiteMensal | moedaBrl) : '—' }}
                      </td>
                      <td class="px-6 py-3">
                        <div class="flex min-w-32 items-center gap-3">
                          <app-progress-bar class="flex-1" [valor]="linha.percentual" altura="fina" [rotulo]="'Participação de ' + linha.categoria.nome" />
                          <span class="tabular w-11 text-right text-xs text-conteudo-suave">{{ linha.percentual | percentual }}</span>
                        </div>
                      </td>
                    </tr>
                  }
                </tbody>
              </table>
            </div>
          </app-card>
        </section>
      } @else {
        <app-card>
          <app-empty-state icone="chart-column" titulo="Sem dados no período" descricao="Escolha outro período para ver os relatórios." />
        </app-card>
      }
    </div>
  `,
})
export class RelatoriosPage {
  private readonly refs = inject(ReferenciasService);
  private readonly toast = inject(ToastService);
  private readonly transacoes = toSignal(inject(TransacaoService).listar(), { initialValue: [] });

  protected readonly opcoesPeriodo = OPCOES_PERIODO;
  protected readonly menuExportar = signal(false);
  protected readonly formatosExportacao = [
    { rotulo: 'Exportar PDF', icone: 'file-text' },
    { rotulo: 'Exportar CSV', icone: 'file-spreadsheet' },
  ];

  protected readonly filtros = inject(NonNullableFormBuilder).group({
    periodo: '6' as PeriodoRelatorio,
    de: '',
    ate: '',
  });

  protected readonly valores = toSignal(this.filtros.valueChanges.pipe(map(() => this.filtros.getRawValue())), {
    initialValue: this.filtros.getRawValue(),
  });

  /** Meses cobertos pelo período escolhido. */
  protected readonly meses = computed<MesReferencia[]>(() => {
    const { periodo, de, ate } = this.valores();
    switch (periodo) {
      case '1':
        return ultimosMeses(1);
      case '3':
        return ultimosMeses(3);
      case 'anterior':
        return ultimosMeses(2).slice(0, 1);
      case 'personalizado': {
        if (!de || !ate || de > ate) return [];
        const fim = deIso(ate);
        return ultimosMeses(mesesEntre(deIso(de), fim) + 1, fim);
      }
      default:
        return ultimosMeses(6);
    }
  });

  protected readonly rotulosMeses = computed(() => this.meses().map((m) => `${m.rotulo}/${String(m.inicio.getFullYear()).slice(2)}`));

  protected readonly doPeriodo = computed(() => {
    const meses = this.meses();
    if (!meses.length) return [];
    const { periodo, de, ate } = this.valores();
    const inicio = periodo === 'personalizado' ? deIso(de) : meses[0]!.inicio;
    const fim = periodo === 'personalizado' ? deIso(ate) : meses[meses.length - 1]!.fim;
    // Relatórios consideram apenas o que já aconteceu.
    const limite = fim > hoje() ? hoje() : fim;
    return efetivadas(noPeriodo(this.transacoes(), inicio, limite));
  });

  private readonly resumoMensal = computed(() => resumoPorMes(this.doPeriodo(), this.meses()));

  protected readonly indicadores = computed(() => {
    const receitas = somar(this.doPeriodo(), 'receita');
    const despesas = somar(this.doPeriodo(), 'despesa');
    const n = Math.max(1, this.meses().length);
    return {
      receitas,
      despesas,
      resultado: receitas - despesas,
      mediaReceitas: receitas / n,
      mediaDespesas: despesas / n,
      taxaPoupanca: receitas > 0 ? Math.max(0, ((receitas - despesas) / receitas) * 100) : 0,
    };
  });

  protected readonly seriesComparativo = computed<SerieBarras[]>(() => [
    { rotulo: 'Receitas', valores: this.resumoMensal().map((r) => r.receitas), cor: CORES_GRAFICO.receita },
    { rotulo: 'Despesas', valores: this.resumoMensal().map((r) => r.despesas), cor: CORES_GRAFICO.despesa },
  ]);

  private readonly gastos = computed(() => gastosPorCategoria(this.doPeriodo(), this.refs.categorias()));

  protected readonly seriesCategorias = computed<SerieBarras[]>(() => {
    const principais = this.gastos().slice(0, MAX_CATEGORIAS_EMPILHADAS).map((g) => g.categoria);
    const idsPrincipais = new Set(principais.map((c) => c.id));
    const despesas = this.doPeriodo().filter((t) => t.tipo === 'despesa');
    const totalNoMes = (mes: MesReferencia, filtro: (categoriaId: string) => boolean) =>
      despesas
        .filter((t) => t.data.startsWith(mes.chave) && filtro(t.categoriaId))
        .reduce((s, t) => s + t.valor, 0);

    const series: SerieBarras[] = principais.map((c) => ({
      rotulo: c.nome,
      cor: c.cor,
      valores: this.meses().map((m) => totalNoMes(m, (id) => id === c.id)),
    }));
    if (this.gastos().length > MAX_CATEGORIAS_EMPILHADAS) {
      series.push({
        rotulo: 'Outras',
        cor: '#52525B',
        valores: this.meses().map((m) => totalNoMes(m, (id) => !idsPrincipais.has(id))),
      });
    }
    return series;
  });

  protected readonly fatias = computed<FatiaRosca[]>(() =>
    this.gastos().map((g) => ({ rotulo: g.categoria.nome, valor: g.total, cor: g.categoria.cor })),
  );

  protected readonly resumoCategorias = computed(() => {
    const n = Math.max(1, this.meses().length);
    return this.gastos().map((g) => {
      const media = g.total / n;
      return {
        ...g,
        media,
        acimaDoLimite: !!g.categoria.limiteMensal && media > g.categoria.limiteMensal,
      };
    });
  });

  protected exportar(formato: string): void {
    this.menuExportar.set(false);
    this.toast.info(`${formato}: disponível em breve.`);
  }
}
