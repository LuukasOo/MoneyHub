using MyFinance.IA.Domain.Enums;

namespace MyFinance.IA.Application.DTOs.CategoriaDTO
{
    public sealed record CriarCategoriaRequest(
        string Nome,
        string? Descricao,
        TipoCategoria Tipo,
        string Cor,
        decimal? LimiteMensal,
        bool Ativo);

    public sealed record CategoriaResponse(
        Guid Id,
        string Nome,
        string? Descricao,
        TipoCategoria Tipo,
        string Cor,
        decimal? LimiteMensal,
        bool Ativo,
        bool EhPadrao);

}