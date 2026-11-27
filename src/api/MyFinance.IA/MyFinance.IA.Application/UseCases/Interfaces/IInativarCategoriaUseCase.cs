using MyFinance.IA.Application.DTOs.CategoriaDTO;
using MyFinance.IA.Common.Common;

namespace MyFinance.IA.Application.UseCases.Interfaces
{
    public interface IInativarCategoriaUseCase
    {
        Task<Result<CategoriaResponse>> ExecutarAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
