export type Moeda = 'BRL' | 'USD' | 'EUR';
export type Idioma = 'pt-BR' | 'en-US' | 'es-ES';

export interface PreferenciasNotificacao {
  contasAVencer: boolean;
  limiteCategoria: boolean;
  metasAtingidas: boolean;
  resumoSemanal: boolean;
}

export interface Usuario {
  id: string;
  nome: string;
  email: string;
  telefone: string;
  moeda: Moeda;
  idioma: Idioma;
  notificacoes: PreferenciasNotificacao;
}
