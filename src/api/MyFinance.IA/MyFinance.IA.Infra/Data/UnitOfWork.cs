using MyFinance.IA.Domain.Interfaces;
using MyFinance.IA.Infra.Data.Context;

namespace MyFinance.IA.Infra.Data
{
    public class UnitOfWork(MyFinanceDbContext context) : IUnitOfWork
    {
        public async Task<bool> CommitAsync(CancellationToken cancellationToken = default) => await context.SaveChangesAsync(cancellationToken) > 0;
    }
}
