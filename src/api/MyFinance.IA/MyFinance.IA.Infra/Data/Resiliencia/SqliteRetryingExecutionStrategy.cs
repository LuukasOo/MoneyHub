using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore.Storage;

namespace MyFinance.IA.Infra.Data.Resiliencia
{
    /// <summary>
    /// Repete a operação quando o SQLite retorna erros transitórios (banco ocupado/bloqueado).
    /// Usa backoff exponencial do EF Core.
    /// </summary>
    public class SqliteRetryingExecutionStrategy(
        ExecutionStrategyDependencies dependencies,
        int maxRetryCount = SqliteRetryingExecutionStrategy.DefaultMaxRetryCount,
        TimeSpan? maxRetryDelay = null)
        : ExecutionStrategy(dependencies, maxRetryCount, maxRetryDelay ?? TimeSpan.FromSeconds(5))
    {
        public const int DefaultMaxRetryCount = 3;

        private const int SqliteBusy = 5;
        private const int SqliteLocked = 6;

        protected override bool ShouldRetryOn(Exception exception)
            => exception is SqliteException { SqliteErrorCode: SqliteBusy or SqliteLocked }
               || exception.InnerException is SqliteException { SqliteErrorCode: SqliteBusy or SqliteLocked };
    }
}
