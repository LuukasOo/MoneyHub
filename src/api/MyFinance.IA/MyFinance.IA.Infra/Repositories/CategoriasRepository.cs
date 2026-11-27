using Microsoft.EntityFrameworkCore;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Entidades;
using MyFinance.IA.Domain.Enums;
using MyFinance.IA.Domain.Exceptions;
using MyFinance.IA.Domain.Interfaces.Categorias;
using MyFinance.IA.Infra.Data.Context;

namespace MyFinance.IA.Infra.Repositories
{
    /// <summary>
    /// Os métodos de escrita só registram a alteração no contexto.
    /// Quem grava no banco é o IUnitOfWork.CommitAsync.
    /// </summary>
    public class CategoriasRepository : ICategoriasRepository
    {
        private const string MensagemNaoEncontrada = "Categoria não encontrada.";

        private readonly MyFinanceDbContext _context;

        public CategoriasRepository(MyFinanceDbContext context)
        {
            _context = context;
        }

        public async Task<Result<Categoria>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                // Rastreada de propósito: o handler pode alterar a entidade e chamar o CommitAsync
                var categoria = await _context.Categorias.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

                if(categoria is null)
                    return Result.Fail<Categoria>(MensagemNaoEncontrada, ErrorType.NotFound);

                return Result.Ok(categoria);
            }
            catch (Exception) 
            {
                return Result.Fail<Categoria>("Erro ao obter a categoria.", ErrorType.Database);
            }
        }

        public async Task<Result<IEnumerable<Categoria>>> ObterTodosAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var categorias = await _context.Categorias
                    .AsNoTracking()
                    .OrderBy(c => c.Nome)
                    .ToListAsync(cancellationToken);

                if(categorias.Count == 0)
                    return Result.Fail<IEnumerable<Categoria>>("Nenhuma categoria encontrada.", ErrorType.NotFound);

                return Result.Ok<IEnumerable<Categoria>>(categorias);
            }
            catch (Exception)
            {
                return Result.Fail<IEnumerable<Categoria>>("Erro ao listar as categorias.", ErrorType.Database);
            }
        }

        public async Task<Result<IEnumerable<Categoria>>> ObterAtivasAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var categorias = await _context.Categorias
                    .AsNoTracking()
                    .Where(c => c.Ativo)
                    .OrderBy(c => c.Nome)
                    .ToListAsync(cancellationToken);

                if (categorias.Count == 0)
                    return Result.Fail<IEnumerable<Categoria>>("Nenhuma categoria ativa encontrada.", ErrorType.NotFound);

                return Result.Ok<IEnumerable<Categoria>>(categorias);
            }
            catch (Exception)
            {
                return Result.Fail<IEnumerable<Categoria>>("Erro ao listar as categorias ativas.", ErrorType.Database);
            }
        }

        public async Task<Result<IEnumerable<Categoria>>> ObterPorTipoAsync(TipoCategoria tipo, CancellationToken cancellationToken = default)
        {
            if (!Enum.IsDefined(tipo))
                return Result.Fail<IEnumerable<Categoria>>("O tipo da categoria é inválido.", ErrorType.Validation);

            try
            {
                var categorias = await _context.Categorias
                    .AsNoTracking()
                    .Where(c => c.Tipo == tipo)
                    .OrderBy(c => c.Nome)
                    .ToListAsync(cancellationToken);

                if(categorias.Count == 0)
                    return Result.Fail<IEnumerable<Categoria>>("Nenhuma categoria encontrada para o tipo especificado.", ErrorType.NotFound);

                return Result.Ok<IEnumerable<Categoria>>(categorias);
            }
            catch (Exception)
            {
                return Result.Fail<IEnumerable<Categoria>>("Erro ao listar as categorias por tipo.", ErrorType.Database);
            }
        }

        public async Task<Result<Categoria>> ObterPadraoPorTipoAsync(TipoCategoria tipo, CancellationToken cancellationToken = default)
        {
            if (!Enum.IsDefined(tipo))
                return Result.Fail<Categoria>("O tipo da categoria é inválido.", ErrorType.Validation);

            try
            {
                var categoria = await _context.Categorias
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.EhPadrao && c.Tipo == tipo, cancellationToken);

                if (categoria is null)
                    return Result.Fail<Categoria>("Categoria padrão não encontrada para o tipo informado.", ErrorType.NotFound);

                return Result.Ok(categoria);
            }
            catch (Exception)
            {
                return Result.Fail<Categoria>("Erro ao obter a categoria padrão.", ErrorType.Database);
            }
        }

        public async Task<Result<int>> ObterQuantidadePersonalizadasAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var quantidade = await _context.Categorias.CountAsync(c => !c.EhPadrao, cancellationToken);

                return Result.Ok(quantidade);
            }
            catch (Exception)
            {
                return Result.Fail<int>("Erro ao contar as categorias cadastradas.", ErrorType.Database);
            }
        }

        public async Task<Result<int>> ObterQuantidadePersonalizadasAtivasAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var quantidade = await _context.Categorias.CountAsync(c => !c.EhPadrao && c.Ativo, cancellationToken);

                return Result.Ok(quantidade);
            }
            catch (Exception)
            {
                return Result.Fail<int>("Erro ao contar as categorias ativas.", ErrorType.Database);
            }
        }

        public async Task<Result<Categoria>> AdicionarAsync(Categoria categoria, CancellationToken cancellationToken = default)
        {
            if (categoria is null)
                return Result.Fail<Categoria>("A categoria é obrigatória.", ErrorType.Validation);

            try
            {
                await _context.Categorias.AddAsync(categoria, cancellationToken);

                return Result.Ok(categoria);
            }
            catch (Exception)
            {
                return Result.Fail<Categoria>("Erro ao adicionar a categoria.", ErrorType.Database);
            }
        }

        public Task<Result> AtualizarAsync(Categoria categoria, CancellationToken cancellationToken = default)
        {
            if (categoria is null)
                return Task.FromResult(Result.Fail("A categoria é obrigatória.", ErrorType.Validation));

            try
            {
                // Se a entidade já estiver rastreada (obtida por ObterPorIdAsync), o EF só marca o que mudou
                _context.Categorias.Update(categoria);

                return Task.FromResult(Result.Ok());
            }
            catch (Exception)
            {
                return Task.FromResult(Result.Fail("Erro ao atualizar a categoria.", ErrorType.Database));
            }
        }

        public async Task<Result> RemoverAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var categoria = await _context.Categorias.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
                if (categoria is null)
                    return Result.Fail(MensagemNaoEncontrada, ErrorType.NotFound);

                // A regra (categoria padrão não pode ser removida) fica na entidade
                categoria.ValidarRemocao();

                _context.Categorias.Remove(categoria);

                return Result.Ok();
            }
            catch (DomainException ex)
            {
                return Result.Fail(ex.Message, ErrorType.Business);
            }
            catch (Exception)
            {
                return Result.Fail("Erro ao remover a categoria.", ErrorType.Database);
            }
        }

        public async Task<Result<bool>> Ativar(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var categoria = await _context.Categorias.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

                if (categoria is null)
                    return Result.Fail<bool>(MensagemNaoEncontrada, ErrorType.NotFound);

                categoria.Ativar();

                return Result.Ok(true);
            }
            catch (DomainException ex)
            {
                return Result.Fail<bool>(ex.Message, ErrorType.Business);
            }
            catch (Exception)
            {
                return Result.Fail<bool>("Erro ao ativar a categoria.", ErrorType.Database);
            }
        }

        public async Task<Result<bool>> Inativar(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var categoria = await _context.Categorias.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
                if (categoria is null)
                    return Result.Fail<bool>(MensagemNaoEncontrada, ErrorType.NotFound);

                categoria.Inativar();

                return Result.Ok(true);
            }
            catch (DomainException ex)
            {
                return Result.Fail<bool>(ex.Message, ErrorType.Business);
            }
            catch (Exception)
            {
                return Result.Fail<bool>("Erro ao inativar a categoria.", ErrorType.Database);
            }
        }

    }
}
