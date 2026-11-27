using MyFinance.IA.Domain.Enums;

namespace MyFinance.IA.Application.DTOs.CarteiraDTO
{
    /// <summary>
    /// O usuário não vem no corpo: é sempre o usuário atual (IUsuarioAtual).
    /// Dinheiro: só Nome e SaldoInicial. Conta corrente: também Instituicao (obrigatória), Agencia e NumeroConta.
    /// </summary>
    public sealed record CriarCarteiraRequest(
        string Nome,
        TipoCarteira Tipo,
        string? Instituicao,
        string? Agencia,
        string? NumeroConta,
        // Único momento em que o saldo é informado manualmente
        decimal? SaldoInicial);

    /// <summary>
    /// O Id vem da rota. Tipo e saldo não mudam aqui: o tipo é fixo e o saldo só muda por transações.
    /// </summary>
    public sealed record AtualizarCarteiraRequest(
        string Nome,
        string? Instituicao,
        string? Agencia,
        string? NumeroConta);
}
