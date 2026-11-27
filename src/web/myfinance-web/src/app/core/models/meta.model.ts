export interface Meta {
  id: string;
  nome: string;
  descricao?: string;
  icone: string;
  valorAtual: number;
  valorAlvo: number;
  /** Prazo no formato ISO `yyyy-MM-dd`. */
  prazo: string;
}

export type NovaMeta = Omit<Meta, 'id'>;
