import { Directive, ElementRef, afterNextRender, inject, input } from '@angular/core';

/** Foca o elemento após a renderização. Útil no primeiro campo de modais. */
@Directive({ selector: '[appAutofoco]' })
export class AutofocoDirective {
  readonly appAutofoco = input<boolean | ''>(true);
  private readonly elemento = inject<ElementRef<HTMLElement>>(ElementRef);

  constructor() {
    afterNextRender(() => {
      if (this.appAutofoco() !== false) this.elemento.nativeElement.focus({ preventScroll: true });
    });
  }
}
