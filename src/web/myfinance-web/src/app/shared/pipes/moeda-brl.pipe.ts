import { Pipe, PipeTransform } from '@angular/core';
import { ModoMoeda, formatarMoedaBrl } from '../../core/utils/moeda';

/**
 * Formata valores em Real brasileiro: `R$ 1.234,56`.
 *
 * @example {{ 1234.56 | moedaBrl }}            → R$ 1.234,56
 * @example {{ -50 | moedaBrl: 'sinal' }}       → − R$ 50,00 (ou + R$ para positivos)
 * @example {{ 125000 | moedaBrl: 'compacto' }} → R$ 125 mil
 */
@Pipe({ name: 'moedaBrl' })
export class MoedaBrlPipe implements PipeTransform {
  transform(valor: number | null | undefined, modo: ModoMoeda = 'padrao'): string {
    if (valor === null || valor === undefined || Number.isNaN(valor)) return '—';
    return formatarMoedaBrl(valor, modo);
  }
}
