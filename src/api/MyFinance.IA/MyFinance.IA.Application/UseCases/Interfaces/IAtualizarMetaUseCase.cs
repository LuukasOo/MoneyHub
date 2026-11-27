using MyFinance.IA.Application.DTOs.MetaDTO;
using MyFinance.IA.Common.Common;

namespace MyFinance.IA.Application.UseCases.Interfaces
{
    public interface IAtualizarMetaUseCase
    {
        Task<Result<MetaResponse>> ExecutarAsync(Guid id, AtualizarMetaRequest request, CancellationToken cancellationToken = default);
    }
}
