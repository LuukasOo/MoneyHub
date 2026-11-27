export type TipoTransacao = 'receita' | 'despesa';

export type StatusTransacao = 'efetivada' | 'pendente';

export interface Transacao {
  id: string;
  tipo: TipoTransacao;
  descricao: string;
  /** Valor sempre positivo; o sinal é definido pelo tipo. */
  valor: number;
  categoriaId: string;
  /** Id de uma Conta ou de um Cartao. */
  contaId: string;
  /** Data no formato ISO `yyyy-MM-dd`. */
  data: string;
  status: StatusTransacao;
  observacao?: string;
}

export type NovaTransacao = Omit<Transacao, 'id'>;
