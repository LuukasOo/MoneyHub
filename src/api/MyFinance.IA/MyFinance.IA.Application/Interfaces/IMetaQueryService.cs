using MyFinance.IA.Application.DTOs.MetaDTO;
using MyFinance.IA.Common.Common;

namespace MyFinance.IA.Application.Interfaces
{
    public interface IMetaQueryService
    {
        /// <summary>
        /// Metas do usuário atual.
        /// </summary>
        Task<Result<IEnumerable<MetaResponse>>> ObterMetasDoUsuarioAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Meta do usuário atual. Meta de outro usuário retorna NotFound.
        /// </summary>
        Task<Result<MetaResponse>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Totais das metas do usuário atual. Sem metas, retorna tudo zerado.
        /// </summary>
        Task<Result<ResumoMetasResponse>> ObterResumoAsync(CancellationToken cancellationToken = default);
    }
}
