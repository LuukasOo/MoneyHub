using MyFinance.IA.Domain.Enums;

namespace MyFinance.IA.Application.DTOs.CarteiraDTO
{
    /// <summary>
    /// Dados do card de carteira.
    /// Participacao é o percentual do saldo desta carteira no total das carteiras ativas do usuário,
    /// calculado a cada leitura e nunca gravado.
    /// </summary>
    public sealed record CarteiraResponse(
        Guid Id,
        string Nome,
        TipoCarteira Tipo,
        string? Instituicao,
        string? Agencia,
        string? NumeroConta,
        decimal Saldo,
        decimal Participacao,
        bool Ativo);

    /// <summary>
    /// Card "Saldo em contas": soma dos saldos das carteiras ativas do usuário (negativos incluídos).
    /// </summary>
    public sealed record ResumoCarteirasResponse(
        decimal SaldoTotal,
        int QuantidadeCarteiras);
}
