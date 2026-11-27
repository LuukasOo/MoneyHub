using MyFinance.IA.Application.DTOs.CategoriaDTO;
using MyFinance.IA.Common.Common;

namespace MyFinance.IA.Application.UseCases.Interfaces
{
    public interface IAtualizarCategoriaUseCase
    {
        Task<Result<CategoriaResponse>> ExecutarAsync(Guid id, AtualizarCategoriaRequest request, CancellationToken cancellationToken = default);
    }
}
