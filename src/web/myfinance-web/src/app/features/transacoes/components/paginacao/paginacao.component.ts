import { Component, computed, input, output } from '@angular/core';
import { ButtonComponent } from '../../../../shared/components/button/button.component';

@Component({
  selector: 'app-paginacao',
  imports: [ButtonComponent],
  host: { class: 'flex flex-col items-center justify-between gap-3 sm:flex-row' },
  template: `
    <p class="text-sm text-conteudo-suave" aria-live="polite">
      Mostrando <span class="tabular font-medium text-conteudo">{{ inicio() }}–{{ fim() }}</span> de
      <span class="tabular font-medium text-conteudo">{{ total() }}</span>
    </p>
    <nav class="flex items-center gap-1" aria-label="Paginação">
      <button
        type="button"
        appBotao
        variante="fantasma"
        tamanho="sm"
        apenasIcone
        icone="chevron-left"
        aria-label="Página anterior"
        [disabled]="pagina() <= 1"
        (click)="paginaChange.emit(pagina() - 1)"
      ></button>
      @for (p of paginas(); track $index) {
        @if (p === null) {
          <span class="px-1 text-sm text-conteudo-suave" aria-hidden="true">…</span>
        } @else {
          <button
            type="button"
            class="tabular inline-flex size-9 items-center justify-center rounded-[10px] text-sm font-medium transition-colors duration-150"
            [class]="p === pagina() ? 'bg-destaque-suave text-destaque' : 'text-conteudo-suave hover:bg-superficie-alta hover:text-conteudo'"
            [attr.aria-current]="p === pagina() ? 'page' : null"
            [attr.aria-label]="'Página ' + p"
            (click)="paginaChange.emit(p)"
          >
            {{ p }}
          </button>
        }
      }
      <button
        type="button"
        appBotao
        variante="fantasma"
        tamanho="sm"
        apenasIcone
        icone="chevron-right"
        aria-label="Próxima página"
        [disabled]="pagina() >= totalPaginas()"
        (click)="paginaChange.emit(pagina() + 1)"
      ></button>
    </nav>
  `,
})
export class PaginacaoComponent {
  readonly pagina = input.required<number>();
  readonly total = input.required<number>();
  readonly porPagina = input(10);
  readonly paginaChange = output<number>();

  protected readonly totalPaginas = computed(() => Math.max(1, Math.ceil(this.total() / this.porPagina())));
  protected readonly inicio = computed(() => (this.total() ? (this.pagina() - 1) * this.porPagina() + 1 : 0));
  protected readonly fim = computed(() => Math.min(this.total(), this.pagina() * this.porPagina()));

  /** Lista de páginas com reticências (null) quando há muitas. */
  protected readonly paginas = computed<(number | null)[]>(() => {
    const total = this.totalPaginas();
    const atual = this.pagina();
    if (total <= 7) return Array.from({ length: total }, (_, i) => i + 1);
    const lista: (number | null)[] = [1];
    const de = Math.max(2, atual - 1);
    const ate = Math.min(total - 1, atual + 1);
    if (de > 2) lista.push(null);
    for (let p = de; p <= ate; p++) lista.push(p);
    if (ate < total - 1) lista.push(null);
    lista.push(total);
    return lista;
  });
}
