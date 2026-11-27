export type BandeiraCartao = 'Visa' | 'Mastercard' | 'Elo' | 'American Express';

export interface Cartao {
  id: string;
  nome: string;
  banco: string;
  bandeira: BandeiraCartao;
  ultimosDigitos: string;
  titular: string;
  limite: number;
  faturaAtual: number;
  /** Dia do mês de fechamento da fatura. */
  diaFechamento: number;
  /** Dia do mês de vencimento da fatura. */
  diaVencimento: number;
}
