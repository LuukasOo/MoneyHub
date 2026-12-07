export interface IdentificacaoAfiliado {
  mattWord: string;
  mattTool: string;
}

export interface ProdutoMercadoLivre {
  itemId: string;
  linkAfiliado: string;
  urlImagem?: string;
  titulo?: string;
}

export interface PaginaResolvida {
  urlFinal: string;
  html?: string;
  redirecionamentos?: string[];
}

export type ResolverPagina = (url: string) => Promise<PaginaResolvida>;

const REGEX_LINK = /(?:https?:\/\/)?meli\.la\/[A-Za-z0-9]+/gi;
const HOST_PRODUTO = /(^|\.)mercadolivre\.com\.br$/i;
const USER_AGENT =
  'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0 Safari/537.36';

/** Links encurtados do Mercado Livre (https://meli.la/xxxx) encontrados no texto. */
export function extrairLinksMercadoLivre(texto: string): string[] {
  const links = [...texto.matchAll(REGEX_LINK)].map((m) => (/^https?:\/\//i.test(m[0]) ? m[0] : `https://${m[0]}`));
  return [...new Set(links)];
}

/** Id do produto na URL: anúncio (MLB-123...) ou catálogo (/p/MLB123...). */
export function extrairIdProduto(url: string): string | undefined {
  let caminho: string;
  try {
    const u = new URL(url);
    if (!HOST_PRODUTO.test(u.hostname)) return undefined;
    caminho = u.pathname;
  } catch {
    return undefined;
  }

  const catalogo = caminho.match(/\/p\/(MLB\d{5,})/i);
  if (catalogo) return catalogo[1].toUpperCase();

  const anuncio = caminho.match(/\bMLB-?(\d{5,})/i);
  return anuncio ? `MLB${anuncio[1]}` : undefined;
}

/** Link do produto sem os parâmetros de rastreio de terceiros, com a identificação de afiliado informada. */
export function montarLinkAfiliado(urlProduto: string, afiliado: IdentificacaoAfiliado): string {
  const u = new URL(urlProduto);
  u.search = '';
  u.hash = '';
  u.searchParams.set('matt_word', afiliado.mattWord);
  u.searchParams.set('matt_tool', afiliado.mattTool);
  return u.toString();
}

export function lerIdentificacaoAfiliado(url: string): IdentificacaoAfiliado | undefined {
  try {
    const params = new URL(url).searchParams;
    const mattWord = params.get('matt_word');
    const mattTool = params.get('matt_tool');
    return mattWord && mattTool ? { mattWord, mattTool } : undefined;
  } catch {
    return undefined;
  }
}

function decodificarHtml(valor: string): string {
  return valor
    .replace(/&amp;/g, '&')
    .replace(/&quot;/g, '"')
    .replace(/&#39;|&#x27;/g, "'")
    .replace(/&lt;/g, '<')
    .replace(/&gt;/g, '>')
    .replace(/\\u002F/gi, '/');
}

function lerMeta(html: string, propriedade: string): string | undefined {
  const p = propriedade.replace(/:/g, '\\:');
  const match =
    html.match(new RegExp(`<meta[^>]+(?:property|name)=["']${p}["'][^>]*content=["']([^"']+)`, 'i')) ??
    html.match(new RegExp(`<meta[^>]+content=["']([^"']+)["'][^>]*(?:property|name)=["']${p}["']`, 'i'));
  return match ? decodificarHtml(match[1]).trim() : undefined;
}

/** URL do produto citada na página (canonical/og:url ou primeiro link de produto), para links /social. */
function encontrarUrlProdutoNoHtml(html: string): string | undefined {
  const canonical = html.match(/<link[^>]+rel=["']canonical["'][^>]*href=["']([^"']+)/i)?.[1];
  for (const candidato of [canonical, lerMeta(html, 'og:url')]) {
    if (candidato && extrairIdProduto(decodificarHtml(candidato))) return decodificarHtml(candidato);
  }

  const links = html.match(/https?:(?:\/|\\u002F){2}(?:produto|www)\.mercadolivre\.com\.br[^"'\s<>\\]*(?:\\u002F[^"'\s<>\\]*)*/gi) ?? [];
  return links.map(decodificarHtml).find((l) => extrairIdProduto(l));
}

const MAX_REDIRECIONAMENTOS = 10;

export const resolverPaginaHttp: ResolverPagina = async (url) => {
  const redirecionamentos: string[] = [];
  let atual = url;

  // Redirecionamentos seguidos um a um: se o ML mandar para captcha/login, o produto já apareceu em algum salto
  for (let i = 0; i <= MAX_REDIRECIONAMENTOS; i++) {
    const resposta = await fetch(atual, {
      redirect: 'manual',
      headers: { 'user-agent': USER_AGENT, 'accept-language': 'pt-BR,pt;q=0.9' },
      signal: AbortSignal.timeout(15_000),
    });

    const destino = resposta.headers.get('location');
    if (resposta.status >= 300 && resposta.status < 400 && destino) {
      await resposta.body?.cancel();
      redirecionamentos.push(atual);
      atual = new URL(destino, atual).toString();
      continue;
    }

    const html = resposta.ok ? await resposta.text() : undefined;
    return { urlFinal: atual, html, redirecionamentos };
  }

  return { urlFinal: atual, redirecionamentos };
};

/** A URL e os destinos embutidos nela (captcha/login guardam o destino em go_url/go). */
export function desembrulharUrl(url: string, profundidade = 0): string[] {
  const urls = [url];
  if (profundidade >= 2) return urls;
  try {
    const params = new URL(url).searchParams;
    for (const nome of ['go_url', 'go', 'url']) {
      const destino = params.get(nome);
      if (destino && /^https?:\/\//i.test(destino)) urls.push(...desembrulharUrl(destino, profundidade + 1));
    }
  } catch {
    // URL inválida: só a própria
  }
  return urls;
}

/**
 * Descobre o produto de um link do Mercado Livre (seguindo encurtadores) e devolve o link com a sua identificação de afiliado.
 * Retorna undefined quando o link não leva a um produto.
 */
export async function resolverProduto(
  link: string,
  afiliado: IdentificacaoAfiliado,
  resolver: ResolverPagina = resolverPaginaHttp,
): Promise<ProdutoMercadoLivre | undefined> {
  const tentarResolver = async (url: string) => {
    try {
      return await resolver(url);
    } catch {
      // Sem a página ainda dá para usar o link direto do produto, só sem imagem
      return undefined;
    }
  };

  let pagina = await tentarResolver(link);
  const paginaEhDoProduto = pagina !== undefined && extrairIdProduto(pagina.urlFinal) !== undefined;
  // A vitrine /social do meli.la traz nos metadados a imagem e o título do produto divulgado
  const htmlVitrine = !paginaEhDoProduto && pagina && /\/social\//i.test(pagina.urlFinal) ? pagina.html : undefined;

  // Mais próximo do destino primeiro: a página final, depois os saltos de trás para frente e por fim o link original
  const visitadas = pagina ? [pagina.urlFinal, ...[...(pagina.redirecionamentos ?? [])].reverse()] : [];
  let urlProduto = [...visitadas, link].flatMap((u) => desembrulharUrl(u)).find((u) => extrairIdProduto(u));
  if (!urlProduto && pagina?.html) urlProduto = encontrarUrlProdutoNoHtml(pagina.html);

  if (!urlProduto) return undefined;

  const itemId = extrairIdProduto(urlProduto)!;

  // Vitrine (/social) ou bloqueio: imagem e título precisam vir da página do próprio produto
  if (!paginaEhDoProduto) pagina = await tentarResolver(urlProduto);

  // A página do produto costuma cair no captcha do ML; nesse caso imagem e título vêm da vitrine
  const html = pagina && extrairIdProduto(pagina.urlFinal) ? pagina.html : undefined;

  return {
    itemId,
    linkAfiliado: montarLinkAfiliado(urlProduto, afiliado),
    urlImagem: lerImagemProduto(html) ?? lerImagemProduto(htmlVitrine),
    titulo: lerTituloProduto(html) ?? lerTituloProduto(htmlVitrine),
  };
}

function lerImagemProduto(html: string | undefined): string | undefined {
  const imagem = html ? lerMeta(html, 'og:image') : undefined;
  // Só fotos de produto (CDN mlstatic): página de verificação/captcha traz o logo do site
  if (!imagem || !/^https?:\/\/[^/]*mlstatic\.com\//i.test(imagem)) return undefined;
  // Sufixo -P/-I etc. é miniatura; -O é a foto no tamanho original
  return imagem.replace(/(\/D_[A-Z_]*\d+-ML[A-Z]\d+_\d+)-[A-Z]{1,2}\.(webp|jpe?g|png)$/i, '$1-O.$2');
}

function lerTituloProduto(html: string | undefined): string | undefined {
  const titulo = html ? lerMeta(html, 'og:title') : undefined;
  return titulo?.replace(/\s*\|\s*Mercado Livre.*$/i, '').replace(/\s+-\s+R\$\s*[\d.,]+\s*$/, '').trim() || undefined;
}
