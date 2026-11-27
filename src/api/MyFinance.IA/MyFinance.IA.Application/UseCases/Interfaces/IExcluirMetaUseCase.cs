using MyFinance.IA.Common.Common;

namespace MyFinance.IA.Application.UseCases.Interfaces
{
    public interface IExcluirMetaUseCase
    {
        Task<Result> ExecutarAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
