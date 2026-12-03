using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MoneyHub.IA.Domain.Common;
using MoneyHub.IA.Domain.Interfaces.Ofertas;
using MoneyHub.IA.Domain.Ofertas;

namespace MoneyHub.IA.Infra.Servicos.Shopee
{
    public sealed class ShopeeClient(
        HttpClient httpClient,
        IOptions<ShopeeOptions> options,
        IPaginacaoShopeeRepository paginacao,
        ILogger<ShopeeClient> logger) : IShopeeClient
    {
        private const string MensagemFalha = "Não foi possível obter as ofertas da Shopee. Tente novamente em instantes.";

        private readonly ShopeeOptions _opcoes = options.Value;

        public async Task<Result<IReadOnlyList<ProdutoShopee>>> BuscarProdutosAsync(int quantidade, CancellationToken ct)
        {
            var pagina = await paginacao.ObterUltimaPaginaAsync(ct) + 1;
            if (pagina > _opcoes.PaginaMaxima)
                pagina = 1;

            var query = $$"""
                { productOfferV2(page: {{pagina}}, limit: {{quantidade}}) { nodes { itemId productName price priceDiscountRate ratingStar sales shopName imageUrl offerLink commission commissionRate productCatIds } } }
                """;
            var corpo = JsonSerializer.Serialize(new { query });
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
            var assinatura = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(_opcoes.AppId + timestamp + corpo + _opcoes.PassWord)));

            using var request = new HttpRequestMessage(HttpMethod.Post, _opcoes.Url)
            {
                Content = new StringContent(corpo, Encoding.UTF8, "application/json")
            };
            request.Headers.TryAddWithoutValidation("Authorization", $"SHA256 Credential={_opcoes.AppId}, Timestamp={timestamp}, Signature={assinatura}");

            using var response = await httpClient.SendAsync(request, ct);
            var conteudo = await response.Content.ReadAsStringAsync(ct);

            var ofertas = JsonNode.Parse(conteudo)?["data"]?["productOfferV2"];
            if (ofertas?["nodes"] is not JsonArray nodes)
            {
                logger.LogError("Shopee retornou {Status}: {Conteudo}", (int)response.StatusCode, conteudo);
                return Result.Fail<IReadOnlyList<ProdutoShopee>>(MensagemFalha, ErrorType.ExternalService);
            }

            var produtos = nodes.Select(Mapear).OfType<ProdutoShopee>().ToList();

            // Fim do ciclo na página vazia (hasNextPage não é confiável) ou ao chegar em PaginaMaxima: grava 0 para recomeçar da página 1
            await paginacao.GravarUltimaPaginaAsync(nodes.Count > 0 && pagina < _opcoes.PaginaMaxima ? pagina : 0, ct);

            return Result.Ok<IReadOnlyList<ProdutoShopee>>(produtos);
        }

        private static ProdutoShopee? Mapear(JsonNode? n)
        {
            if (n is null
                || !Decimal(n["price"], out var preco)
                || !Decimal(n["commissionRate"], out var taxaComissao)
                || !Decimal(n["ratingStar"], out var nota))
                return null;

            return new ProdutoShopee(
                ItemId: n["itemId"]?.ToString() ?? string.Empty,
                Nome: n["productName"]?.ToString(),
                Preco: preco,
                DescontoPercentual: Decimal(n["priceDiscountRate"], out var desconto) ? (int)desconto : null,
                Avaliacao: nota,
                Vendas: Decimal(n["sales"], out var vendas) ? (long)vendas : null,
                Loja: n["shopName"]?.ToString(),
                TaxaComissao: taxaComissao,
                Comissao: Decimal(n["commission"], out var comissao) ? comissao : null,
                UrlImagem: n["imageUrl"]?.ToString(),
                LinkAfiliado: n["offerLink"]?.ToString(),
                CategoriaIds: n["productCatIds"] is JsonArray ids ? ids.Select(id => (int)id!).ToList() : []);
        }

        private static bool Decimal(JsonNode? valor, out decimal numero) =>
            decimal.TryParse(valor?.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture, out numero);
    }
}
