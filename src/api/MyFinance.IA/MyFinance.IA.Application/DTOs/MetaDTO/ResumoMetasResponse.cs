namespace MyFinance.IA.Application.DTOs.MetaDTO
{
    /// <summary>
    /// Card "Total guardado em metas".
    /// </summary>
    public sealed record ResumoMetasResponse(
        decimal TotalGuardado,
        decimal TotalPlanejado,
        int MetasAtivas,
        int MetasConcluidas,
        decimal Percentual);
}
