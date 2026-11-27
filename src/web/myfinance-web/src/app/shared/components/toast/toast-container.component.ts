import { Component, inject } from '@angular/core';
import { LucideDynamicIcon } from '@lucide/angular';
import { ToastService, TipoToast } from '../../../core/services/toast.service';

@Component({
  selector: 'app-toast-container',
  imports: [LucideDynamicIcon],
  host: {
    class:
      'pointer-events-none fixed inset-x-0 bottom-20 z-[60] flex flex-col items-center gap-2 px-4 lg:bottom-6 lg:items-end lg:px-6',
    role: 'status',
    'aria-live': 'polite',
  },
  template: `
    @for (toast of toastService.toasts(); track toast.id) {
      <div
        class="surgir pointer-events-auto flex w-full max-w-sm items-center gap-3 rounded-controle border border-borda bg-superficie-alta px-4 py-3 shadow-elevada"
      >
        <svg [lucideIcon]="icones[toast.tipo]" [size]="18" [class]="cores[toast.tipo]" aria-hidden="true"></svg>
        <p class="flex-1 text-sm text-conteudo">{{ toast.mensagem }}</p>
        <button
          type="button"
          class="rounded-md p-1 text-conteudo-suave transition-colors duration-150 hover:text-conteudo"
          aria-label="Fechar notificação"
          (click)="toastService.fechar(toast.id)"
        >
          <svg lucideIcon="x" [size]="16"></svg>
        </button>
      </div>
    }
  `,
})
export class ToastContainerComponent {
  protected readonly toastService = inject(ToastService);
  protected readonly icones: Record<TipoToast, string> = {
    sucesso: 'circle-check',
    erro: 'circle-exclamation-point',
    info: 'info',
  };
  protected readonly cores: Record<TipoToast, string> = {
    sucesso: 'text-receita',
    erro: 'text-despesa',
    info: 'text-destaque',
  };
}
