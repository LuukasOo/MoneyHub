namespace MoneyHub.IA.Domain.Interfaces.Ofertas
{
    public interface IPaginacaoShopeeRepository
    {
        /// <summary>Última página do catálogo consultada com sucesso. 0 se não houver registro.</summary>
        Task<int> ObterUltimaPaginaAsync(CancellationToken ct);

        /// <summary>Grava a última página consultada (0 recomeça o ciclo).</summary>
        Task GravarUltimaPaginaAsync(int pagina, CancellationToken ct);
    }
}
