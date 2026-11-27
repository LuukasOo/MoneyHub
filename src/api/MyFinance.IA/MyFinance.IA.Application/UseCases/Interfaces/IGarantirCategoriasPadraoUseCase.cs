using MyFinance.IA.Application.DTOs.CategoriaDTO;
using MyFinance.IA.Common.Common;

namespace MyFinance.IA.Application.UseCases.Interfaces
{
    public interface IGarantirCategoriasPadraoUseCase
    {
        /// <summary>
        /// Cria as categorias padrão que ainda não existem e retorna as duas (despesa e receita).
        /// Pode ser chamado várias vezes: nunca cria duplicadas.
        /// </summary>
        Task<Result<IEnumerable<CategoriaResponse>>> ExecutarAsync(CancellationToken cancellationToken = default);
    }
}
