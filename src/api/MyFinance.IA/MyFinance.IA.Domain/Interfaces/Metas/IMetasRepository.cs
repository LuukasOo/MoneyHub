using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Entidades;

namespace MyFinance.IA.Domain.Interfaces.Metas
{
    public interface IMetasRepository
    {
        //Handle the CRUD operations for the Meta entity
        Task<Result<Meta>> AdicionarAsync(Meta meta, CancellationToken cancellationToken = default);
        Task<Result<Meta>> AtualizarAsync(Meta meta, CancellationToken cancellationToken = default);
        Task<Result<Meta>> RemoverAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<Meta>> AportarAsync(Guid id, decimal valor, CancellationToken cancellationToken = default);
        Task<Result<Meta>> RetirarAsync(Guid id, decimal valor, CancellationToken cancellationToken = default);


        //Query operations for the Meta entity
        Task<Result<Meta>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<Meta>>> ObterPorNomeAsync(Guid usuarioId, string nome, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<Meta>>> ObterPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    }
}
