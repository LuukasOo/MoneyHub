using MyFinance.IA.Application.DTOs.MetaDTO;
using MyFinance.IA.Common.Common;

namespace MyFinance.IA.Application.UseCases.Interfaces
{
    public interface ICriarMetaUseCase
    {
        Task<Result<MetaResponse>> ExecutarAsync(CriarMetaRequest request, CancellationToken cancellationToken = default);
    }
}
