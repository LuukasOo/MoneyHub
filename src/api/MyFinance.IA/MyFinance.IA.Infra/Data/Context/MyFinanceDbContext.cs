using Microsoft.EntityFrameworkCore;
using MyFinance.IA.Domain.Entidades;

namespace MyFinance.IA.Infra.Data.Context
{
    public class MyFinanceDbContext(DbContextOptions<MyFinanceDbContext> options) : DbContext(options)
    {
        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<Meta> Metas => Set<Meta>();
        public DbSet<Carteira> Carteiras => Set<Carteira>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyFinanceDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
