import { Component, inject, input, output, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { LucideDynamicIcon } from '@lucide/angular';
import { TransacaoModalService } from '../../core/services/transacao-modal.service';
import { UsuarioService } from '../../core/services/usuario.service';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { AvatarComponent } from '../avatar/avatar.component';

@Component({
  selector: 'app-header',
  imports: [ReactiveFormsModule, LucideDynamicIcon, ButtonComponent, AvatarComponent],
  host: {
    class: 'sticky top-0 z-30 block border-b border-borda bg-fundo/85 backdrop-blur-md',
  },
  template: `
    <div class="flex h-18 items-center gap-3 px-4 sm:px-6 lg:h-20 lg:px-8">
      <button
        type="button"
        appBotao
        variante="fantasma"
        apenasIcone
        icone="menu"
        class="lg:hidden"
        aria-label="Abrir menu"
        (click)="abrirMenu.emit()"
      ></button>

      <div class="min-w-0 flex-1">
        <h1 class="truncate text-lg font-semibold tracking-tight text-conteudo sm:text-xl">{{ titulo() }}</h1>
        @if (subtitulo()) {
          <p class="hidden truncate text-sm text-conteudo-suave sm:block">{{ subtitulo() }}</p>
        }
      </div>

      <form role="search" class="relative hidden w-72 md:block xl:w-80" (submit)="buscar($event)">
        <label for="busca-global" class="sr-only">Buscar transações</label>
        <svg
          lucideIcon="search"
          [size]="18"
          class="pointer-events-none absolute left-3.5 top-1/2 -translate-y-1/2 text-conteudo-suave"
          aria-hidden="true"
        ></svg>
        <input
          id="busca-global"
          type="search"
          [formControl]="busca"
          placeholder="Buscar transações..."
          autocomplete="off"
          class="h-11 w-full rounded-controle border border-borda bg-superficie pl-10 pr-3.5 text-sm text-conteudo placeholder:text-conteudo-suave/60 transition-[border-color,box-shadow] duration-150 hover:border-[#3a3a41] focus:border-destaque focus:outline-none focus:ring-2 focus:ring-destaque/25"
        />
      </form>

      <button
        type="button"
        appBotao
        variante="fantasma"
        apenasIcone
        icone="search"
        class="md:hidden"
        aria-label="Buscar"
        [attr.aria-expanded]="buscaMobileAberta()"
        aria-controls="busca-mobile"
        (click)="buscaMobileAberta.set(!buscaMobileAberta())"
      ></button>

      <button
        type="button"
        appBotao
        icone="plus"
        class="max-sm:hidden"
        (click)="modal.abrirNova()"
      >
        Nova transação
      </button>

      <button
        type="button"
        appBotao
        variante="fantasma"
        apenasIcone
        class="relative"
        aria-label="Notificações, 3 novas"
      >
        <svg lucideIcon="bell" [size]="20" aria-hidden="true"></svg>
        <span class="absolute right-2.5 top-2.5 size-2 rounded-full bg-destaque ring-2 ring-fundo" aria-hidden="true"></span>
      </button>

      @if (usuario(); as u) {
        <app-avatar [nome]="u.nome" class="max-sm:hidden" />
      }
    </div>

    @if (buscaMobileAberta()) {
      <form id="busca-mobile" role="search" class="surgir relative px-4 pb-3 md:hidden" (submit)="buscar($event)">
        <label for="busca-global-mobile" class="sr-only">Buscar transações</label>
        <svg
          lucideIcon="search"
          [size]="18"
          class="pointer-events-none absolute left-7.5 top-[calc(50%-6px)] -translate-y-1/2 text-conteudo-suave"
          aria-hidden="true"
        ></svg>
        <input
          id="busca-global-mobile"
          type="search"
          [formControl]="busca"
          placeholder="Buscar transações..."
          autocomplete="off"
          class="h-11 w-full rounded-controle border border-borda bg-superficie pl-10 pr-3.5 text-sm text-conteudo placeholder:text-conteudo-suave/60 focus:border-destaque focus:outline-none focus:ring-2 focus:ring-destaque/25"
        />
      </form>
    }
  `,
})
export class HeaderComponent {
  readonly titulo = input('');
  readonly subtitulo = input<string>();
  readonly abrirMenu = output<void>();

  protected readonly modal = inject(TransacaoModalService);
  protected readonly usuario = toSignal(inject(UsuarioService).obterAtual());
  protected readonly busca = new FormControl('', { nonNullable: true });
  protected readonly buscaMobileAberta = signal(false);
  private readonly router = inject(Router);

  protected buscar(evento: Event): void {
    evento.preventDefault();
    const termo = this.busca.value.trim();
    this.router.navigate(['/transacoes'], { queryParams: { busca: termo || null } });
    this.busca.setValue('');
    this.buscaMobileAberta.set(false);
  }
}
