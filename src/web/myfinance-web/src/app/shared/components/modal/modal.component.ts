import { Component, ElementRef, effect, input, output, viewChild } from '@angular/core';
import { LucideDynamicIcon } from '@lucide/angular';

let sequencia = 0;

/**
 * Modal baseado em `<dialog>` nativo: foco preso, Esc para fechar e backdrop acessível.
 * O conteúdo só é renderizado enquanto aberto, o que reinicia formulários a cada abertura.
 * Rodapé: projete elementos com o atributo `modal-rodape`.
 */
@Component({
  selector: 'app-modal',
  imports: [LucideDynamicIcon],
  template: `
    <dialog
      #dialogo
      [attr.aria-labelledby]="tituloId"
      [attr.aria-describedby]="descricao() ? tituloId + '-desc' : null"
      class="modal-entrada m-auto max-h-[calc(100dvh-2rem)] w-[calc(100%-2rem)] overflow-hidden rounded-card border border-borda bg-superficie p-0 text-conteudo shadow-elevada backdrop:bg-transparent"
      [class]="larguras[tamanho()]"
      (cancel)="aoCancelar($event)"
      (click)="aoClicarFundo($event)"
    >
      @if (aberto()) {
        <div class="flex max-h-[calc(100dvh-2rem)] flex-col">
          <header class="flex items-start justify-between gap-4 border-b border-borda px-6 py-5">
            <div>
              <h2 [id]="tituloId" class="text-lg font-semibold">{{ titulo() }}</h2>
              @if (descricao()) {
                <p [id]="tituloId + '-desc'" class="mt-1 text-sm text-conteudo-suave">{{ descricao() }}</p>
              }
            </div>
            <button
              type="button"
              class="-mr-2 -mt-1 inline-flex size-9 items-center justify-center rounded-[10px] text-conteudo-suave transition-colors duration-150 hover:bg-superficie-alta hover:text-conteudo"
              aria-label="Fechar"
              (click)="fechar.emit()"
            >
              <svg lucideIcon="x" [size]="18" aria-hidden="true"></svg>
            </button>
          </header>
          <div class="overflow-y-auto px-6 py-5">
            <ng-content />
          </div>
          <footer class="flex flex-col-reverse gap-2 border-t border-borda px-6 py-4 empty:hidden sm:flex-row sm:justify-end">
            <ng-content select="[modal-rodape]" />
          </footer>
        </div>
      }
    </dialog>
  `,
})
export class ModalComponent {
  readonly aberto = input.required<boolean>();
  readonly titulo = input.required<string>();
  readonly descricao = input<string>();
  readonly tamanho = input<'sm' | 'md' | 'lg'>('md');
  readonly fechar = output<void>();

  protected readonly tituloId = `modal-titulo-${++sequencia}`;
  protected readonly larguras = { sm: 'max-w-md', md: 'max-w-lg', lg: 'max-w-2xl' } as const;
  private readonly dialogo = viewChild.required<ElementRef<HTMLDialogElement>>('dialogo');

  constructor() {
    effect(() => {
      const el = this.dialogo().nativeElement;
      if (this.aberto() && !el.open) el.showModal();
      if (!this.aberto() && el.open) el.close();
    });
  }

  protected aoCancelar(evento: Event): void {
    evento.preventDefault();
    this.fechar.emit();
  }

  /** Clique no backdrop (área do próprio dialog fora do conteúdo) fecha o modal. */
  protected aoClicarFundo(evento: MouseEvent): void {
    if (evento.target === this.dialogo().nativeElement) this.fechar.emit();
  }
}
