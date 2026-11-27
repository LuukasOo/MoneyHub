namespace MyFinance.IA.Application.DTOs.MetaDTO
{
    /// <summary>
    /// Dados do card de meta. Percentual, Faltam, MesesRestantes e ValorMensalNecessario
    /// são calculados a cada leitura e nunca gravados.
    /// </summary>
    public sealed record MetaResponse(
        Guid Id,
        string Nome,
        string? Descricao,
        string Icone,
        decimal ValorAtual,
        decimal ValorAlvo,
        DateOnly? Prazo,
        decimal Percentual,
        decimal Faltam,
        int? MesesRestantes,
        decimal? ValorMensalNecessario);
}
