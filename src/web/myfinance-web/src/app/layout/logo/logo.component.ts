import { Component } from '@angular/core';

@Component({
  selector: 'app-logo',
  host: { class: 'inline-flex items-center gap-3' },
  template: `
    <span class="flex size-10 items-center justify-center rounded-xl border border-destaque/25 bg-destaque-suave" aria-hidden="true">
      <svg viewBox="0 0 24 24" class="size-5" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
        <rect x="3" y="5" width="18" height="15" rx="3.5" class="text-destaque" />
        <circle cx="12" cy="12.5" r="3.2" class="text-destaque" />
        <path d="M12 9.3v-1.3M7 20v1.5M17 20v1.5" class="text-destaque" />
      </svg>
    </span>
    <span class="leading-tight">
      <span class="block text-base font-semibold tracking-tight text-conteudo">Cofre</span>
      <span class="block text-xs text-conteudo-suave">Finanças pessoais</span>
    </span>
  `,
})
export class LogoComponent {}
