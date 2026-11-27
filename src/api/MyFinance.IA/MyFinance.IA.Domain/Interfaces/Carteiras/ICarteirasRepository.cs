using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Entidades;

namespace MyFinance.IA.Domain.Interfaces.Carteiras
{
    /// <summary>
    /// Os métodos de escrita só registram a alteração no contexto.
    /// Quem grava no banco é o IUnitOfWork.CommitAsync.
    /// </summary>
    public interface ICarteirasRepository
    {
        // ------------------------------------------------------------------
        // Handler: operações de escrita
        // ------------------------------------------------------------------

        Task<Result<Carteira>> AdicionarAsync(Carteira carteira, CancellationToken cancellationToken = default);

        /// <summary>
        /// Também usado pelas transações, depois de Creditar ou Debitar na entidade.
        /// </summary>
        Task<Result<Carteira>> AtualizarAsync(Carteira carteira, CancellationToken cancellationToken = default);

        /// <summary>
        /// Chama carteira.Ativar(). A validação do limite do plano fica no caso de uso.
        /// </summary>
        Task<Result<Carteira>> AtivarAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Chama carteira.Inativar().
        /// </summary>
        Task<Result<Carteira>> InativarAsync(Guid id, CancellationToken cancellationToken = default);

        // ------------------------------------------------------------------
        // Query: consultas
        // ------------------------------------------------------------------

        /// <summary>
        /// Busca pelo id sem filtrar usuário. O caso de uso deve conferir carteira.PertenceAo(usuarioId).
        /// Retorna a entidade rastreada, para o caso de uso poder alterá-la.
        /// </summary>
        Task<Result<Carteira>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Todas as carteiras do usuário, ativas e inativas.
        /// </summary>
        Task<Result<IEnumerable<Carteira>>> ObterPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Só as carteiras ativas do usuário (cards e resumo de saldo).
        /// </summary>
        Task<Result<IEnumerable<Carteira>>> ObterAtivasPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Quantidade de carteiras do usuário, incluindo inativas. Usada no limite do plano ao cadastrar.
        /// </summary>
        Task<Result<int>> ObterQuantidadePorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Quantidade de carteiras ativas do usuário. Usada no limite do plano ao reativar.
        /// </summary>
        Task<Result<int>> ObterQuantidadeAtivasPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    }
}
