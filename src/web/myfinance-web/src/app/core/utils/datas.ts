/** Utilitários de data que trabalham sempre no fuso local (evita o deslocamento de UTC). */

export function paraIso(data: Date): string {
  const ano = data.getFullYear();
  const mes = String(data.getMonth() + 1).padStart(2, '0');
  const dia = String(data.getDate()).padStart(2, '0');
  return `${ano}-${mes}-${dia}`;
}

/** Converte `yyyy-MM-dd` em Date local à meia-noite. */
export function deIso(iso: string): Date {
  const [ano, mes, dia] = iso.slice(0, 10).split('-').map(Number);
  return new Date(ano, (mes ?? 1) - 1, dia ?? 1);
}

export function hoje(): Date {
  const agora = new Date();
  return new Date(agora.getFullYear(), agora.getMonth(), agora.getDate());
}

export function somarDias(data: Date, dias: number): Date {
  const nova = new Date(data);
  nova.setDate(nova.getDate() + dias);
  return nova;
}

export function somarMeses(data: Date, meses: number): Date {
  return new Date(data.getFullYear(), data.getMonth() + meses, 1);
}

/** Chave `yyyy-MM` usada para agrupar valores por mês. */
export function chaveMes(data: Date | string): string {
  const d = typeof data === 'string' ? deIso(data) : data;
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}`;
}

export interface MesReferencia {
  chave: string;
  rotulo: string;
  inicio: Date;
  fim: Date;
}

const MESES_CURTOS = ['jan', 'fev', 'mar', 'abr', 'mai', 'jun', 'jul', 'ago', 'set', 'out', 'nov', 'dez'];
const MESES_LONGOS = [
  'janeiro',
  'fevereiro',
  'março',
  'abril',
  'maio',
  'junho',
  'julho',
  'agosto',
  'setembro',
  'outubro',
  'novembro',
  'dezembro',
];

export function nomeMes(indice: number, formato: 'curto' | 'longo' = 'curto'): string {
  return (formato === 'curto' ? MESES_CURTOS : MESES_LONGOS)[indice] ?? '';
}

/** Retorna os últimos `quantidade` meses, do mais antigo para o atual. */
export function ultimosMeses(quantidade: number, referencia: Date = hoje()): MesReferencia[] {
  const meses: MesReferencia[] = [];
  for (let i = quantidade - 1; i >= 0; i--) {
    const inicio = somarMeses(referencia, -i);
    const fim = new Date(inicio.getFullYear(), inicio.getMonth() + 1, 0);
    const rotulo = nomeMes(inicio.getMonth());
    meses.push({
      chave: chaveMes(inicio),
      rotulo: rotulo.charAt(0).toUpperCase() + rotulo.slice(1),
      inicio,
      fim,
    });
  }
  return meses;
}

export function diasEntre(de: Date, ate: Date): number {
  const ms = deIso(paraIso(ate)).getTime() - deIso(paraIso(de)).getTime();
  return Math.round(ms / 86_400_000);
}

export function mesesEntre(de: Date, ate: Date): number {
  return (ate.getFullYear() - de.getFullYear()) * 12 + (ate.getMonth() - de.getMonth());
}
