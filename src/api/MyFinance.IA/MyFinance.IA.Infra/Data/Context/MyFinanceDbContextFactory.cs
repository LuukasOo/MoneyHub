using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MyFinance.IA.Infra.Data.Context
{
    /// <summary>
    /// Usado só pelo "dotnet ef" para gerar migrations.
    /// Em execução, a connection string vem do appsettings da API.
    /// </summary>
    public class MyFinanceDbContextFactory : IDesignTimeDbContextFactory<MyFinanceDbContext>
    {
        public MyFinanceDbContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<MyFinanceDbContext>()
                .UseSqlite("Data Source=myfinance.db")
                .Options;

            return new MyFinanceDbContext(options);
        }
    }
}
