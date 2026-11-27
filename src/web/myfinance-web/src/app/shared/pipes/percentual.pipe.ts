import { Pipe, PipeTransform } from '@angular/core';

const FORMATADOR = new Intl.NumberFormat('pt-BR', { maximumFractionDigits: 1, minimumFractionDigits: 0 });

/** Formata números como percentual pt-BR: `12,5%`. Com `sinal`, prefixa `+` em positivos. */
@Pipe({ name: 'percentual' })
export class PercentualPipe implements PipeTransform {
  transform(valor: number | null | undefined, sinal = false): string {
    if (valor === null || valor === undefined || Number.isNaN(valor)) return '—';
    const texto = `${FORMATADOR.format(Math.abs(valor))}%`;
    if (!sinal) return valor < 0 ? `-${texto}` : texto;
    return `${valor > 0 ? '+' : valor < 0 ? '−' : ''}${texto}`;
  }
}
