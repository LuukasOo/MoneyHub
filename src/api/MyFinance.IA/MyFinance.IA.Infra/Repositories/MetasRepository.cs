using Microsoft.EntityFrameworkCore;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Entidades;
using MyFinance.IA.Domain.Exceptions;
using MyFinance.IA.Domain.Interfaces.Metas;
using MyFinance.IA.Infra.Data.Context;

namespace MyFinance.IA.Infra.Repositories
{
    /// <summary>
    /// Os métodos de escrita só registram a alteração no contexto.
    /// Quem grava no banco é o IUnitOfWork.CommitAsync.
    /// </summary>
    public class MetasRepository : IMetasRepository
    {
        private const string MensagemNaoEncontrada = "Meta não encontrada.";

        private readonly MyFinanceDbContext _context;

        private DbSet<Meta> Metas => _context.Metas;

        public MetasRepository(MyFinanceDbContext context)
        {
            _context = context;
        }

        public async Task<Result<Meta>> AdicionarAsync(Meta meta, CancellationToken cancellationToken = default)
        {
            if (meta is null)
                return Result.Fail<Meta>("A meta é obrigatória.", ErrorType.Validation);

            try
            {
                await Metas.AddAsync(meta, cancellationToken);

                return Result.Ok(meta);
            }
            catch (Exception)
            {
                return Result.Fail<Meta>("Erro ao adicionar a meta.", ErrorType.Database);
            }
        }

        public Task<Result<Meta>> AtualizarAsync(Meta meta, CancellationToken cancellationToken = default)
        {
            if (meta is null)
                return Task.FromResult(Result.Fail<Meta>("A meta é obrigatória.", ErrorType.Validation));

            try
            {
                // Se a entidade já estiver rastreada (obtida por ObterPorIdAsync), o EF só marca o que mudou
                Metas.Update(meta);

                return Task.FromResult(Result.Ok(meta));
            }
            catch (Exception)
            {
                return Task.FromResult(Result.Fail<Meta>("Erro ao atualizar a meta.", ErrorType.Database));
            }
        }

        public async Task<Result<Meta>> RemoverAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var meta = await Metas.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

                if (meta is null)
                    return Result.Fail<Meta>(MensagemNaoEncontrada, ErrorType.NotFound);

                Metas.Remove(meta);

                return Result.Ok(meta);
            }
            catch (Exception)
            {
                return Result.Fail<Meta>("Erro ao remover a meta.", ErrorType.Database);
            }
        }

        public async Task<Result<Meta>> AportarAsync(Guid id, decimal valor, CancellationToken cancellationToken = default)
        {
            try
            {
                var meta = await Metas.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

                if (meta is null)
                    return Result.Fail<Meta>(MensagemNaoEncontrada, ErrorType.NotFound);

                // A regra (valor maior que zero) fica na entidade
                meta.AdicionarAporte(valor);

                return Result.Ok(meta);
            }
            catch (DomainException ex)
            {
                return Result.Fail<Meta>(ex.Message, ErrorType.Business);
            }
            catch (Exception)
            {
                return Result.Fail<Meta>("Erro ao registrar o aporte na meta.", ErrorType.Database);
            }
        }

        public async Task<Result<Meta>> RetirarAsync(Guid id, decimal valor, CancellationToken cancellationToken = default)
        {
            try
            {
                var meta = await Metas.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

                if (meta is null)
                    return Result.Fail<Meta>(MensagemNaoEncontrada, ErrorType.NotFound);

                // A regra (valor maior que zero e até o saldo da meta) fica na entidade
                meta.RetirarValor(valor);

                return Result.Ok(meta);
            }
            catch (DomainException ex)
            {
                return Result.Fail<Meta>(ex.Message, ErrorType.Business);
            }
            catch (Exception)
            {
                return Result.Fail<Meta>("Erro ao registrar a retirada da meta.", ErrorType.Database);
            }
        }

        public async Task<Result<IEnumerable<Meta>>> ObterPorNomeAsync(Guid usuarioId, string nome, CancellationToken cancellationToken = default)
        {
            if (usuarioId == Guid.Empty)
                return Result.Fail<IEnumerable<Meta>>("O usuário é obrigatório.", ErrorType.Validation);

            if (string.IsNullOrWhiteSpace(nome))
                return Result.Fail<IEnumerable<Meta>>("O nome para a busca é obrigatório.", ErrorType.Validation);

            try
            {
                // Escapa os curingas do LIKE para buscar o texto digitado de forma literal
                var termo = nome.Trim()
                    .Replace("\\", "\\\\")
                    .Replace("%", "\\%")
                    .Replace("_", "\\_");

                var metas = await Metas
                    .AsNoTracking()
                    .Where(m => m.UsuarioId == usuarioId && EF.Functions.Like(m.Nome, $"%{termo}%", "\\"))
                    .OrderBy(m => m.Nome)
                    .ToListAsync(cancellationToken);

                if (metas.Count == 0)
                    return Result.Fail<IEnumerable<Meta>>("Nenhuma meta encontrada com o nome informado.", ErrorType.NotFound);

                return Result.Ok<IEnumerable<Meta>>(metas);
            }
            catch (Exception)
            {
                return Result.Fail<IEnumerable<Meta>>("Erro ao buscar as metas por nome.", ErrorType.Database);
            }
        }

        public async Task<Result<Meta>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                // Rastreada de propósito: o caso de uso pode alterar a entidade e chamar o CommitAsync
                var meta = await Metas.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

                if (meta is null)
                    return Result.Fail<Meta>(MensagemNaoEncontrada, ErrorType.NotFound);

                return Result.Ok(meta);
            }
            catch (Exception)
            {
                return Result.Fail<Meta>("Erro ao obter a meta.", ErrorType.Database);
            }
        }

        public async Task<Result<IEnumerable<Meta>>> ObterPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default)
        {
            if (usuarioId == Guid.Empty)
                return Result.Fail<IEnumerable<Meta>>("O usuário é obrigatório.", ErrorType.Validation);

            try
            {
                var metas = await Metas
                    .AsNoTracking()
                    .Where(m => m.UsuarioId == usuarioId)
                    .OrderBy(m => m.Nome)
                    .ToListAsync(cancellationToken);

                if (metas.Count == 0)
                    return Result.Fail<IEnumerable<Meta>>("Nenhuma meta encontrada.", ErrorType.NotFound);

                return Result.Ok<IEnumerable<Meta>>(metas);
            }
            catch (Exception)
            {
                return Result.Fail<IEnumerable<Meta>>("Erro ao listar as metas.", ErrorType.Database);
            }
        }
    }
}
