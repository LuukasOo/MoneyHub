import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { LucideDynamicIcon } from '@lucide/angular';
import { filter, map, startWith } from 'rxjs';
import type { DadosRota } from '../../app.routes';
import { TransacaoFormComponent } from '../../features/transacoes/components/transacao-form/transacao-form.component';
import { ToastContainerComponent } from '../../shared/components/toast/toast-container.component';
import { BottomNavComponent } from '../bottom-nav/bottom-nav.component';
import { HeaderComponent } from '../header/header.component';
import { SidebarComponent } from '../sidebar/sidebar.component';

@Component({
  selector: 'app-shell',
  imports: [
    RouterOutlet,
    LucideDynamicIcon,
    SidebarComponent,
    HeaderComponent,
    BottomNavComponent,
    TransacaoFormComponent,
    ToastContainerComponent,
  ],
  host: { '(document:keydown.escape)': 'drawerAberto.set(false)' },
  template: `
    <a
      href="#conteudo"
      class="sr-only focus:not-sr-only focus:fixed focus:left-4 focus:top-4 focus:z-[70] focus:rounded-controle focus:bg-destaque focus:px-4 focus:py-2 focus:text-sm focus:font-medium focus:text-[#1a1208]"
      >Pular para o conteúdo</a
    >

    <!-- Sidebar fixa (desktop) -->
    <app-sidebar class="fixed inset-y-0 left-0 z-40 hidden w-72 lg:flex" />

    <!-- Drawer (mobile/tablet) -->
    <div
      class="fixed inset-0 z-50 bg-black/60 backdrop-blur-[2px] transition-opacity duration-200 lg:hidden"
      [class]="drawerAberto() ? 'opacity-100' : 'pointer-events-none opacity-0'"
      aria-hidden="true"
      (click)="drawerAberto.set(false)"
    ></div>
    <app-sidebar
      class="fixed inset-y-0 left-0 z-50 flex w-[min(18rem,85vw)] shadow-elevada transition-transform duration-200 ease-out lg:hidden"
      [class]="drawerAberto() ? 'translate-x-0' : '-translate-x-full'"
      [attr.inert]="drawerAberto() ? null : ''"
      role="dialog"
      aria-modal="true"
      aria-label="Menu"
      (navegou)="drawerAberto.set(false)"
    >
      <button
        sidebar-fechar
        type="button"
        class="inline-flex size-9 items-center justify-center rounded-[10px] text-conteudo-suave transition-colors duration-150 hover:bg-superficie-alta hover:text-conteudo"
        aria-label="Fechar menu"
        (click)="drawerAberto.set(false)"
      >
        <svg lucideIcon="x" [size]="18" aria-hidden="true"></svg>
      </button>
    </app-sidebar>

    <div class="flex min-h-dvh flex-col lg:pl-72">
      <app-header [titulo]="dadosRota().titulo" [subtitulo]="dadosRota().subtitulo" (abrirMenu)="drawerAberto.set(true)" />
      <main id="conteudo" tabindex="-1" class="mx-auto w-full max-w-[1440px] flex-1 px-4 pb-28 pt-6 outline-none sm:px-6 lg:px-8 lg:pb-12 lg:pt-8">
        <router-outlet />
      </main>
    </div>

    <app-bottom-nav class="lg:hidden" (abrirMenu)="drawerAberto.set(true)" />
    <app-transacao-form />
    <app-toast-container />
  `,
})
export class ShellComponent {
  private readonly router = inject(Router);
  private readonly rota = inject(ActivatedRoute);

  protected readonly drawerAberto = signal(false);

  private readonly fimNavegacao$ = this.router.events.pipe(filter((e) => e instanceof NavigationEnd));

  /** Título e subtítulo da página atual, vindos do `data` da rota. */
  protected readonly dadosRota = toSignal(
    this.fimNavegacao$.pipe(
      map(() => this.lerDadosRota()),
      startWith(this.lerDadosRota()),
    ),
    { requireSync: true },
  );

  constructor() {
    this.fimNavegacao$.pipe(takeUntilDestroyed()).subscribe(() => this.drawerAberto.set(false));
  }

  private lerDadosRota(): DadosRota {
    let atual = this.rota.snapshot;
    while (atual.firstChild) atual = atual.firstChild;
    const dados = atual.data as Partial<DadosRota>;
    return { titulo: dados.titulo ?? '', subtitulo: dados.subtitulo };
  }
}
