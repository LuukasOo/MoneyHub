export type TipoConta = 'corrente' | 'poupanca' | 'investimento' | 'carteira';

export interface Conta {
  id: string;
  nome: string;
  banco: string;
  tipo: TipoConta;
  saldo: number;
  agencia?: string;
  numero?: string;
}

export const TIPO_CONTA_ROTULO: Record<TipoConta, string> = {
  corrente: 'Conta corrente',
  poupanca: 'Poupança',
  investimento: 'Investimentos',
  carteira: 'Carteira',
};
