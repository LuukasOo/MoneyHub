using MyFinance.IA.Application.DTOs.MetaDTO;
using MyFinance.IA.Common.Common;

namespace MyFinance.IA.Application.UseCases.Interfaces
{
    public interface IAdicionarValorMetaUseCase
    {
        Task<Result<MetaResponse>> ExecutarAsync(Guid id, AdicionarValorMetaRequest request, CancellationToken cancellationToken = default);
    }
}
