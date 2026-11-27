import { Directive, ElementRef, inject, output } from '@angular/core';

/** Emite quando o usuário clica fora do elemento (ex.: fechar menus suspensos). */
@Directive({
  selector: '[appCliqueFora]',
  host: { '(document:click)': 'aoClicar($event)' },
})
export class CliqueForaDirective {
  readonly appCliqueFora = output<void>();
  private readonly elemento = inject<ElementRef<HTMLElement>>(ElementRef);

  protected aoClicar(evento: MouseEvent): void {
    if (!this.elemento.nativeElement.contains(evento.target as Node)) this.appCliqueFora.emit();
  }
}
