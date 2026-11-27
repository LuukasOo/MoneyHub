using MyFinance.IA.Application.DTOs.CategoriaDTO;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Entidades;
using MyFinance.IA.Domain.Enums;

namespace MyFinance.IA.Application.Interfaces
{
    public interface ICategoriaQueryService
    {
        Task<Result<IEnumerable<CategoriaResponse>>> ObterTodosAsync(CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<CategoriaResponse>>> ObterAtivasAsync(CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<CategoriaResponse>>> ObterPorTipoAsync(TipoCategoria tipo, CancellationToken cancellationToken = default);
    }
}
