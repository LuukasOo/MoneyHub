import { Component, inject, output } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { LucideDynamicIcon } from '@lucide/angular';
import { TransacaoModalService } from '../../core/services/transacao-modal.service';

/** Navegação inferior para telas pequenas. */
@Component({
  selector: 'app-bottom-nav',
  imports: [RouterLink, RouterLinkActive, LucideDynamicIcon],
  host: {
    class:
      'fixed inset-x-0 bottom-0 z-40 border-t border-borda bg-superficie/95 backdrop-blur-md pb-[env(safe-area-inset-bottom)]',
  },
  template: `
    <nav aria-label="Navegação rápida">
      <ul class="mx-auto grid h-16 max-w-lg grid-cols-5 items-center px-2">
        @for (item of itens; track item.rota; let i = $index) {
          @if (i === 2) {
            <li class="flex justify-center">
              <button
                type="button"
                class="-mt-6 flex size-13 items-center justify-center rounded-2xl bg-destaque text-[#1a1208] shadow-elevada transition-colors duration-150 hover:bg-destaque-escuro"
                aria-label="Nova transação"
                (click)="modal.abrirNova()"
              >
                <svg lucideIcon="plus" [size]="24" aria-hidden="true"></svg>
              </button>
            </li>
          }
          <li>
            <a
              [routerLink]="item.rota"
              routerLinkActive="ativo"
              ariaCurrentWhenActive="page"
              class="item-inferior"
            >
              <svg [lucideIcon]="item.icone" [size]="20" aria-hidden="true"></svg>
              <span>{{ item.rotulo }}</span>
            </a>
          </li>
        }
        <li>
          <button type="button" class="item-inferior w-full" aria-label="Abrir menu completo" (click)="abrirMenu.emit()">
            <svg lucideIcon="ellipsis" [size]="20" aria-hidden="true"></svg>
            <span>Mais</span>
          </button>
        </li>
      </ul>
    </nav>
  `,
  styles: `
    .item-inferior {
      display: flex;
      flex-direction: column;
      align-items: center;
      gap: 0.25rem;
      padding: 0.375rem 0;
      border-radius: 0.75rem;
      font-size: 0.6875rem;
      font-weight: 500;
      color: var(--fin-conteudo-suave);
      transition: color var(--fin-transicao);
    }
    .item-inferior:hover,
    .item-inferior.ativo {
      color: var(--fin-conteudo);
    }
    .item-inferior.ativo svg {
      color: var(--fin-destaque);
    }
  `,
})
export class BottomNavComponent {
  readonly abrirMenu = output<void>();
  protected readonly modal = inject(TransacaoModalService);
  protected readonly itens = [
    { rota: '/dashboard', rotulo: 'Início', icone: 'layout-dashboard' },
    { rota: '/transacoes', rotulo: 'Transações', icone: 'arrow-left-right' },
    { rota: '/metas', rotulo: 'Metas', icone: 'target' },
  ];
}
