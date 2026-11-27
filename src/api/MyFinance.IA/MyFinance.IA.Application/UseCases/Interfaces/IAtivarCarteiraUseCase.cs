using MyFinance.IA.Application.DTOs.CarteiraDTO;
using MyFinance.IA.Common.Common;

namespace MyFinance.IA.Application.UseCases.Interfaces
{
    public interface IAtivarCarteiraUseCase
    {
        Task<Result<CarteiraResponse>> ExecutarAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
