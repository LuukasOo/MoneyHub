using MyFinance.IA.Application.DTOs.CategoriaDTO;
using MyFinance.IA.Common.Common;

namespace MyFinance.IA.Application.UseCases.Interfaces
{
    public interface ICriarCategoriaUseCase
    {
        Task<Result<CategoriaResponse>> ExecutarAsync(CriarCategoriaRequest request, CancellationToken cancellationToken = default);
    }
}
