import { Cartao, Categoria, Conta, Meta, Transacao, Usuario } from '../../models';
import { hoje, paraIso, somarDias, somarMeses } from '../../utils/datas';

/*
 * Dados de exemplo gerados em relação à data atual, para que o app
 * sempre mostre os últimos 6 meses com movimento.
 */

export const CONTAS_MOCK: Conta[] = [
  { id: 'conta-nubank', nome: 'Nubank', banco: 'Nu Pagamentos', tipo: 'corrente', saldo: 8420.35, agencia: '0001', numero: '84213-7' },
  { id: 'conta-itau', nome: 'Itaú', banco: 'Itaú Unibanco', tipo: 'corrente', saldo: 3215.8, agencia: '1529', numero: '30987-2' },
  { id: 'conta-poupanca', nome: 'Poupança Caixa', banco: 'Caixa Econômica', tipo: 'poupanca', saldo: 15600, agencia: '0632', numero: '00012345-9' },
  { id: 'conta-xp', nome: 'XP Investimentos', banco: 'XP Inc.', tipo: 'investimento', saldo: 42300.12 },
];

export const CARTOES_MOCK: Cartao[] = [
  {
    id: 'cartao-nubank',
    nome: 'Nubank Ultravioleta',
    banco: 'Nubank',
    bandeira: 'Mastercard',
    ultimosDigitos: '4821',
    titular: 'MARIANA COSTA',
    limite: 12000,
    faturaAtual: 2340.55,
    diaFechamento: 3,
    diaVencimento: 10,
  },
  {
    id: 'cartao-itau',
    nome: 'Itaú Personnalité',
    banco: 'Itaú',
    bandeira: 'Visa',
    ultimosDigitos: '1937',
    titular: 'MARIANA COSTA',
    limite: 8500,
    faturaAtual: 1180.2,
    diaFechamento: 20,
    diaVencimento: 27,
  },
];

export const CATEGORIAS_MOCK: Categoria[] = [
  { id: 'cat-alimentacao', nome: 'Alimentação', icone: 'utensils', cor: '#F59E4B', tipo: 'despesa', limiteMensal: 1600 },
  { id: 'cat-moradia', nome: 'Moradia', icone: 'house', cor: '#8AB4F8', tipo: 'despesa', limiteMensal: 3200 },
  { id: 'cat-transporte', nome: 'Transporte', icone: 'car', cor: '#B39DDB', tipo: 'despesa', limiteMensal: 650 },
  { id: 'cat-lazer', nome: 'Lazer', icone: 'film', cor: '#F48FB1', tipo: 'despesa', limiteMensal: 450 },
  { id: 'cat-saude', nome: 'Saúde', icone: 'heart-pulse', cor: '#80CBC4', tipo: 'despesa', limiteMensal: 400 },
  { id: 'cat-educacao', nome: 'Educação', icone: 'graduation-cap', cor: '#FFD180', tipo: 'despesa', limiteMensal: 500 },
  { id: 'cat-compras', nome: 'Compras', icone: 'shopping-bag', cor: '#BCAAA4', tipo: 'despesa', limiteMensal: 600 },
  { id: 'cat-assinaturas', nome: 'Assinaturas', icone: 'repeat', cor: '#90A4AE', tipo: 'despesa', limiteMensal: 150 },
  { id: 'cat-salario', nome: 'Salário', icone: 'briefcase', cor: '#6FCF97', tipo: 'receita' },
  { id: 'cat-freelance', nome: 'Freelance', icone: 'laptop', cor: '#A5D6A7', tipo: 'receita' },
  { id: 'cat-rendimentos', nome: 'Rendimentos', icone: 'trending-up', cor: '#81C784', tipo: 'receita' },
];

interface ModeloTransacao {
  descricao: string;
  tipo: Transacao['tipo'];
  categoriaId: string;
  contaId: string;
  dia: number;
  valorBase: number;
  /** Variação máxima (fração) aplicada ao valor base a cada mês. 0 = valor fixo. */
  variacao?: number;
  /** Em quais meses (0 = mais antigo, 5 = atual) a transação ocorre. Padrão: todos. */
  meses?: number[];
  /** Contas fixas que, no mês atual, ficam pendentes com vencimento nos próximos dias. */
  vencimentoEmDias?: number;
  observacao?: string;
}

const MODELOS: ModeloTransacao[] = [
  { descricao: 'Salário', tipo: 'receita', categoriaId: 'cat-salario', contaId: 'conta-nubank', dia: 5, valorBase: 8500 },
  { descricao: 'Projeto freelance de UI', tipo: 'receita', categoriaId: 'cat-freelance', contaId: 'conta-itau', dia: 17, valorBase: 2200, variacao: 0.25, meses: [0, 2, 3, 5] },
  { descricao: 'Rendimento CDB', tipo: 'receita', categoriaId: 'cat-rendimentos', contaId: 'conta-xp', dia: 1, valorBase: 380, variacao: 0.08 },
  { descricao: 'Aluguel do apartamento', tipo: 'despesa', categoriaId: 'cat-moradia', contaId: 'conta-itau', dia: 8, valorBase: 2200 },
  { descricao: 'Conta de luz', tipo: 'despesa', categoriaId: 'cat-moradia', contaId: 'conta-nubank', dia: 20, valorBase: 185, variacao: 0.2, vencimentoEmDias: 3 },
  { descricao: 'Internet fibra', tipo: 'despesa', categoriaId: 'cat-moradia', contaId: 'conta-nubank', dia: 22, valorBase: 119.9, vencimentoEmDias: 6 },
  { descricao: 'Condomínio', tipo: 'despesa', categoriaId: 'cat-moradia', contaId: 'conta-itau', dia: 25, valorBase: 540, vencimentoEmDias: 9 },
  { descricao: 'Supermercado Pão de Açúcar', tipo: 'despesa', categoriaId: 'cat-alimentacao', contaId: 'cartao-nubank', dia: 9, valorBase: 780, variacao: 0.18 },
  { descricao: 'iFood', tipo: 'despesa', categoriaId: 'cat-alimentacao', contaId: 'cartao-nubank', dia: 14, valorBase: 168, variacao: 0.3 },
  { descricao: 'Feira e hortifrúti', tipo: 'despesa', categoriaId: 'cat-alimentacao', contaId: 'conta-nubank', dia: 3, valorBase: 142, variacao: 0.2, meses: [1, 2, 4, 5] },
  { descricao: 'Posto Shell', tipo: 'despesa', categoriaId: 'cat-transporte', contaId: 'cartao-itau', dia: 11, valorBase: 290, variacao: 0.15 },
  { descricao: 'Uber', tipo: 'despesa', categoriaId: 'cat-transporte', contaId: 'cartao-nubank', dia: 2, valorBase: 86, variacao: 0.35, meses: [0, 1, 3, 4, 5] },
  { descricao: 'Netflix', tipo: 'despesa', categoriaId: 'cat-assinaturas', contaId: 'cartao-itau', dia: 10, valorBase: 55.9 },
  { descricao: 'Spotify Família', tipo: 'despesa', categoriaId: 'cat-assinaturas', contaId: 'cartao-itau', dia: 10, valorBase: 34.9 },
  { descricao: 'Academia Smart Fit', tipo: 'despesa', categoriaId: 'cat-saude', contaId: 'conta-nubank', dia: 6, valorBase: 119.9 },
  { descricao: 'Farmácia Drogasil', tipo: 'despesa', categoriaId: 'cat-saude', contaId: 'cartao-nubank', dia: 16, valorBase: 96, variacao: 0.4, meses: [1, 3, 5] },
  { descricao: 'Curso de inglês', tipo: 'despesa', categoriaId: 'cat-educacao', contaId: 'conta-itau', dia: 7, valorBase: 389, observacao: 'Mensalidade' },
  { descricao: 'Cinema e jantar', tipo: 'despesa', categoriaId: 'cat-lazer', contaId: 'cartao-nubank', dia: 19, valorBase: 210, variacao: 0.3, meses: [0, 2, 4] },
  { descricao: 'Show no Allianz Parque', tipo: 'despesa', categoriaId: 'cat-lazer', contaId: 'cartao-itau', dia: 4, valorBase: 520, meses: [3], observacao: 'Ingresso pista' },
  { descricao: 'Livraria Cultura', tipo: 'despesa', categoriaId: 'cat-educacao', contaId: 'cartao-nubank', dia: 13, valorBase: 128, variacao: 0.2, meses: [1, 4] },
  { descricao: 'Roupas Renner', tipo: 'despesa', categoriaId: 'cat-compras', contaId: 'cartao-itau', dia: 21, valorBase: 340, variacao: 0.3, meses: [0, 3, 5] },
  { descricao: 'Amazon - eletrônicos', tipo: 'despesa', categoriaId: 'cat-compras', contaId: 'cartao-nubank', dia: 24, valorBase: 459, meses: [2] },
];

/** Variação determinística entre -1 e 1, para os dados serem estáveis entre recargas. */
function ruido(semente: number): number {
  const x = Math.sin(semente * 9301 + 49297) * 233280;
  return (x - Math.floor(x)) * 2 - 1;
}

function arredondar(valor: number): number {
  return Math.round(valor * 100) / 100;
}

function gerarTransacoes(): Transacao[] {
  const referencia = hoje();
  const transacoes: Transacao[] = [];
  let sequencia = 1;

  for (let indiceMes = 0; indiceMes < 6; indiceMes++) {
    const inicioMes = somarMeses(referencia, indiceMes - 5);
    const ultimoDia = new Date(inicioMes.getFullYear(), inicioMes.getMonth() + 1, 0).getDate();
    const mesAtual = indiceMes === 5;

    MODELOS.forEach((modelo, indiceModelo) => {
      if (modelo.meses && !modelo.meses.includes(indiceMes)) return;

      const fator = modelo.variacao ? 1 + ruido(indiceMes * 31 + indiceModelo) * modelo.variacao : 1;
      const valor = arredondar(modelo.valorBase * fator);
      let data = new Date(inicioMes.getFullYear(), inicioMes.getMonth(), Math.min(modelo.dia, ultimoDia));
      let status: Transacao['status'] = 'efetivada';

      if (mesAtual) {
        if (modelo.vencimentoEmDias !== undefined) {
          data = somarDias(referencia, modelo.vencimentoEmDias);
          status = 'pendente';
        } else if (data > referencia) {
          status = 'pendente';
        }
      }

      transacoes.push({
        id: `tx-${String(sequencia++).padStart(3, '0')}`,
        tipo: modelo.tipo,
        descricao: modelo.descricao,
        valor,
        categoriaId: modelo.categoriaId,
        contaId: modelo.contaId,
        data: paraIso(data),
        status,
        observacao: modelo.observacao,
      });
    });
  }

  // Parcela avulsa a vencer, para compor o card de contas a vencer
  transacoes.push({
    id: `tx-${String(sequencia++).padStart(3, '0')}`,
    tipo: 'despesa',
    descricao: 'Seguro do carro',
    valor: 312.4,
    categoriaId: 'cat-transporte',
    contaId: 'conta-itau',
    data: paraIso(somarDias(referencia, 12)),
    status: 'pendente',
    observacao: 'Parcela 4 de 10',
  });

  return transacoes.sort((a, b) => b.data.localeCompare(a.data));
}

export const TRANSACOES_MOCK: Transacao[] = gerarTransacoes();

function prazoEmMeses(meses: number): string {
  const ref = hoje();
  return paraIso(new Date(ref.getFullYear(), ref.getMonth() + meses, 28));
}

export const METAS_MOCK: Meta[] = [
  { id: 'meta-reserva', nome: 'Reserva de emergência', descricao: '6 meses de custo de vida', icone: 'shield-check', valorAtual: 28400, valorAlvo: 36000, prazo: prazoEmMeses(8) },
  { id: 'meta-japao', nome: 'Viagem para o Japão', descricao: 'Passagens e hospedagem para 15 dias', icone: 'plane', valorAtual: 8750, valorAlvo: 25000, prazo: prazoEmMeses(11) },
  { id: 'meta-notebook', nome: 'Notebook novo', descricao: 'MacBook Air para trabalho', icone: 'laptop', valorAtual: 4200, valorAlvo: 7500, prazo: prazoEmMeses(4) },
  { id: 'meta-apartamento', nome: 'Entrada do apartamento', descricao: '20% do valor do imóvel', icone: 'key-round', valorAtual: 32000, valorAlvo: 120000, prazo: prazoEmMeses(36) },
];

export const USUARIO_MOCK: Usuario = {
  id: 'usr-1',
  nome: 'Mariana Costa',
  email: 'mariana.costa@email.com',
  telefone: '(11) 98765-4321',
  moeda: 'BRL',
  idioma: 'pt-BR',
  notificacoes: {
    contasAVencer: true,
    limiteCategoria: true,
    metasAtingidas: true,
    resumoSemanal: false,
  },
};
