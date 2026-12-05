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
        TimeProvider timeProvider,
        IOptions<ShopeeOptions> options,
        IOptions<OfertasOptions> ofertasOptions,
        ILogger<BuscarOfertasUseCase> logger)
    {
        private static readonly TimeZoneInfo FusoBrasilia = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

        private readonly ShopeeOptions _regras = options.Value;

        /// <summary>
        /// Busca páginas da Shopee e grava as ofertas aprovadas. Com <paramref name="necessarias"/> informado, grava só o
        /// que falta para haver essa quantidade de ofertas pendentes (não chama a Shopee se as pendentes já bastam).
        /// Em qualquer caso, para na meta diária (contada pela data de gravação no fuso de Brasília) ou no fim do catálogo.
        /// </summary>
        public async Task<Result<ResumoBuscaOfertas>> ExecutarAsync(int quantidade, int? necessarias, CancellationToken ct)
        {
            var (inicioDia, fimDia) = HojeEmBrasilia();
            var meta = _regras.MetaOfertasDia;

            // Pendentes vencidas não são enviadas; apagá-las libera o item_id para ser gravado de novo com dados atuais
            var cortePendentes = ofertasOptions.Value.CortePendentes(timeProvider.GetUtcNow());
            var vencidas = await ofertas.ApagarPendentesAntesDeAsync(cortePendentes, ct);
            if (vencidas > 0)
                logger.LogInformation("Busca Shopee: {Vencidas} ofertas pendentes vencidas apagadas.", vencidas);

            var gravadasAntes = await ofertas.ContarGravadasEntreAsync(inicioDia, fimDia, ct);
            var pendentes = await ofertas.ContarPendentesAsync(cortePendentes, ct);

            if (necessarias is not null && pendentes >= necessarias)
                return Result.Ok(
                    new ResumoBuscaOfertas(meta, gravadasAntes, 0, 0, gravadasAntes, gravadasAntes >= meta, Necessarias: necessarias, Pendentes: pendentes),
                    $"Busca não necessária: {pendentes} ofertas pendentes já cobrem os {necessarias} envios previstos.");

            if (gravadasAntes >= meta)
                return Result.Ok(
                    new ResumoBuscaOfertas(meta, gravadasAntes, 0, 0, gravadasAntes, true, Necessarias: necessarias, Pendentes: pendentes),
                    $"Meta do dia já atendida: {gravadasAntes} de {meta} ofertas gravadas hoje.");

            var nomesDoDia = await ofertas.ListarNomesGravadasEntreAsync(inicioDia, fimDia, ct);
            var tokensDoDia = nomesDoDia.Select(SimilaridadeNomes.Tokens).ToList();
            var natalHoje = nomesDoDia.Count(EhNatal);

            var gravadasHoje = gravadasAntes;
            var paginas = 0;
            var fimDoCatalogo = false;
            var limitePaginas = false;
            PaginaShopee? ultimaPagina = null;

            bool PrecisaDeMais() => gravadasHoje < meta && (necessarias is null || pendentes < necessarias);

            while (PrecisaDeMais())
            {
                if (paginas >= _regras.MaxPaginasPorBusca)
                {
                    limitePaginas = true;
                    break;
                }

                var resultado = await shopee.BuscarProdutosAsync(quantidade, ct);
                if (resultado.IsFailure || resultado.Data is null)
                    return Result.Fail<ResumoBuscaOfertas>(resultado.Message, resultado.ErrorType);

                ultimaPagina = resultado.Data;
                paginas++;

                LogarRejeicoes(ultimaPagina.Produtos);

                var candidatos = ultimaPagina.Produtos
                    .Where(AtendeRegras)
                    .DistinctBy(p => p.ItemId);

                var limite = Math.Min(meta - gravadasHoje, necessarias is null ? int.MaxValue : necessarias.Value - pendentes);
                var selecionados = new List<ProdutoShopee>();
                foreach (var produto in candidatos)
                {
                    if (selecionados.Count >= limite)
                        break;

                    var tokens = SimilaridadeNomes.Tokens(produto.Nome);
                    if (tokensDoDia.Any(t => SimilaridadeNomes.Jaccard(tokens, t) >= _regras.SimilaridadeNomeMax))
                        continue;

                    var natal = EhNatal(produto.Nome);
                    if (natal && natalHoje >= _regras.MaxOfertasNatalDia)
                        continue;

                    if (natal)
                        natalHoje++;

                    tokensDoDia.Add(tokens);
                    selecionados.Add(produto);
                }

                await ofertas.SalvarNovasAsync(selecionados.Select(ParaOfertaAguardando), ct);

                gravadasHoje = await ofertas.ContarGravadasEntreAsync(inicioDia, fimDia, ct);
                pendentes = await ofertas.ContarPendentesAsync(cortePendentes, ct);

                logger.LogInformation("Busca Shopee: página {Pagina} (hasNextPage: {HasNextPage}) com {Selecionados} selecionados; {Pendentes} pendentes (necessárias: {Necessarias}); {Gravadas} de {Meta} gravadas hoje.",
                    ultimaPagina.Pagina, ultimaPagina.HasNextPage, selecionados.Count, pendentes, necessarias, gravadasHoje, meta);

                if (!ultimaPagina.HasNextPage)
                {
                    fimDoCatalogo = true;
                    break;
                }
            }

            var metaAtingida = gravadasHoje >= meta;
            var resumo = new ResumoBuscaOfertas(meta, gravadasAntes, paginas, gravadasHoje - gravadasAntes, gravadasHoje, metaAtingida,
                ultimaPagina?.Pagina, ultimaPagina?.HasNextPage, necessarias, pendentes);

            var motivo = necessarias is not null && pendentes >= necessarias ? $"Ofertas suficientes para os {necessarias} envios previstos"
                : metaAtingida ? "Meta do dia atingida"
                : fimDoCatalogo ? "Fim do catálogo antes de atingir o necessário"
                : limitePaginas ? $"Limite de {_regras.MaxPaginasPorBusca} páginas atingido antes do necessário"
                : "Busca encerrada antes de atingir o necessário";

            return Result.Ok(resumo, $"{motivo}: {pendentes} pendentes; {gravadasHoje} de {meta} ofertas gravadas hoje.");
        }

        private (DateTimeOffset Inicio, DateTimeOffset Fim) HojeEmBrasilia()
        {
            var hoje = TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), FusoBrasilia).Date;
            var fim = hoje.AddDays(1).AddSeconds(-1);

            return (new DateTimeOffset(hoje, FusoBrasilia.GetUtcOffset(hoje)), new DateTimeOffset(fim, FusoBrasilia.GetUtcOffset(fim)));
        }

        private OfertaSalva ParaOfertaAguardando(ProdutoShopee p) =>
            new(p.ItemId, p.Nome, p.Preco, p.DescontoPercentual, p.UrlImagem, p.LinkAfiliado,             StatusOferta.Aguardando, timeProvider.GetUtcNow(),
                CategoriaId: ShopeeOptions.CategoriaShopee);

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
            /* !ContemTermoProibido(p) && */ PrecoDentroDaFaixa(p) && ComissaoSuficiente(p) && VendasSuficientes(p) && NotaSuficiente(p);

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
                "Busca Shopee: {Total} produtos na página, {Aprovados}                 aprovados. Reprovados por preço: {Preco}, comissão: {Comissao}, vendas: {Vendas}, nota: {Nota}.",
                produtos.Count,
                produtos.Count(AtendeRegras),
                produtos.Count(p => !PrecoDentroDaFaixa(p)),
                produtos.Count(p => !ComissaoSuficiente(p)),
                produtos.Count(p => !VendasSuficientes(p)),
                produtos.Count(p => !NotaSuficiente(p)));
        }

        // Termos natalinos comparados no início de palavra, sem acento e sem diferenciar maiúsculas (pega plurais: "guirlandas", "natalinos")
        private static readonly string[] TermosNatal =
        [
            "natal", "natalino", "natalina", "pisca pisca", "bolinha de natal", "arvore de natal", "papai noel", "guirlanda", "enfeite natalino"
        ];

        private static bool EhNatal(string? nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                return false;

            var normalizado = " " + string.Join(' ', SimilaridadeNomes.Normalizar(nome).Split(' ', StringSplitOptions.RemoveEmptyEntries));
            return TermosNatal.Any(t => normalizado.Contains(" " + t, StringComparison.Ordinal));
        }

        private bool PrecoDentroDaFaixa(ProdutoShopee p) => p.Preco >= _regras.PrecoMin && p.Preco <= _regras.PrecoMax;

        private bool ComissaoSuficiente(ProdutoShopee p) => p.Comissao >= _regras.ComissaoMin;

        private bool VendasSuficientes(ProdutoShopee p) => p.Vendas >= _regras.VendasMin;

        private bool NotaSuficiente(ProdutoShopee p) => p.Avaliacao >= _regras.NotaMin;
    }
}
