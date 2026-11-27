import { Component, input } from '@angular/core';
import { LucideDynamicIcon } from '@lucide/angular';
import { Cartao } from '../../../../core/models';

/** Representação visual de um cartão de crédito em preto com detalhes laranja. */
@Component({
  selector: 'app-cartao-visual',
  imports: [LucideDynamicIcon],
  host: { class: 'block' },
  template: `
    <div
      class="cartao relative flex aspect-[1.586/1] w-full flex-col justify-between overflow-hidden rounded-2xl border border-destaque/15 p-5 shadow-elevada sm:p-6"
      role="img"
      [attr.aria-label]="'Cartão ' + cartao().nome + ', final ' + cartao().ultimosDigitos"
    >
      <div class="relative flex items-start justify-between">
        <div>
          <p class="text-[11px] font-medium uppercase tracking-[0.14em] text-conteudo-suave">{{ cartao().banco }}</p>
          <p class="mt-0.5 text-sm font-semibold text-conteudo">{{ cartao().nome }}</p>
        </div>
        <svg lucideIcon="nfc" [size]="22" class="text-destaque/70" aria-hidden="true"></svg>
      </div>

      <div class="relative" aria-hidden="true">
        <!-- Chip -->
        <div class="mb-4 h-7 w-10 rounded-md border border-destaque/40 bg-[linear-gradient(135deg,#3a2a1a,#2a2018)] p-1">
          <div class="h-full w-full rounded-[3px] border border-destaque/30"></div>
        </div>
        <p class="tabular font-mono text-base tracking-[0.18em] text-conteudo sm:text-lg">
          •••• •••• •••• {{ cartao().ultimosDigitos }}
        </p>
      </div>

      <div class="relative flex items-end justify-between" aria-hidden="true">
        <div>
          <p class="text-[10px] uppercase tracking-[0.12em] text-conteudo-suave">Titular</p>
          <p class="text-xs font-medium tracking-wide text-conteudo">{{ cartao().titular }}</p>
        </div>
        @switch (cartao().bandeira) {
          @case ('Mastercard') {
            <span class="flex items-center">
              <span class="size-7 rounded-full bg-destaque/85"></span>
              <span class="-ml-3 size-7 rounded-full bg-[#FFD180]/70 mix-blend-screen"></span>
            </span>
          }
          @default {
            <span class="text-lg font-bold italic tracking-tight text-conteudo">{{ cartao().bandeira.toUpperCase() }}</span>
          }
        }
      </div>
    </div>
  `,
  styles: `
    .cartao {
      background:
        radial-gradient(120% 90% at 100% 0%, rgba(245, 158, 75, 0.1), transparent 55%),
        linear-gradient(160deg, #1b1b1f 0%, #111113 100%);
    }
    .cartao::after {
      content: '';
      position: absolute;
      inset: auto -20% -55% auto;
      width: 70%;
      aspect-ratio: 1;
      border-radius: 9999px;
      border: 1px solid rgba(245, 158, 75, 0.08);
    }
  `,
})
export class CartaoVisualComponent {
  readonly cartao = input.required<Cartao>();
}
