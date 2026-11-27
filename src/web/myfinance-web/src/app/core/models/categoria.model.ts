import { TipoTransacao } from './transacao.model';

export interface Categoria {
  id: string;
  nome: string;
  /** Nome do ícone Lucide em kebab-case (ex.: `shopping-cart`). */
  icone: string;
  /** Cor em hexadecimal usada no ícone e nos gráficos. */
  cor: string;
  tipo: TipoTransacao;
  /** Limite de gasto mensal. Apenas para categorias de despesa. */
  limiteMensal?: number;
}

export type NovaCategoria = Omit<Categoria, 'id'>;
