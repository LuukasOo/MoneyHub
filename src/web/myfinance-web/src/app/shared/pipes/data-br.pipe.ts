import { formatDate } from '@angular/common';
import { LOCALE_ID, Pipe, PipeTransform, inject } from '@angular/core';
import { deIso } from '../../core/utils/datas';

/**
 * Formata datas no padrão brasileiro. Aceita Date ou string ISO (`yyyy-MM-dd`),
 * interpretando a string no fuso local para evitar o deslocamento de um dia.
 *
 * @example {{ '2026-11-05' | dataBr }}           → 05/11/2026
 * @example {{ '2026-11-05' | dataBr: 'd MMM' }}  → 5 de nov.
 */
@Pipe({ name: 'dataBr' })
export class DataBrPipe implements PipeTransform {
  private readonly locale = inject(LOCALE_ID);

  transform(valor: Date | string | null | undefined, formato = 'dd/MM/yyyy'): string {
    if (!valor) return '—';
    const data = typeof valor === 'string' ? deIso(valor) : valor;
    if (Number.isNaN(data.getTime())) return '—';
    return formatDate(data, formato, this.locale);
  }
}
