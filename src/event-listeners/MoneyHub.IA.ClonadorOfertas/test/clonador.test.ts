import assert from 'node:assert/strict';
import { describe, it } from 'node:test';
import { clonarOferta } from '../src/clonador.ts';
import { extrairIdProduto, extrairLinksMercadoLivre, type ResolverPagina } from '../src/mercadoLivre.ts';
import type { CadastroOferta } from '../src/moneyHubApi.ts';

const afiliado = { mattWord: 'minhatag', mattTool: '99999999' };
const imagem = 'https://http2.mlstatic.com/D_NQ_NP_123-O.webp';

function paginaProduto(url: string): { urlFinal: string; html: string } {
  return {
    urlFinal: url,
    html: `<html><head><meta property="og:image" content="${imagem}"><meta property="og:title" content="Kit Panelas Tramontina | Mercado Livre"></head></html>`,
  };
}

describe('links do Mercado Livre', () => {
  it('encontra só links meli.la, com e sem esquema, sem pontuação final', () => {
    assert.deepEqual(
      extrairLinksMercadoLivre('Compre: meli.la/1AbC. Ou https://meli.la/1nsFGvQ! Ignorar https://mercadolivre.com/sec/2XyZ'),
      ['https://meli.la/1AbC', 'https://meli.la/1nsFGvQ'],
    );
  });

  it('extrai id de anúncio e de catálogo', () => {
    assert.equal(extrairIdProduto('https://produto.mercadolivre.com.br/MLB-1234567890-kit-panelas-_JM'), 'MLB1234567890');
    assert.equal(extrairIdProduto('https://www.mercadolivre.com.br/kit-panelas/p/MLB19876543?pdp_filters=x'), 'MLB19876543');
    assert.equal(extrairIdProduto('https://www.mercadolivre.com.br/social/fulano?matt_tool=1'), undefined);
  });
});

describe('clonarOferta', () => {
  it('resolve o link encurtado, troca a identificação de afiliado e cadastra', async () => {
    const produto = 'https://produto.mercadolivre.com.br/MLB-1234567890-kit-panelas-_JM';
    const resolver: ResolverPagina = async (url) =>
      paginaProduto(url === 'https://meli.la/abc' ? `${produto}?matt_word=outro&matt_tool=111&forceInApp=true` : url);
    const cadastradas: CadastroOferta[] = [];

    const resultado = await clonarOferta('Kit Panelas Tramontina Antiaderente 10 peças\nDe R$ 500 por R$ 300\nhttps://meli.la/abc', {
      afiliado,
      categoriaId: 7,
      resolver,
      cadastrar: async (o) => (cadastradas.push(o), 'cadastrada'),
    });

    assert.equal(resultado.status, 'cadastrada');
    assert.deepEqual(cadastradas, [
      {
        itemId: 'ml-MLB1234567890',
        nome: 'Kit Panelas Tramontina Antiaderente 10 peças',
        preco: 300,
        descontoPercentual: 40,
        linkAfiliado: `${produto}?matt_word=minhatag&matt_tool=99999999`,
        urlImagem: imagem,
        categoriaId: 7,
      },
    ]);
  });

  it('em vitrine /social, usa o produto citado na página e busca a imagem na página do produto', async () => {
    const produto = 'https://www.mercadolivre.com.br/kit-panelas/p/MLB19876543';
    const resolver: ResolverPagina = async (url) =>
      url.startsWith(produto)
        ? paginaProduto(url)
        : { urlFinal: 'https://www.mercadolivre.com.br/social/fulano?matt_tool=1', html: `<a href="${produto}?pdp_filters=item">x</a>` };
    const cadastradas: CadastroOferta[] = [];

    await clonarOferta('🔥 R$ 89,90\nhttps://meli.la/xyz', {
      afiliado,
      resolver,
      cadastrar: async (o) => (cadastradas.push(o), 'cadastrada'),
    });

    assert.equal(cadastradas[0].itemId, 'ml-MLB19876543');
    assert.equal(cadastradas[0].nome, 'Kit Panelas Tramontina');
    assert.equal(cadastradas[0].urlImagem, imagem);
    assert.equal(cadastradas[0].linkAfiliado, `${produto}?matt_word=minhatag&matt_tool=99999999`);
  });

  it('com captcha do Mercado Livre, usa o produto do go_url e cadastra sem imagem', async () => {
    const produto = 'https://produto.mercadolivre.com.br/MLB-555666777-garrafa-termica-_JM';
    const resolver: ResolverPagina = async (url) => ({
      urlFinal: `https://www.mercadolivre.com.br/captcha/wall/web-risk-verification?go_url=${encodeURIComponent(url === 'https://meli.la/xyz' ? `${produto}?matt_tool=1` : url)}`,
      html: '<meta property="og:image" content="https://www.mercadolivre.com.br/logo.png">',
      redirecionamentos: [url],
    });
    const cadastradas: CadastroOferta[] = [];

    await clonarOferta('Garrafa Térmica Stanley 1L\nPor R$ 150\nhttps://meli.la/xyz', {
      afiliado,
      resolver,
      cadastrar: async (o) => (cadastradas.push(o), 'cadastrada'),
    });

    assert.equal(cadastradas[0].itemId, 'ml-MLB555666777');
    assert.equal(cadastradas[0].linkAfiliado, `${produto}?matt_word=minhatag&matt_tool=99999999`);
    assert.equal(cadastradas[0].urlImagem, undefined);
  });

  it('ignora mensagens sem link do Mercado Livre e links que não levam a produto', async () => {
    const cadastrar = async () => assert.fail('não deveria cadastrar') as never;

    const semLink = await clonarOferta('Fone JBL R$ 199 https://s.shopee.com.br/abc', { afiliado, cadastrar });
    const semProduto = await clonarOferta('Fone JBL R$ 199 https://meli.la/abc', {
      afiliado,
      cadastrar,
      resolver: async () => ({ urlFinal: 'https://www.mercadolivre.com.br/gz/account-verification', html: '<html></html>' }),
    });

    assert.equal(semLink.status, 'ignorada');
    assert.equal(semProduto.status, 'ignorada');
  });
});
