using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyFinance.IA.Application.Interfaces;
using MyFinance.IA.Application.Services;
using MyFinance.IA.Application.UseCases.Interfaces;
using MyFinance.IA.Domain.Interfaces;
using MyFinance.IA.Domain.Interfaces.Categorias;
using MyFinance.IA.Domain.Interfaces.Carteiras;
using MyFinance.IA.Domain.Interfaces.Metas;
using MyFinance.IA.Infra.Repositories;
using MyFinance.IA.Infra.Data;
using MyFinance.IA.Infra.Data.Context;
using MyFinance.IA.Infra.Data.Resiliencia;
using MyFinance.IA.Application.UseCases.CategoriaUseCases;
using MyFinance.IA.Application.UseCases.MetaUseCases;
using MyFinance.IA.Application.UseCases.CarteiraUseCases;

namespace MyFinance.IA.IoC
{
    public static class DependencyInjection
    {
        /// <summary>
        /// Registra o banco SQLite, Unit of Work, repositórios e casos de uso.
        /// </summary>
        /// <param name="connectionString">Ex.: "Data Source=myfinance.db"</param>
        public static IServiceCollection AddMyFinance(this IServiceCollection services, string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            services.AddDbContext<MyFinanceDbContext>(options => options.UseSqlite(connectionString, sqlite =>
            {
                sqlite.CommandTimeout(30);
                sqlite.ExecutionStrategy(dependencies => new SqliteRetryingExecutionStrategy(dependencies));
            }));
            services.AddScoped<IUnitOfWork, UnitOfWork>();


            // Repositórios
            services.AddScoped<ICategoriasRepository, CategoriasRepository>();
            services.AddScoped<IMetasRepository, MetasRepository>();
            services.AddScoped<ICarteirasRepository, CarteirasRepository>();

            // Casos de uso
            services.AddScoped<ICriarCategoriaUseCase, CriarCategoriaUseCase>();
            services.AddScoped<IAtualizarCategoriaUseCase, AtualizarCategoriaUseCase>();
            services.AddScoped<IAtivarCategoriaUseCase, AtivarCategoriaUseCase>();
            services.AddScoped<IInativarCategoriaUseCase, InativarCategoriaUseCase>();
            services.AddScoped<IGarantirCategoriasPadraoUseCase, GarantirCategoriasPadraoUseCase>();

            // Consultas (somente leitura, sem regra de negócio)
            services.AddScoped<ICategoriaQueryService, CategoriaQueryService>();

            // Metas
            services.AddScoped<ICriarMetaUseCase, CriarMetaUseCase>();
            services.AddScoped<IAtualizarMetaUseCase, AtualizarMetaUseCase>();
            services.AddScoped<IAdicionarValorMetaUseCase, AdicionarValorMetaUseCase>();
            services.AddScoped<IExcluirMetaUseCase, ExcluirMetaUseCase>();
            services.AddScoped<IMetaQueryService, MetaQueryService>();

            // Carteiras
            services.AddScoped<ICriarCarteiraUseCase, CriarCarteiraUseCase>();
            services.AddScoped<IAtualizarCarteiraUseCase, AtualizarCarteiraUseCase>();
            services.AddScoped<IAtivarCarteiraUseCase, AtivarCarteiraUseCase>();
            services.AddScoped<IInativarCarteiraUseCase, InativarCarteiraUseCase>();
            services.AddScoped<ICarteiraQueryService, CarteiraQueryService>();

            return services;
        }
    }
}
