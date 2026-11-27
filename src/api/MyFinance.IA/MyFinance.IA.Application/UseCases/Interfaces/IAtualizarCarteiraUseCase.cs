using MyFinance.IA.Application.DTOs.CarteiraDTO;
using MyFinance.IA.Common.Common;

namespace MyFinance.IA.Application.UseCases.Interfaces
{
    public interface IAtualizarCarteiraUseCase
    {
        Task<Result<CarteiraResponse>> ExecutarAsync(Guid id, AtualizarCarteiraRequest request, CancellationToken cancellationToken = default);
    }
}
