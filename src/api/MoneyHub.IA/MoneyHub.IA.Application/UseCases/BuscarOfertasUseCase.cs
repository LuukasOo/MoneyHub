using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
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
        IOptions<ShopeeOptions> options,
        ILogger<BuscarOfertasUseCase> logger)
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

            while (gravadasHoje < meta && paginas < _regras.MaxPaginasPorBusca)
            {
                var resultado = await shopee.BuscarProdutosAsync(quantidade, ct);
                if (resultado.IsFailure || resultado.Data is null)
                    return Result.Fail<ResumoBuscaOfertas>(resultado.Message, resultado.ErrorType);

                paginas++;

                LogarRejeicoes(resultado.Data);

                var candidatos = resultado.Data
                    .Where(AtendeRegras)
                    .DistinctBy(p => p.ItemId);

                var selecionados = new List<ProdutoShopee>();
                foreach (var produto in candidatos)
                {
                    var tokens = SimilaridadeNomes.Tokens(produto.Nome);
                    if (tokensDoDia.Any(t => SimilaridadeNomes.Jaccard(tokens, t) >= _regras.SimilaridadeNomeMax))
                    {
                        logger.LogInformation("Busca Shopee: descartado por nome parecido com oferta do dia: {ItemId} {Nome}", produto.ItemId, produto.Nome);
                        continue;
                    }

                    tokensDoDia.Add(tokens);
                    selecionados.Add(produto);
                }

                await ofertas.SalvarNovasAsync(selecionados.Select(ParaOfertaAguardando), ct);

                gravadasHoje = await ofertas.ContarGravadasEntreAsync(inicioDia, fimDia, ct);

                logger.LogInformation("Busca Shopee: página com {Selecionados} selecionados (sem repetidos do dia); {Gravadas} de {Meta} gravadas hoje.",
                    selecionados.Count, gravadasHoje, meta);

                // A paginação volta para 0 quando a Shopee devolve página vazia ou quando chega em PaginaMaxima
                if (await paginacao.ObterUltimaPaginaAsync(ct) == 0)
                {
                    fimDoCatalogo = true;
                    break;
                }
            }

            var metaAtingida = gravadasHoje >= meta;
            var resumo = new ResumoBuscaOfertas(meta, gravadasAntes, paginas, gravadasHoje - gravadasAntes, gravadasHoje, metaAtingida);

            var motivo = metaAtingida ? "Meta do dia atingida"
                : fimDoCatalogo ? "Fim do catálogo antes de atingir a meta (próxima busca recomeça da página 1)"
                : $"Limite de {_regras.MaxPaginasPorBusca} páginas por busca atingido; a próxima busca continua de onde parou";

            return Result.Ok(resumo, $"{motivo}: {gravadasHoje} de {meta} ofertas gravadas hoje.");
        }

        private (DateTimeOffset Inicio, DateTimeOffset Fim) HojeEmBrasilia()
        {
            var hoje = TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), FusoBrasilia).Date;
            var fim = hoje.AddDays(1).AddSeconds(-1);

            return (new DateTimeOffset(hoje, FusoBrasilia.GetUtcOffset(hoje)), new DateTimeOffset(fim, FusoBrasilia.GetUtcOffset(fim)));
        }

        private OfertaSalva ParaOfertaAguardando(ProdutoShopee p) =>
            new(p.ItemId, p.Nome, p.Preco, p.DescontoPercentual, p.UrlImagem, p.LinkAfiliado, StatusOferta.Aguardando, timeProvider.GetUtcNow(),
                CategoriaId: CategoriaPrincipal(p));

        // Primeira categoria permitida do caminho do produto (do nível mais alto para o mais baixo)
        private static int? CategoriaPrincipal(ProdutoShopee p) =>
            p.CategoriaIds.Where(CategoriasPermitidas.Contains).Select(c => (int?)c).FirstOrDefault();

        private static readonly HashSet<int> CategoriasPermitidas =
        [
            100009, // Acessórios de Moda
            100013, // Celulares e Dispositivos
            // 100017, // Roupas Femininas (desativada para teste)
            100535, // Áudio
            100632, // Mãe e Bebê
            100636, // Casa e Decoração
            100637  // Esportes e Lazer
        ];

        // Filtro de palavras proibidas desativado para teste. Para reativar: descomentar os blocos abaixo e a chamada em AtendeRegras.
        /*
        // Palavra/frase inteira, sem acento e sem diferenciar maiúsculas ("Calçinha" casa com "calcinha", "cinta-liga" com "cinta liga")
        private static readonly string[] TermosProibidos =
        [
            "sensual", "sensuais", "sensualidade", "sensualizar", "sensualizando", "senusal", "senusais", "sensuall", "sensaul", "sensuau",
            "sedutora", "sedutor", "sedução", "provocante", "provocativa",
            "sexy", "sexys", "sexi", "sexie", "sexxy", "seksi", "sexo", "sexual", "sexuais", "sexualizada", "sex", "sex shop", "sexshop",
            "lingerie", "lingeries", "lingirie", "lingeri", "lingerei", "langerie", "lingerrie",
            "calcinha", "calcinhas", "calçinha", "calcinha fio dental", "fio dental", "tanga",
            "sutiã", "sutia", "sutiãs", "sutias", "babydoll", "baby doll", "camisola", "camisolas",
            "cinta liga", "cinta-liga", "espartilho", "corset", "corselet",
            "body de renda", "conjunto de renda", "renda transparente", "meia arrastão", "meia 7/8",
            "erótico", "erótica", "eróticos", "erotico", "erotica", "erotismo", "adulto", "adultos",
            "nude", "nudes", "nu", "nua", "nus", "nuas", "pelada", "peladas", "pelado", "topless", "nudez",
            "pornô", "porno", "porn", "xxx", "hot", "gostosa", "gostosas", "safada", "safadas", "fetiche", "fetiches",
            "boudoir", "ensaio sensual", "ensaio sexy", "intimo", "íntimo", "íntima", "intimas", "íntimas"
        ];

        private static readonly string[] TermosProibidosNormalizados = TermosProibidos
            .Select(t => " " + string.Join(' ', SimilaridadeNomes.Normalizar(t).Split(' ', StringSplitOptions.RemoveEmptyEntries)) + " ")
            .Distinct()
            .ToArray();

        // "+18" / "18+" checados no nome original, pois a normalização remove o "+" (e "18" sozinho é comum, ex.: "kit 18 peças")
        private static readonly Regex ConteudoAdulto = new(@"(?<![\w+])(\+18|18\+)(?![\w+])", RegexOptions.Compiled);
        */

        private bool AtendeRegras(ProdutoShopee p) =>
            CategoriaPermitida(p) /* && !ContemTermoProibido(p) */ && PrecoDentroDaFaixa(p) && ComissaoSuficiente(p) && VendasSuficientes(p) && NotaSuficiente(p);

        private static bool CategoriaPermitida(ProdutoShopee p) =>
            p.CategoriaIds.Any(CategoriasPermitidas.Contains);

        /*
        private static bool ContemTermoProibido(ProdutoShopee p)
        {
            if (string.IsNullOrWhiteSpace(p.Nome))
                return false;

            if (ConteudoAdulto.IsMatch(p.Nome))
                return true;

            var nome = " " + string.Join(' ', SimilaridadeNomes.Normalizar(p.Nome).Split(' ', StringSplitOptions.RemoveEmptyEntries)) + " ";
            return TermosProibidosNormalizados.Any(t => nome.Contains(t, StringComparison.Ordinal));
        }
        */

        // Diagnóstico: quantos produtos da página cada regra reprovaria (um produto pode ser reprovado por várias)
        private void LogarRejeicoes(IReadOnlyList<ProdutoShopee> produtos)
        {
            logger.LogInformation(
                "Busca Shopee: {Total} produtos na página, {Aprovados} aprovados. Reprovados por categoria: {Categoria}, preço: {Preco}, comissão: {Comissao}, vendas: {Vendas}, nota: {Nota}.",
                produtos.Count,
                produtos.Count(AtendeRegras),
                produtos.Count(p => !CategoriaPermitida(p)),
                produtos.Count(p => !PrecoDentroDaFaixa(p)),
                produtos.Count(p => !ComissaoSuficiente(p)),
                produtos.Count(p => !VendasSuficientes(p)),
                produtos.Count(p => !NotaSuficiente(p)));
        }

        private bool PrecoDentroDaFaixa(ProdutoShopee p) => p.Preco >= _regras.PrecoMin && p.Preco <= _regras.PrecoMax;

        private bool ComissaoSuficiente(ProdutoShopee p) => p.TaxaComissao >= _regras.ComissaoMin;

        private bool VendasSuficientes(ProdutoShopee p) => p.Vendas >= _regras.VendasMin;

        private bool NotaSuficiente(ProdutoShopee p) => p.Avaliacao >= _regras.NotaMin;
    }
}
