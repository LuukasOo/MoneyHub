export interface CadastroOferta {
  nome: string;
  preco: number;
  linkAfiliado: string;
  descontoPercentual?: number;
  urlImagem?: string;
  itemId: string;
  categoriaId?: number;
}

export type ResultadoCadastro = 'cadastrada' | 'duplicada';

/** Cadastra a oferta na fila da API (POST /ofertas/cadastrar, status Aguardando). */
export class MoneyHubApi {
  private readonly baseUrl: string;

  constructor(baseUrl: string) {
    this.baseUrl = baseUrl;
  }

  async cadastrarOferta(oferta: CadastroOferta): Promise<ResultadoCadastro> {
    const resposta = await fetch(new URL('ofertas/cadastrar', this.baseUrl), {
      method: 'POST',
      headers: { 'content-type': 'application/json' },
      body: JSON.stringify(oferta),
      signal: AbortSignal.timeout(30_000),
    });

    if (resposta.status === 201) return 'cadastrada';
    if (resposta.status === 409) return 'duplicada';

    const corpo = await resposta.text().catch(() => '');
    throw new Error(`API respondeu ${resposta.status} ao cadastrar a oferta ${oferta.itemId}: ${corpo.slice(0, 500)}`);
  }
}
