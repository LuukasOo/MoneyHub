namespace MoneyHub.IA.Domain.Ofertas
{
    /// <summary>Resultado de uma execução da busca de ofertas com meta diária.</summary>
    public sealed record ResumoBuscaOfertas(
        int MetaOfertasDia,
        int GravadasHojeAntes,
        int PaginasConsultadas,
        int GravadasNestaExecucao,
        int GravadasHojeDepois,
        bool MetaAtingida);
}
