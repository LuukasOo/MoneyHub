import { Component, inject, output } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { LucideDynamicIcon } from '@lucide/angular';
import { UsuarioService } from '../../core/services/usuario.service';
import { ToastService } from '../../core/services/toast.service';
import { AvatarComponent } from '../avatar/avatar.component';
import { LogoComponent } from '../logo/logo.component';
import { NAVEGACAO_PRINCIPAL, NAVEGACAO_SECUNDARIA } from '../navegacao';

@Component({
  selector: 'app-sidebar',
  imports: [RouterLink, RouterLinkActive, LucideDynamicIcon, AvatarComponent, LogoComponent],
  // O display (flex/hidden) é definido por quem usa o componente.
  host: { class: 'flex-col border-r border-borda bg-superficie' },
  template: `
    <div class="flex h-20 shrink-0 items-center justify-between px-6">
      <a routerLink="/dashboard" class="rounded-xl" aria-label="Cofre, ir para o dashboard">
        <app-logo />
      </a>
      <ng-content select="[sidebar-fechar]" />
    </div>

    <nav class="flex flex-1 flex-col gap-6 overflow-y-auto px-4 py-4" aria-label="Navegação principal">
      <div>
        <p class="mb-2 px-3 text-[11px] font-medium uppercase tracking-[0.08em] text-conteudo-suave/80">Menu</p>
        <ul class="flex flex-col gap-1">
          @for (item of principal; track item.rota) {
            <li>
              <a
                [routerLink]="item.rota"
                routerLinkActive="ativo"
                ariaCurrentWhenActive="page"
                class="item-nav"
                (click)="navegou.emit()"
              >
                <svg [lucideIcon]="item.icone" [size]="20" aria-hidden="true"></svg>
                <span>{{ item.rotulo }}</span>
              </a>
            </li>
          }
        </ul>
      </div>

      <div class="mt-auto">
        <p class="mb-2 px-3 text-[11px] font-medium uppercase tracking-[0.08em] text-conteudo-suave/80">Conta</p>
        <ul class="flex flex-col gap-1">
          @for (item of secundaria; track item.rota) {
            <li>
              <a
                [routerLink]="item.rota"
                routerLinkActive="ativo"
                ariaCurrentWhenActive="page"
                class="item-nav"
                (click)="navegou.emit()"
              >
                <svg [lucideIcon]="item.icone" [size]="20" aria-hidden="true"></svg>
                <span>{{ item.rotulo }}</span>
              </a>
            </li>
          }
        </ul>
      </div>
    </nav>

    @if (usuario(); as u) {
      <div class="m-4 mt-2 flex items-center gap-3 rounded-controle border border-borda bg-superficie-alta p-3">
        <app-avatar [nome]="u.nome" tamanho="sm" />
        <div class="min-w-0 flex-1">
          <p class="truncate text-sm font-medium text-conteudo">{{ u.nome }}</p>
          <p class="truncate text-xs text-conteudo-suave">{{ u.email }}</p>
        </div>
        <button
          type="button"
          class="inline-flex size-8 items-center justify-center rounded-lg text-conteudo-suave transition-colors duration-150 hover:bg-superficie hover:text-conteudo"
          aria-label="Sair"
          title="Sair"
          (click)="sair()"
        >
          <svg lucideIcon="log-out" [size]="16" aria-hidden="true"></svg>
        </button>
      </div>
    }
  `,
  styles: `
    .item-nav {
      display: flex;
      align-items: center;
      gap: 0.75rem;
      height: 2.75rem;
      padding: 0 0.75rem;
      border-radius: var(--fin-raio-controle);
      font-size: 0.875rem;
      font-weight: 500;
      color: var(--fin-conteudo-suave);
      transition:
        background-color var(--fin-transicao),
        color var(--fin-transicao);
    }
    .item-nav:hover {
      color: var(--fin-conteudo);
      background-color: var(--fin-superficie-alta);
    }
    .item-nav.ativo {
      color: var(--fin-conteudo);
      background-color: var(--fin-destaque-suave);
    }
    .item-nav.ativo svg {
      color: var(--fin-destaque);
    }
  `,
})
export class SidebarComponent {
  readonly navegou = output<void>();
  protected readonly principal = NAVEGACAO_PRINCIPAL;
  protected readonly secundaria = NAVEGACAO_SECUNDARIA;
  protected readonly usuario = toSignal(inject(UsuarioService).obterAtual());
  private readonly toast = inject(ToastService);

  protected sair(): void {
    this.toast.info('Login ainda não implementado nesta versão.');
  }
}
