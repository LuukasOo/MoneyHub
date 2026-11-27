using MyFinance.IA.Application.DTOs.CarteiraDTO;
using MyFinance.IA.Common.Common;

namespace MyFinance.IA.Application.Interfaces
{
    public interface ICarteiraQueryService
    {
        /// <summary>
        /// Carteiras do usuário atual. Por padrão só as ativas (cards); com incluirInativas, todas.
        /// </summary>
        Task<Result<IEnumerable<CarteiraResponse>>> ObterCarteirasDoUsuarioAsync(bool incluirInativas, CancellationToken cancellationToken = default);

        /// <summary>
        /// Carteira do usuário atual. Carteira de outro usuário retorna NotFound.
        /// </summary>
        Task<Result<CarteiraResponse>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Saldo total das carteiras ativas do usuário atual. Sem carteiras, retorna tudo zerado.
        /// </summary>
        Task<Result<ResumoCarteirasResponse>> ObterResumoAsync(CancellationToken cancellationToken = default);
    }
}
