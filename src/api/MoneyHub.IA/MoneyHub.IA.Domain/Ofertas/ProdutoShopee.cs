using System.Text.Json.Serialization;

namespace MoneyHub.IA.Domain.Ofertas
{
    /// <summary>
    /// Produto como retornado pela API de Afiliados da Shopee (nomes dos campos do GraphQL).
    /// </summary>
    public record ProdutoShopee(
        [property: JsonPropertyName("itemId")] string ItemId,
        [property: JsonPropertyName("productName")] string? Nome,
        [property: JsonPropertyName("price")] decimal? Preco,
        [property: JsonPropertyName("priceDiscountRate")] int? DescontoPercentual,
        [property: JsonPropertyName("ratingStar")] decimal? Avaliacao,
        [property: JsonPropertyName("sales")] long? Vendas,
        [property: JsonPropertyName("shopName")] string? Loja,
        [property: JsonPropertyName("commissionRate")] decimal? TaxaComissao,
        [property: JsonPropertyName("commission")] decimal? Comissao,
        [property: JsonPropertyName("imageUrl")] string? UrlImagem,
        [property: JsonPropertyName("offerLink")] string? LinkAfiliado,
        [property: JsonPropertyName("productCatIds")] IReadOnlyList<int> CategoriaIds);
}
