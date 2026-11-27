import { Component, computed, effect, inject, input, signal, untracked } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';
import { map } from 'rxjs';
import { Transacao } from '../../core/models';
import { ReferenciasService } from '../../core/services/referencias.service';
import { ToastService } from '../../core/services/toast.service';
import { TransacaoModalService } from '../../core/services/transacao-modal.service';
import { TransacaoService } from '../../core/services/transacao.service';
import { deIso, hoje, somarMeses } from '../../core/utils/datas';
import { noPeriodo, somar } from '../../core/utils/financeiro';
import { BadgeComponent } from '../../shared/components/badge/badge.component';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { CardComponent } from '../../shared/components/card/card.component';
import { DialogoConfirmacaoComponent } from '../../shared/components/dialogo-confirmacao/dialogo-confirmacao.component';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';
import { IconeCategoriaComponent } from '../../shared/components/icone-categoria/icone-categoria.component';
import { InputComponent } from '../../shared/components/input/input.component';
import { OpcaoSelect, SelectComponent } from '../../shared/components/select/select.component';
import { DataBrPipe } from '../../shared/pipes/data-br.pipe';
import { MoedaBrlPipe } from '../../shared/pipes/moeda-brl.pipe';
import { PaginacaoComponent } from './components/paginacao/paginacao.component';

type Periodo = 'todos' | 'mes-atual' | 'mes-anterior' | '3-meses' | '6-meses' | 'personalizado';
type FiltroTipo = 'todos' | 'receita' | 'despesa';

const POR_PAGINA = 10;

const OPCOES_PERIODO: OpcaoSelect[] = [
  { valor: 'todos', rotulo: 'Todo o período' },
  { valor: 'mes-atual', rotulo: 'Este mês' },
  { valor: 'mes-anterior', rotulo: 'Mês anterior' },
  { valor: '3-meses', rotulo: 'Últimos 3 meses' },
  { valor: '6-meses', rotulo: 'Últimos 6 meses' },
  { valor: 'personalizado', rotulo: 'Personalizado' },
];

@Component({
  selector: 'app-transacoes-page',
  imports: [
    ReactiveFormsModule,
    CardComponent,
    ButtonComponent,
    BadgeComponent,
    InputComponent,
    SelectComponent,
    EmptyStateComponent,
    IconeCategoriaComponent,
    DialogoConfirmacaoComponent,
    PaginacaoComponent,
    MoedaBrlPipe,
    DataBrPipe,
  ],
  template: `
    <div class="flex flex-col gap-6">
      <!-- Filtros -->
      <app-card>
        <form [formGroup]="filtros" class="flex flex-col gap-4" (submit)="$event.preventDefault()">
          <div class="flex flex-col gap-4 lg:flex-row lg:items-end">
            <app-input
              class="flex-1"
              formControlName="busca"
              rotulo="Buscar"
              tipo="search"
              icone="search"
              placeholder="Descrição ou observação"
              autocomplete="off"
            />
            <app-select class="lg:w-52" formControlName="periodo" rotulo="Período" icone="calendar" [opcoes]="opcoesPeriodo" />
            <app-select
              class="lg:w-52"
              formControlName="categoriaId"
              rotulo="Categoria"
              icone="tags"
              placeholder="Todas as categorias"
              [opcoes]="opcoesCategoria()"
            />
            <fieldset class="lg:w-auto">
              <legend class="mb-1.5 text-sm font-medium text-conteudo">Tipo</legend>
              <div class="grid h-11 grid-cols-3 gap-1 rounded-controle border border-borda bg-superficie-alta p-1">
                @for (opcao of opcoesTipo; track opcao.valor) {
                  <label
                    class="flex cursor-pointer items-center justify-center rounded-[9px] px-3 text-sm font-medium transition-colors duration-150 has-[input:focus-visible]:outline-2 has-[input:focus-visible]:outline-destaque"
                    [class]="valoresFiltro().tipo === opcao.valor ? 'bg-superficie text-conteudo shadow-sm' : 'text-conteudo-suave hover:text-conteudo'"
                  >
                    <input type="radio" class="sr-only" formControlName="tipo" [value]="opcao.valor" />
                    {{ opcao.rotulo }}
                  </label>
                }
              </div>
            </fieldset>
          </div>

          @if (valoresFiltro().periodo === 'personalizado') {
            <div class="surgir grid gap-4 sm:grid-cols-2 lg:max-w-md">
              <app-input formControlName="dataInicio" rotulo="De" tipo="date" />
              <app-input formControlName="dataFim" rotulo="Até" tipo="date" />
            </div>
          }
        </form>
      </app-card>

      <!-- Resumo dos filtros -->
      <div class="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <div class="flex flex-wrap items-center gap-x-5 gap-y-1 text-sm">
          <span class="text-conteudo-suave">
            <span class="tabular font-medium text-conteudo">{{ filtradas().length }}</span>
            {{ filtradas().length === 1 ? 'transação' : 'transações' }}
          </span>
          <span class="text-conteudo-suave">
            Receitas <span class="tabular font-medium text-receita">{{ totais().receitas | moedaBrl }}</span>
          </span>
          <span class="text-conteudo-suave">
            Despesas <span class="tabular font-medium text-despesa">{{ totais().despesas | moedaBrl }}</span>
          </span>
        </div>
        <div class="flex gap-2">
          @if (filtrosAtivos()) {
            <button type="button" appBotao variante="fantasma" tamanho="sm" icone="rotate-ccw" (click)="limparFiltros()">
              Limpar filtros
            </button>
          }
          <button type="button" appBotao tamanho="sm" icone="plus" (click)="modal.abrirNova()">Nova transação</button>
        </div>
      </div>

      <app-card semPadding>
        @if (pagina().length) {
          <!-- Tabela (md+) -->
          <div class="hidden overflow-x-auto md:block">
            <table class="w-full text-left text-sm">
              <caption class="sr-only">Lista de transações</caption>
              <thead>
                <tr class="border-b border-borda text-xs uppercase tracking-wide text-conteudo-suave">
                  <th scope="col" class="px-6 py-3.5 font-medium">Data</th>
                  <th scope="col" class="px-4 py-3.5 font-medium">Descrição</th>
                  <th scope="col" class="px-4 py-3.5 font-medium">Categoria</th>
                  <th scope="col" class="hidden px-4 py-3.5 font-medium lg:table-cell">Conta</th>
                  <th scope="col" class="px-4 py-3.5 text-right font-medium">Valor</th>
                  <th scope="col" class="px-4 py-3.5 font-medium">Status</th>
                  <th scope="col" class="px-6 py-3.5 text-right font-medium"><span class="sr-only">Ações</span></th>
                </tr>
              </thead>
              <tbody class="divide-y divide-borda">
                @for (t of pagina(); track t.id) {
                  @let categoria = refs.categoriaPorId().get(t.categoriaId);
                  <tr class="group transition-colors duration-150 hover:bg-superficie-alta/60">
                    <td class="tabular whitespace-nowrap px-6 py-3.5 text-conteudo-suave">{{ t.data | dataBr }}</td>
                    <td class="max-w-64 px-4 py-3.5">
                      <p class="truncate font-medium text-conteudo">{{ t.descricao }}</p>
                      @if (t.observacao) {
                        <p class="truncate text-xs text-conteudo-suave">{{ t.observacao }}</p>
                      }
                    </td>
                    <td class="px-4 py-3.5">
                      <span class="flex items-center gap-2.5">
                        <app-icone-categoria [icone]="categoria?.icone ?? 'receipt'" [cor]="categoria?.cor ?? '#A1A1AA'" tamanho="sm" />
                        <span class="whitespace-nowrap text-conteudo">{{ categoria?.nome ?? '—' }}</span>
                      </span>
                    </td>
                    <td class="hidden whitespace-nowrap px-4 py-3.5 text-conteudo-suave lg:table-cell">
                      {{ refs.nomeContaPorId().get(t.contaId) ?? '—' }}
                    </td>
                    <td
                      class="tabular whitespace-nowrap px-4 py-3.5 text-right font-semibold"
                      [class]="t.tipo === 'receita' ? 'text-receita' : 'text-despesa'"
                    >
                      {{ (t.tipo === 'receita' ? t.valor : -t.valor) | moedaBrl: 'sinal' }}
                    </td>
                    <td class="px-4 py-3.5">
                      @if (t.status === 'efetivada') {
                        <app-badge variante="receita" [ponto]="true">{{ t.tipo === 'receita' ? 'Recebido' : 'Pago' }}</app-badge>
                      } @else {
                        <app-badge variante="aviso" [ponto]="true">Pendente</app-badge>
                      }
                    </td>
                    <td class="whitespace-nowrap px-6 py-3.5 text-right">
                      <div class="inline-flex gap-1 opacity-100 transition-opacity duration-150 lg:opacity-60 lg:group-hover:opacity-100 lg:focus-within:opacity-100">
                        <button
                          type="button"
                          appBotao
                          variante="fantasma"
                          tamanho="sm"
                          apenasIcone
                          icone="pencil"
                          [attr.aria-label]="'Editar ' + t.descricao"
                          (click)="modal.abrirEdicao(t)"
                        ></button>
                        <button
                          type="button"
                          appBotao
                          variante="fantasma"
                          tamanho="sm"
                          apenasIcone
                          icone="trash"
                          class="hover:text-despesa!"
                          [attr.aria-label]="'Excluir ' + t.descricao"
                          (click)="paraExcluir.set(t)"
                        ></button>
                      </div>
                    </td>
                  </tr>
                }
              </tbody>
            </table>
          </div>

          <!-- Lista (mobile) -->
          <ul class="divide-y divide-borda md:hidden">
            @for (t of pagina(); track t.id) {
              @let categoria = refs.categoriaPorId().get(t.categoriaId);
              <li class="flex items-center gap-3 px-4 py-3.5">
                <app-icone-categoria [icone]="categoria?.icone ?? 'receipt'" [cor]="categoria?.cor ?? '#A1A1AA'" />
                <div class="min-w-0 flex-1">
                  <p class="truncate text-sm font-medium">{{ t.descricao }}</p>
                  <p class="truncate text-xs text-conteudo-suave">
                    {{ t.data | dataBr }} · {{ categoria?.nome ?? '—' }}
                    @if (t.status === 'pendente') {
                      · <span class="text-[#FFD180]">Pendente</span>
                    }
                  </p>
                </div>
                <p class="tabular text-sm font-semibold" [class]="t.tipo === 'receita' ? 'text-receita' : 'text-despesa'">
                  {{ (t.tipo === 'receita' ? t.valor : -t.valor) | moedaBrl: 'sinal' }}
                </p>
                <div class="flex">
                  <button
                    type="button"
                    appBotao
                    variante="fantasma"
                    tamanho="sm"
                    apenasIcone
                    icone="pencil"
                    [attr.aria-label]="'Editar ' + t.descricao"
                    (click)="modal.abrirEdicao(t)"
                  ></button>
                  <button
                    type="button"
                    appBotao
                    variante="fantasma"
                    tamanho="sm"
                    apenasIcone
                    icone="trash"
                    [attr.aria-label]="'Excluir ' + t.descricao"
                    (click)="paraExcluir.set(t)"
                  ></button>
                </div>
              </li>
            }
          </ul>

          <div class="border-t border-borda px-4 py-4 sm:px-6">
            <app-paginacao
              [pagina]="paginaAtual()"
              [total]="filtradas().length"
              [porPagina]="porPagina"
              (paginaChange)="paginaAtual.set($event)"
            />
          </div>
        } @else {
          <app-empty-state
            icone="funnel"
            [titulo]="transacoes().length ? 'Nenhuma transação encontrada' : 'Nenhuma transação ainda'"
            [descricao]="
              transacoes().length
                ? 'Ajuste os filtros ou a busca para ver outros resultados.'
                : 'Registre receitas e despesas para acompanhar suas finanças.'
            "
          >
            @if (filtrosAtivos()) {
              <button type="button" appBotao variante="secundario" icone="rotate-ccw" (click)="limparFiltros()">Limpar filtros</button>
            } @else {
              <button type="button" appBotao icone="plus" (click)="modal.abrirNova()">Nova transação</button>
            }
          </app-empty-state>
        }
      </app-card>
    </div>

    <app-dialogo-confirmacao
      [aberto]="!!paraExcluir()"
      titulo="Excluir transação?"
      [mensagem]="'A transação “' + (paraExcluir()?.descricao ?? '') + '” será removida e os saldos serão recalculados.'"
      [carregando]="excluindo()"
      (confirmar)="excluir()"
      (cancelar)="paraExcluir.set(null)"
    />
  `,
})
export class TransacoesPage {
  /** Preenchido pela query string `?busca=` (busca do header). */
  readonly busca = input<string>();

  protected readonly refs = inject(ReferenciasService);
  protected readonly modal = inject(TransacaoModalService);
  private readonly service = inject(TransacaoService);
  private readonly toast = inject(ToastService);
  private readonly fb = inject(NonNullableFormBuilder);

  protected readonly transacoes = toSignal(this.service.listar(), { initialValue: [] });
  protected readonly opcoesPeriodo = OPCOES_PERIODO;
  protected readonly opcoesTipo: { valor: FiltroTipo; rotulo: string }[] = [
    { valor: 'todos', rotulo: 'Todos' },
    { valor: 'receita', rotulo: 'Receitas' },
    { valor: 'despesa', rotulo: 'Despesas' },
  ];
  protected readonly porPagina = POR_PAGINA;

  protected readonly filtros = this.fb.group({
    busca: '',
    periodo: this.fb.control<Periodo>('todos'),
    categoriaId: '',
    tipo: this.fb.control<FiltroTipo>('todos'),
    dataInicio: '',
    dataFim: '',
  });

  protected readonly valoresFiltro = toSignal(
    this.filtros.valueChanges.pipe(map(() => this.filtros.getRawValue())),
    { initialValue: this.filtros.getRawValue() },
  );

  protected readonly paginaAtual = signal(1);
  protected readonly paraExcluir = signal<Transacao | null>(null);
  protected readonly excluindo = signal(false);

  protected readonly opcoesCategoria = computed<OpcaoSelect[]>(() =>
    this.refs.categorias().map((c) => ({
      valor: c.id,
      rotulo: c.nome,
      grupo: c.tipo === 'receita' ? 'Receitas' : 'Despesas',
    })),
  );

  protected readonly filtrosAtivos = computed(() => {
    const f = this.valoresFiltro();
    return !!(f.busca || f.categoriaId || f.tipo !== 'todos' || f.periodo !== 'todos');
  });

  protected readonly filtradas = computed(() => {
    const f = this.valoresFiltro();
    const termo = f.busca.trim().toLocaleLowerCase('pt-BR');
    const intervalo = this.intervalo(f.periodo, f.dataInicio, f.dataFim);
    let lista = this.transacoes();
    if (intervalo) lista = noPeriodo(lista, intervalo.inicio, intervalo.fim);
    return lista
      .filter((t) => (f.tipo !== 'todos' ? t.tipo === f.tipo : true))
      .filter((t) => (f.categoriaId ? t.categoriaId === f.categoriaId : true))
      .filter(
        (t) =>
          !termo ||
          t.descricao.toLocaleLowerCase('pt-BR').includes(termo) ||
          (t.observacao ?? '').toLocaleLowerCase('pt-BR').includes(termo),
      )
      .slice()
      .sort((a, b) => b.data.localeCompare(a.data));
  });

  protected readonly totais = computed(() => ({
    receitas: somar(this.filtradas(), 'receita'),
    despesas: somar(this.filtradas(), 'despesa'),
  }));

  protected readonly pagina = computed(() => {
    const inicio = (this.paginaAtual() - 1) * POR_PAGINA;
    return this.filtradas().slice(inicio, inicio + POR_PAGINA);
  });

  constructor() {
    // Busca vinda do header: aplica o termo sobre os filtros limpos, para não
    // esconder resultados por causa de um filtro de tipo/categoria esquecido.
    effect(() => {
      const termo = this.busca();
      untracked(() => {
        if (termo) this.filtros.reset({ busca: termo });
      });
    });

    // Volta para a primeira página quando os filtros mudam.
    effect(() => {
      this.valoresFiltro();
      untracked(() => this.paginaAtual.set(1));
    });

    // Se uma exclusão esvaziar a última página, recua uma página.
    effect(() => {
      const totalPaginas = Math.max(1, Math.ceil(this.filtradas().length / POR_PAGINA));
      if (untracked(this.paginaAtual) > totalPaginas) this.paginaAtual.set(totalPaginas);
    });
  }

  protected limparFiltros(): void {
    this.filtros.reset();
  }

  protected excluir(): void {
    const alvo = this.paraExcluir();
    if (!alvo) return;
    this.excluindo.set(true);
    this.service.excluir(alvo.id).subscribe({
      next: () => {
        this.excluindo.set(false);
        this.paraExcluir.set(null);
        this.toast.sucesso('Transação excluída.');
      },
      error: () => {
        this.excluindo.set(false);
        this.toast.erro('Não foi possível excluir a transação.');
      },
    });
  }

  private intervalo(periodo: Periodo, de: string, ate: string): { inicio: Date; fim: Date } | null {
    const ref = hoje();
    const fimDoMes = (d: Date) => new Date(d.getFullYear(), d.getMonth() + 1, 0);
    switch (periodo) {
      case 'mes-atual':
        return { inicio: somarMeses(ref, 0), fim: fimDoMes(ref) };
      case 'mes-anterior': {
        const inicio = somarMeses(ref, -1);
        return { inicio, fim: fimDoMes(inicio) };
      }
      case '3-meses':
        return { inicio: somarMeses(ref, -2), fim: fimDoMes(ref) };
      case '6-meses':
        return { inicio: somarMeses(ref, -5), fim: fimDoMes(ref) };
      case 'personalizado':
        if (!de && !ate) return null;
        return {
          inicio: de ? deIso(de) : new Date(1970, 0, 1),
          fim: ate ? deIso(ate) : new Date(9999, 11, 31),
        };
      default:
        return null;
    }
  }
}
