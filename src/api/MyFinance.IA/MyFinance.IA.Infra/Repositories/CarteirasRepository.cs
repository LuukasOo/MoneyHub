using Microsoft.EntityFrameworkCore;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Entidades;
using MyFinance.IA.Domain.Exceptions;
using MyFinance.IA.Domain.Interfaces.Carteiras;
using MyFinance.IA.Infra.Data.Context;

namespace MyFinance.IA.Infra.Repositories
{
    /// <summary>
    /// Os métodos de escrita só registram a alteração no contexto.
    /// Quem grava no banco é o IUnitOfWork.CommitAsync.
    /// </summary>
    public class CarteirasRepository : ICarteirasRepository
    {
        private const string MensagemNaoEncontrada = "Carteira não encontrada.";
        private const string MensagemUsuarioObrigatorio = "O usuário é obrigatório.";

        private readonly MyFinanceDbContext _context;

        public CarteirasRepository(MyFinanceDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------------------------
        // Handler: operações de escrita
        // ------------------------------------------------------------------

        public async Task<Result<Carteira>> AdicionarAsync(Carteira carteira, CancellationToken cancellationToken = default)
        {
            if (carteira is null)
                return Result.Fail<Carteira>("A carteira é obrigatória.", ErrorType.Validation);

            try
            {
                await _context.Carteiras.AddAsync(carteira, cancellationToken);

                return Result.Ok(carteira);
            }
            catch (Exception)
            {
                return Result.Fail<Carteira>("Erro ao adicionar a carteira.", ErrorType.Database);
            }
        }

        public Task<Result<Carteira>> AtualizarAsync(Carteira carteira, CancellationToken cancellationToken = default)
        {
            if (carteira is null)
                return Task.FromResult(Result.Fail<Carteira>("A carteira é obrigatória.", ErrorType.Validation));

            try
            {
                // Se a entidade já estiver rastreada (obtida por ObterPorIdAsync), o EF só marca o que mudou
                _context.Carteiras.Update(carteira);

                return Task.FromResult(Result.Ok(carteira));
            }
            catch (Exception)
            {
                return Task.FromResult(Result.Fail<Carteira>("Erro ao atualizar a carteira.", ErrorType.Database));
            }
        }

        public async Task<Result<Carteira>> AtivarAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var carteira = await _context.Carteiras.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

                if (carteira is null)
                    return Result.Fail<Carteira>(MensagemNaoEncontrada, ErrorType.NotFound);

                // A regra (já ativa) fica na entidade
                carteira.Ativar();

                return Result.Ok(carteira);
            }
            catch (DomainException ex)
            {
                return Result.Fail<Carteira>(ex.Message, ErrorType.Business);
            }
            catch (Exception)
            {
                return Result.Fail<Carteira>("Erro ao ativar a carteira.", ErrorType.Database);
            }
        }

        public async Task<Result<Carteira>> InativarAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var carteira = await _context.Carteiras.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

                if (carteira is null)
                    return Result.Fail<Carteira>(MensagemNaoEncontrada, ErrorType.NotFound);

                // A regra (já inativa) fica na entidade
                carteira.Inativar();

                return Result.Ok(carteira);
            }
            catch (DomainException ex)
            {
                return Result.Fail<Carteira>(ex.Message, ErrorType.Business);
            }
            catch (Exception)
            {
                return Result.Fail<Carteira>("Erro ao inativar a carteira.", ErrorType.Database);
            }
        }

        // ------------------------------------------------------------------
        // Query: consultas
        // ------------------------------------------------------------------

        public async Task<Result<Carteira>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                // Rastreada de propósito: o caso de uso pode alterar a entidade e chamar o CommitAsync
                var carteira = await _context.Carteiras.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

                if (carteira is null)
                    return Result.Fail<Carteira>(MensagemNaoEncontrada, ErrorType.NotFound);

                return Result.Ok(carteira);
            }
            catch (Exception)
            {
                return Result.Fail<Carteira>("Erro ao obter a carteira.", ErrorType.Database);
            }
        }

        public async Task<Result<IEnumerable<Carteira>>> ObterPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default)
        {
            if (usuarioId == Guid.Empty)
                return Result.Fail<IEnumerable<Carteira>>(MensagemUsuarioObrigatorio, ErrorType.Validation);

            try
            {
                var carteiras = await _context.Carteiras
                    .AsNoTracking()
                    .Where(c => c.UsuarioId == usuarioId)
                    .OrderBy(c => c.Nome)
                    .ToListAsync(cancellationToken);

                if (carteiras.Count == 0)
                    return Result.Fail<IEnumerable<Carteira>>("Nenhuma carteira encontrada.", ErrorType.NotFound);

                return Result.Ok<IEnumerable<Carteira>>(carteiras);
            }
            catch (Exception)
            {
                return Result.Fail<IEnumerable<Carteira>>("Erro ao listar as carteiras.", ErrorType.Database);
            }
        }

        public async Task<Result<IEnumerable<Carteira>>> ObterAtivasPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default)
        {
            if (usuarioId == Guid.Empty)
                return Result.Fail<IEnumerable<Carteira>>(MensagemUsuarioObrigatorio, ErrorType.Validation);

            try
            {
                var carteiras = await _context.Carteiras
                    .AsNoTracking()
                    .Where(c => c.UsuarioId == usuarioId && c.Ativo)
                    .OrderBy(c => c.Nome)
                    .ToListAsync(cancellationToken);

                if (carteiras.Count == 0)
                    return Result.Fail<IEnumerable<Carteira>>("Nenhuma carteira ativa encontrada.", ErrorType.NotFound);

                return Result.Ok<IEnumerable<Carteira>>(carteiras);
            }
            catch (Exception)
            {
                return Result.Fail<IEnumerable<Carteira>>("Erro ao listar as carteiras ativas.", ErrorType.Database);
            }
        }

        public async Task<Result<int>> ObterQuantidadePorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default)
        {
            if (usuarioId == Guid.Empty)
                return Result.Fail<int>(MensagemUsuarioObrigatorio, ErrorType.Validation);

            try
            {
                var quantidade = await _context.Carteiras.CountAsync(c => c.UsuarioId == usuarioId, cancellationToken);

                return Result.Ok(quantidade);
            }
            catch (Exception)
            {
                return Result.Fail<int>("Erro ao contar as carteiras.", ErrorType.Database);
            }
        }

        public async Task<Result<int>> ObterQuantidadeAtivasPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default)
        {
            if (usuarioId == Guid.Empty)
                return Result.Fail<int>(MensagemUsuarioObrigatorio, ErrorType.Validation);

            try
            {
                var quantidade = await _context.Carteiras.CountAsync(c => c.UsuarioId == usuarioId && c.Ativo, cancellationToken);

                return Result.Ok(quantidade);
            }
            catch (Exception)
            {
                return Result.Fail<int>("Erro ao contar as carteiras ativas.", ErrorType.Database);
            }
        }
    }
}
