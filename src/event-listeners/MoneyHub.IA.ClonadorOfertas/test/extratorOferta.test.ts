import assert from 'node:assert/strict';
import { describe, it } from 'node:test';
import { extrairOferta } from '../src/extratorOferta.ts';

describe('extrairOferta', () => {
  it('lê nome, preço final e original no formato De/Por em linhas separadas', () => {
    const oferta = extrairOferta(`🔥 OFERTA IMPERDÍVEL 🔥

🛍️ *Air Fryer Mondial 4L Preta Family*

De ❌ R$ 399,90
🔥 Por ✅ R$ 249,90

🛒 Compre aqui 👉 https://meli.la/abc123`);

    assert.deepEqual(oferta, { nome: 'Air Fryer Mondial 4L Preta Family', preco: 249.9, precoOriginal: 399.9, descontoPercentual: 38 });
  });

  it('lê De e Por na mesma linha e valores com milhar', () => {
    const oferta = extrairOferta('Smart TV Samsung 50 polegadas 4K\nDe R$ 2.999,00 por R$ 1.899,00\nhttps://mercadolivre.com/sec/xyz');

    assert.equal(oferta?.preco, 1899);
    assert.equal(oferta?.precoOriginal, 2999);
    assert.equal(oferta?.descontoPercentual, 37);
  });

  it('ignora cupom, frete e parcelas ao procurar o preço', () => {
    const oferta = extrairOferta(`Fone Bluetooth JBL Tune 520BT
R$ 199,00
🎟️ Cupom de R$ 20 OFF
🚚 Frete grátis acima de R$ 79
ou 10x de R$ 19,90 sem juros`);

    assert.equal(oferta?.preco, 199);
    assert.equal(oferta?.precoOriginal, undefined);
    assert.equal(oferta?.descontoPercentual, undefined);
  });

  it('sem rótulos, usa o menor preço como final e o maior como original', () => {
    const oferta = extrairOferta('Cafeteira Expresso Oster Prima Latte\n~R$ 899~\nR$ 599,90');

    assert.equal(oferta?.preco, 599.9);
    assert.equal(oferta?.precoOriginal, 899);
  });

  it('retorna undefined quando não há preço', () => {
    assert.equal(extrairOferta('Bom dia, grupo! Hoje tem muita oferta boa https://meli.la/abc'), undefined);
  });
});
