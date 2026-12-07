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
    assert.match(cadastradas[0].itemId, /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/);
    assert.deepEqual(cadastradas, [
      {
        itemId: cadastradas[0].itemId,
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

    await clonarOferta('Kit Panelas Tramontina Antiaderente\nDe R$ 120 por 🔥 R$ 89,90\nhttps://meli.la/xyz', {
      afiliado,
      resolver,
      cadastrar: async (o) => (cadastradas.push(o), 'cadastrada'),
    });

    assert.equal(cadastradas[0].nome, 'Kit Panelas Tramontina Antiaderente');
    assert.equal(cadastradas[0].urlImagem, imagem);
    assert.equal(cadastradas[0].linkAfiliado, `${produto}?matt_word=minhatag&matt_tool=99999999`);
  });

  it('com captcha na página do produto, usa a imagem da vitrine /social (foto em tamanho original)', async () => {
    const produto = 'https://www.mercadolivre.com.br/perfume-qaed/p/MLB78182407';
    const resolver: ResolverPagina = async (url) =>
      url === 'https://meli.la/1n67bXU'
        ? {
            urlFinal: 'https://www.mercadolivre.com.br/social/timedeofertas?matt_tool=1',
            redirecionamentos: [url],
            html: `<meta property="og:title" content="Perfume Árabe Qaed Al Fursan 90ml - R$ 140,04"/>
              <meta property="og:image" content="https://http2.mlstatic.com/D_NQ_NP_652611-MLA116654759175_082026-P.webp"/>
              <a href="${produto}?pdp_filters=item">x</a>`,
          }
        : { urlFinal: `https://www.mercadolivre.com.br/captcha/wall/web-risk-verification?go_url=${encodeURIComponent(url)}`, html: '<html></html>' };
    const cadastradas: CadastroOferta[] = [];

    await clonarOferta('Perfume Árabe Qaed Al Fursan 90ml\nDe R$ 249,99\nPor R$ 119,03 no Pix\nhttps://meli.la/1n67bXU', {
      afiliado,
      categoriaId: 1,
      resolver,
      cadastrar: async (o) => (cadastradas.push(o), 'cadastrada'),
    });

    assert.equal(cadastradas[0].descontoPercentual, 52);
    assert.equal(cadastradas[0].urlImagem, 'https://http2.mlstatic.com/D_NQ_NP_652611-MLA116654759175_082026-O.webp');
    assert.equal(cadastradas[0].categoriaId, 1);
  });

  it('com captcha do Mercado Livre, usa o produto do go_url e cadastra sem imagem', async () => {
    const produto = 'https://produto.mercadolivre.com.br/MLB-555666777-garrafa-termica-_JM';
    const resolver: ResolverPagina = async (url) => ({
      urlFinal: `https://www.mercadolivre.com.br/captcha/wall/web-risk-verification?go_url=${encodeURIComponent(url === 'https://meli.la/xyz' ? `${produto}?matt_tool=1` : url)}`,
      html: '<meta property="og:image" content="https://www.mercadolivre.com.br/logo.png">',
      redirecionamentos: [url],
    });
    const cadastradas: CadastroOferta[] = [];

    await clonarOferta('Garrafa Térmica Stanley 1L\nDe R$ 200\nPor R$ 150\nhttps://meli.la/xyz', {
      afiliado,
      resolver,
      cadastrar: async (o) => (cadastradas.push(o), 'cadastrada'),
    });

    assert.equal(cadastradas[0].linkAfiliado, `${produto}?matt_word=minhatag&matt_tool=99999999`);
    assert.equal(cadastradas[0].urlImagem, undefined);
  });

  it('ignora mensagens sem link do Mercado Livre e links que não levam a produto', async () => {
    const cadastrar = async () => assert.fail('não deveria cadastrar') as never;

    const semLink = await clonarOferta('Fone JBL R$ 199 https://s.shopee.com.br/abc', { afiliado, cadastrar });
    const semProduto = await clonarOferta('Fone JBL Tune Bluetooth\nDe R$ 299 por R$ 199 https://meli.la/abc', {
      afiliado,
      cadastrar,
      resolver: async () => ({ urlFinal: 'https://www.mercadolivre.com.br/gz/account-verification', html: '<html></html>' }),
    });

    assert.equal(semLink.status, 'ignorada');
    assert.equal(semProduto.status, 'ignorada');
  });

  it('descarta a mensagem sem nome ou sem desconto no texto, sem consultar o Mercado Livre', async () => {
    const deps = {
      afiliado,
      cadastrar: async () => assert.fail('não deveria cadastrar') as never,
      resolver: async () => assert.fail('não deveria resolver o link') as never,
    };

    const semNome = await clonarOferta('🔥 De R$ 120 por R$ 89,90\nhttps://meli.la/xyz', deps);
    const semDesconto = await clonarOferta('Kit Panelas Tramontina Antiaderente\nPor R$ 89,90\nhttps://meli.la/xyz', deps);

    assert.deepEqual(semNome, { status: 'ignorada', motivo: 'nome não encontrado' });
    assert.deepEqual(semDesconto, { status: 'ignorada', motivo: 'desconto não encontrado' });
  });

  it('descarta produto acima de R$ 500 e aceita exatamente R$ 500', async () => {
    const produto = 'https://produto.mercadolivre.com.br/MLB-1234567890-tv-_JM';
    const deps = { afiliado, resolver: async (url: string) => paginaProduto(url === 'https://meli.la/tv' ? produto : url) };

    const acima = await clonarOferta('Smart TV Samsung 50 polegadas\nDe R$ 2.999 por R$ 500,01\nhttps://meli.la/tv', {
      ...deps,
      cadastrar: async () => assert.fail('não deveria cadastrar') as never,
    });
    const noLimite = await clonarOferta('Smart TV Samsung 50 polegadas\nDe R$ 2.999 por R$ 500\nhttps://meli.la/tv', {
      ...deps,
      cadastrar: async () => 'cadastrada',
    });

    assert.equal(acima.status, 'ignorada');
    assert.equal(noLimite.status, 'cadastrada');
  });
});
