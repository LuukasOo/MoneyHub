namespace MoneyHub.IA.Domain.Ofertas
{
    public enum StatusOferta
    {
        Aguardando = 1,
        Enviado = 2
    }

    public sealed record OfertaSalva(
        string ItemId,
        string? Nome,
        decimal? Preco,
        int? DescontoPercentual,
        string? UrlImagem,
        string? LinkAfiliado,
        StatusOferta Status,
        DateTimeOffset CriadaEm,
        DateTimeOffset? EnviadoEm = null,
        int? CategoriaId = null);
}
