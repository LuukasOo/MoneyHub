using MyFinance.IA.Domain.Enums;

namespace MyFinance.IA.Application.DTOs.CategoriaDTO
{
    /// <summary>
    /// O Id vem da rota. Ativar/inativar não faz parte da atualização.
    /// </summary>
    public sealed record AtualizarCategoriaRequest(
        string Nome,
        string? Descricao,
        TipoCategoria Tipo,
        string Cor,
        decimal? LimiteMensal);
}
