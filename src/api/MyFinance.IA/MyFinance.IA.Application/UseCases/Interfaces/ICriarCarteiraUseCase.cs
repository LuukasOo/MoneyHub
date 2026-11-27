using MyFinance.IA.Application.DTOs.CarteiraDTO;
using MyFinance.IA.Common.Common;

namespace MyFinance.IA.Application.UseCases.Interfaces
{
    public interface ICriarCarteiraUseCase
    {
        Task<Result<CarteiraResponse>> ExecutarAsync(CriarCarteiraRequest request, CancellationToken cancellationToken = default);
    }
}
