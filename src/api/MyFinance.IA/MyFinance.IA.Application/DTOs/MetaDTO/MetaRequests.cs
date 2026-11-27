namespace MyFinance.IA.Application.DTOs.MetaDTO
{
    /// <summary>
    /// O usuário não vem no corpo: é sempre o usuário atual (IUsuarioAtual).
    /// </summary>
    public sealed record CriarMetaRequest(
        string Nome,
        string? Descricao,
        decimal ValorAlvo,
        decimal? ValorGuardado,
        DateOnly Prazo,
        string NomeIcone);

    /// <summary>
    /// O Id vem da rota. O usuário dono da meta não pode ser alterado.
    /// </summary>
    public sealed record AtualizarMetaRequest(
        string Nome,
        string? Descricao,
        decimal ValorAlvo,
        decimal ValorGuardado,
        DateOnly Prazo,
        string NomeIcone);

    /// <summary>
    /// Botão "Adicionar valor" do card.
    /// </summary>
    public sealed record AdicionarValorMetaRequest(decimal Valor);
}
