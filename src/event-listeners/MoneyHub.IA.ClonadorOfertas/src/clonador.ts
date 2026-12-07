import { randomUUID } from 'node:crypto';
import { extrairOferta } from './extratorOferta.ts';
import {
  extrairLinksMercadoLivre,
  resolverPaginaHttp,
  resolverProduto,
  type IdentificacaoAfiliado,
  type ResolverPagina,
} from './mercadoLivre.ts';
import type { CadastroOferta, ResultadoCadastro } from './moneyHubApi.ts';

export const PRECO_MAXIMO = 500;

export type ResultadoClonagem =
  | { status: ResultadoCadastro; oferta: CadastroOferta }
  | { status: 'ignorada'; motivo: string };

export interface DependenciasClonador {
  afiliado: IdentificacaoAfiliado;
  categoriaId?: number;
  cadastrar: (oferta: CadastroOferta) => Promise<ResultadoCadastro>;
  resolver?: ResolverPagina;
}

/** Transforma o texto de uma oferta de outro grupo em uma oferta própria na fila da API. */
export async function clonarOferta(texto: string, deps: DependenciasClonador): Promise<ResultadoClonagem> {
  const links = extrairLinksMercadoLivre(texto);
  if (links.length === 0) return { status: 'ignorada', motivo: 'sem link meli.la' };

  const extraida = extrairOferta(texto);
  if (!extraida) return { status: 'ignorada', motivo: 'preço não encontrado' };
  if (!extraida.nome) return { status: 'ignorada', motivo: 'nome não encontrado' };
  if (extraida.descontoPercentual === undefined) return { status: 'ignorada', motivo: 'desconto não encontrado' };
  if (extraida.preco > PRECO_MAXIMO) return { status: 'ignorada', motivo: `preço acima de R$ ${PRECO_MAXIMO} (R$ ${extraida.preco})` };
  const { nome, preco, descontoPercentual } = extraida;

  for (const link of links) {
    const produto = await resolverProduto(link, deps.afiliado, deps.resolver ?? resolverPaginaHttp);
    if (!produto) continue;

    const oferta: CadastroOferta = {
      itemId: randomUUID(),
      nome,
      preco,
      descontoPercentual,
      linkAfiliado: produto.linkAfiliado,
      urlImagem: produto.urlImagem,
      categoriaId: deps.categoriaId,
    };

    return { status: await deps.cadastrar(oferta), oferta };
  }

  return { status: 'ignorada', motivo: `nenhum link leva a um produto: ${links.join(' ')}` };
}
