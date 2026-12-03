using Microsoft.Extensions.Options;
using MoneyHub.IA.Domain.Common;
using MoneyHub.IA.Domain.Interfaces.Ofertas;
using MoneyHub.IA.Domain.Ofertas;

namespace MoneyHub.IA.Application.UseCases
{
    public sealed class BuscarOfertasUseCase(
        IShopeeClient shopee,
        IOfertaSalvaRepository ofertas,
        IPaginacaoShopeeRepository paginacao,
        TimeProvider timeProvider,
        IOptions<ShopeeOptions> options)
    {
        private static readonly TimeZoneInfo FusoBrasilia = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

        private readonly ShopeeOptions _regras = options.Value;

        /// <summary>Ofertas da Shopee como vieram da API, sem filtros nem regras.</summary>
        public Task<Result<IReadOnlyList<ProdutoShopee>>> ListarAsync(int quantidade, CancellationToken ct) =>
            shopee.BuscarProdutosAsync(quantidade, ct);

        /// <summary>
        /// Busca páginas da Shopee e grava as ofertas aprovadas até atingir a meta diária (contada pela data de gravação
        /// no fuso de Brasília), acabar o catálogo.
        /// </summary>
        public async Task<Result<ResumoBuscaOfertas>> ExecutarAsync(int quantidade, CancellationToken ct)
        {
            var (inicioDia, fimDia) = HojeEmBrasilia();
            var meta = _regras.MetaOfertasDia;

            var gravadasAntes = await ofertas.ContarGravadasEntreAsync(inicioDia, fimDia, ct);
            if (gravadasAntes >= meta)
                return Result.Ok(
                    new ResumoBuscaOfertas(meta, gravadasAntes, 0, 0, gravadasAntes, true),
                    $"Meta do dia já atendida: {gravadasAntes} de {meta} ofertas gravadas hoje.");

            var tokensDoDia = (await ofertas.ListarNomesGravadasEntreAsync(inicioDia, fimDia, ct))
                .Select(SimilaridadeNomes.Tokens)
                .ToList();

            var gravadasHoje = gravadasAntes;
            var paginas = 0;
            var fimDoCatalogo = false;

            while (gravadasHoje < meta)
            {
                var resultado = await shopee.BuscarProdutosAsync(quantidade, ct);
                if (resultado.IsFailure || resultado.Data is null)
                    return Result.Fail<ResumoBuscaOfertas>(resultado.Message, resultado.ErrorType);

                paginas++;

                var candidatos = resultado.Data
                    .Where(AtendeRegras)
                    .DistinctBy(p => p.ItemId)
                    .OrderBy(PrioridadeCategoria);

                var selecionados = new List<ProdutoShopee>();
                foreach (var produto in candidatos)
                {
                    var tokens = SimilaridadeNomes.Tokens(produto.Nome);
                    if (tokensDoDia.Any(t => SimilaridadeNomes.Jaccard(tokens, t) >= _regras.SimilaridadeNomeMax))
                        continue;

                    tokensDoDia.Add(tokens);
                    selecionados.Add(produto);
                }

                await ofertas.SalvarNovasAsync(selecionados.Select(ParaOfertaAguardando), ct);

                gravadasHoje = await ofertas.ContarGravadasEntreAsync(inicioDia, fimDia, ct);

                // A paginação volta para 0 quando a Shopee informa que não há próxima página
                if (await paginacao.ObterUltimaPaginaAsync(ct) == 0)
                {
                    fimDoCatalogo = true;
                    break;
                }
            }

            var metaAtingida = gravadasHoje >= meta;
            var resumo = new ResumoBuscaOfertas(meta, gravadasAntes, paginas, gravadasHoje - gravadasAntes, gravadasHoje, metaAtingida);

            var motivo = metaAtingida ? "Meta do dia atingida"
                : fimDoCatalogo ? "Fim do catálogo antes de atingir a meta"
                : "Busca encerrada antes de atingir a meta";

            return Result.Ok(resumo, $"{motivo}: {gravadasHoje} de {meta} ofertas gravadas hoje.");
        }

        private (DateTimeOffset Inicio, DateTimeOffset Fim) HojeEmBrasilia()
        {
            var hoje = TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), FusoBrasilia).Date;
            var fim = hoje.AddDays(1).AddSeconds(-1);

            return (new DateTimeOffset(hoje, FusoBrasilia.GetUtcOffset(hoje)), new DateTimeOffset(fim, FusoBrasilia.GetUtcOffset(fim)));
        }

        private OfertaSalva ParaOfertaAguardando(ProdutoShopee p) =>
            new(p.ItemId, p.Nome, p.Preco, p.DescontoPercentual, p.UrlImagem, p.LinkAfiliado, StatusOferta.Aguardando, timeProvider.GetUtcNow());

        private const int CategoriaMaeEBebe = 100632;
        private const int CategoriaCasaEDecoracao = 100636;
        private const int CategoriaExcluida = 100390;
        private const int CategoriaRoupasFemininas = 100017;

        private static readonly HashSet<int> CategoriasPermitidas =
        [
            100009, // Acessórios de Moda
            100013, // Celulares e Dispositivos
            CategoriaRoupasFemininas,
            100535, // Áudio
            CategoriaMaeEBebe,
            CategoriaCasaEDecoracao,
            100637  // Esportes e Lazer
        ];

        private bool AtendeRegras(ProdutoShopee p) =>
            CategoriaPermitida(p) && PrecoDentroDaFaixa(p) && ComissaoSuficiente(p) && VendasSuficientes(p) && NotaSuficiente(p);

        private static bool CategoriaPermitida(ProdutoShopee p) =>
            !SubcategoriaRoupaExcluida(p) && p.CategoriaIds.Any(CategoriasPermitidas.Contains);

        // Roupas Femininas (principal) com 100390 como terceiro nível: [100017, x, 100390]
        private static bool SubcategoriaRoupaExcluida(ProdutoShopee p) =>
            p.CategoriaIds.Count >= 3 && p.CategoriaIds[0] == CategoriaRoupasFemininas && p.CategoriaIds[2] == CategoriaExcluida;

        // Casa e Decoração no topo, depois Mãe e Bebê, depois as demais
        private static int PrioridadeCategoria(ProdutoShopee p) =>
            p.CategoriaIds.Contains(CategoriaCasaEDecoracao) ? 0
            : p.CategoriaIds.Contains(CategoriaMaeEBebe) ? 1
            : 2;

        private bool PrecoDentroDaFaixa(ProdutoShopee p) => p.Preco >= _regras.PrecoMin && p.Preco <= _regras.PrecoMax;

        private bool ComissaoSuficiente(ProdutoShopee p) => p.TaxaComissao >= _regras.ComissaoMin;

        private bool VendasSuficientes(ProdutoShopee p) => p.Vendas >= _regras.VendasMin;

        private bool NotaSuficiente(ProdutoShopee p) => p.Avaliacao >= _regras.NotaMin;
    }
}
