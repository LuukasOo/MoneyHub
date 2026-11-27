import { Component, computed, input } from '@angular/core';

@Component({
  selector: 'app-avatar',
  host: { class: 'inline-flex shrink-0' },
  template: `
    <span
      class="inline-flex items-center justify-center rounded-full border border-destaque/25 bg-destaque-suave font-semibold text-destaque"
      [class]="classesTamanho[tamanho()]"
      [attr.aria-label]="nome()"
      role="img"
      >{{ iniciais() }}</span
    >
  `,
})
export class AvatarComponent {
  readonly nome = input.required<string>();
  readonly tamanho = input<'sm' | 'md' | 'lg'>('md');

  protected readonly classesTamanho = {
    sm: 'size-9 text-xs',
    md: 'size-10 text-sm',
    lg: 'size-20 text-2xl',
  } as const;

  protected readonly iniciais = computed(() => {
    const partes = this.nome().trim().split(/\s+/);
    const primeira = partes[0]?.[0] ?? '';
    const ultima = partes.length > 1 ? (partes[partes.length - 1]?.[0] ?? '') : '';
    return (primeira + ultima).toUpperCase();
  });
}
