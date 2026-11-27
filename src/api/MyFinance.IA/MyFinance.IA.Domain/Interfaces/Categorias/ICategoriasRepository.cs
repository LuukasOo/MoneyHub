using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Entidades;
using MyFinance.IA.Domain.Enums;

namespace MyFinance.IA.Domain.Interfaces.Categorias
{
    public interface ICategoriasRepository
    {
        // ------------------------------------------------------------------
        // Handler: operações de escrita
        // ------------------------------------------------------------------
        Task<Result<Categoria>> AdicionarAsync(Categoria categoria, CancellationToken cancellationToken = default);
        Task<Result> AtualizarAsync(Categoria categoria, CancellationToken cancellationToken = default);
        Task<Result> RemoverAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<bool>> Inativar(Guid id, CancellationToken cancellationToken = default);
        Task<Result<bool>> Ativar(Guid id, CancellationToken cancellationToken = default);



        // ------------------------------------------------------------------
        // Query: consultas
        // ------------------------------------------------------------------
        Task<Result<Categoria?>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<Categoria>>> ObterTodosAsync(CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<Categoria>>> ObterAtivasAsync(CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<Categoria>>> ObterPorTipoAsync(TipoCategoria tipo, CancellationToken cancellationToken = default);
        Task<Result<Categoria>> ObterPadraoPorTipoAsync(TipoCategoria tipo, CancellationToken cancellationToken = default);
        Task<Result<int>> ObterQuantidadePersonalizadasAsync(CancellationToken cancellationToken = default);
        Task<Result<int>> ObterQuantidadePersonalizadasAtivasAsync(CancellationToken cancellationToken = default);
    }
}
