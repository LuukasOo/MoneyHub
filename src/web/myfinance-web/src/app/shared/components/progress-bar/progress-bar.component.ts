import { Component, computed, input } from '@angular/core';

/**
 * Barra de progresso. Fica em laranja até 100% e muda para vermelho suave
 * quando `alertarExcesso` está ativo e o valor ultrapassa o máximo.
 */
@Component({
  selector: 'app-progress-bar',
  host: { class: 'block' },
  template: `
    <div
      role="progressbar"
      [attr.aria-valuenow]="valorArredondado()"
      aria-valuemin="0"
      [attr.aria-valuemax]="100"
      [attr.aria-label]="rotulo()"
      class="w-full overflow-hidden rounded-full bg-superficie-alta"
      [class]="altura() === 'fina' ? 'h-1.5' : 'h-2.5'"
    >
      <div
        class="h-full rounded-full transition-[width] duration-500 ease-out"
        [class]="excedido() ? 'bg-despesa' : 'bg-destaque'"
        [style.width.%]="largura()"
      ></div>
    </div>
  `,
})
export class ProgressBarComponent {
  /** Percentual (0 a 100+). */
  readonly valor = input.required<number>();
  readonly rotulo = input<string>('Progresso');
  readonly alertarExcesso = input(false);
  readonly altura = input<'fina' | 'normal'>('normal');

  protected readonly valorArredondado = computed(() => Math.round(this.valor()));
  protected readonly largura = computed(() => Math.min(100, Math.max(0, this.valor())));
  protected readonly excedido = computed(() => this.alertarExcesso() && this.valor() > 100);
}
