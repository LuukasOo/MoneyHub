namespace MoneyHub.IA.Domain.Ofertas
{
    /// <summary>Uma página do productOfferV2: os produtos e o pageInfo retornado pela Shopee.</summary>
    public sealed record PaginaShopee(
        IReadOnlyList<ProdutoShopee> Produtos,
        int Pagina,
        bool HasNextPage);
}
