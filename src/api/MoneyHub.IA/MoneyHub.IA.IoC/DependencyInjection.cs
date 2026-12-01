using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Http.Resilience;
using MoneyHub.IA.Application.UseCases;
using MoneyHub.IA.Domain.Interfaces.IA;
using MoneyHub.IA.Domain.Interfaces.Mensagens;
using MoneyHub.IA.Domain.Interfaces.Ofertas;
using MoneyHub.IA.Domain.Ofertas;
using MoneyHub.IA.Infra.Persistencia.Postgres;
using Npgsql;
using MoneyHub.IA.Infra.Servicos.OpenAI;
using MoneyHub.IA.Infra.Servicos.Shopee;
using MoneyHub.IA.Infra.Servicos.Uazapi;

namespace MoneyHub.IA.IoC
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddMoneyHub(this IServiceCollection services, string connectionString)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

			services.AddSingleton(NpgsqlDataSource.Create(connectionString));
			services.AddSingleton<IOfertaSalvaRepository, OfertaSalvaRepository>();
			services.AddSingleton<IPaginacaoShopeeRepository, PaginacaoShopeeRepository>();

			// Cria tabelas e índices que ainda não existem, antes de a API começar a atender
			services.AddSingleton<PostgresInicializador>();
			services.AddHostedService(sp => sp.GetRequiredService<PostgresInicializador>());

			return services;
		}

		/// <summary>
		/// Registra o envio das ofertas salvas (seção "Ofertas"). Depende de AddMoneyHub e AddUazapi.
		/// </summary>
		public static IServiceCollection AddOfertasEnvio(this IServiceCollection services, IConfiguration configuration)
		{
			ArgumentNullException.ThrowIfNull(configuration);

			services.AddOptions<OfertasOptions>()
				.Bind(configuration.GetSection(OfertasOptions.Secao))
				.Validate(o => !string.IsNullOrWhiteSpace(o.Envio.GrupoId), $"Configuração '{OfertasOptions.Secao}:Envio:GrupoId' é obrigatória.")
				.ValidateOnStart();

			services.TryAddSingleton(TimeProvider.System);

			services.AddScoped<EnviarOfertaSalvaUseCase>();
			services.AddScoped<CadastrarOfertaManualUseCase>();
			services.AddScoped<LimparOfertasEnviadasUseCase>();

			return services;
		}

		/// <summary>
		/// Registra a integração com a API de Afiliados da Shopee (seção "ShopeeIntegration").
		/// </summary>
		public static IServiceCollection AddShopee(this IServiceCollection services, IConfiguration configuration)
		{
			ArgumentNullException.ThrowIfNull(configuration);

			services.Configure<ShopeeOptions>(configuration.GetSection(ShopeeOptions.Secao));

			services.TryAddSingleton(TimeProvider.System);

			// Retry, circuit breaker e timeout padrão
			services.AddHttpClient<IShopeeClient, ShopeeClient>()
				.AddStandardResilienceHandler();

			services.AddScoped<BuscarOfertasUseCase>();

			return services;
		}

		/// <summary>
		/// Registra a geração de texto pela OpenAI (seção "OpenAI").
		/// </summary>
		public static IServiceCollection AddOpenAI(this IServiceCollection services, IConfiguration configuration)
		{
			ArgumentNullException.ThrowIfNull(configuration);

			services.Configure<OpenAIOptions>(configuration.GetSection(OpenAIOptions.Secao));
			services.AddSingleton<IRepositoryOpenAI, GptService>();

			return services;
		}

		/// <summary>
		/// Registra o envio de mensagens no WhatsApp pela uazapi (seção "Uazapi").
		/// </summary>
		public static IServiceCollection AddUazapi(this IServiceCollection services, IConfiguration configuration)
		{
			ArgumentNullException.ThrowIfNull(configuration);

			services.Configure<UazapiOptions>(configuration.GetSection(UazapiOptions.Secao));

			services.AddHttpClient<IUazapiClient, UazapiClient>()
				.AddStandardResilienceHandler(resiliencia =>
				{
					// Reenviar um POST pode duplicar a mensagem no grupo
					resiliencia.Retry.DisableForUnsafeHttpMethods();

					// Envio de imagem é mais lento: a uazapi baixa o arquivo antes de enviar
					resiliencia.AttemptTimeout.Timeout = TimeSpan.FromSeconds(30);
					resiliencia.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(60);
					resiliencia.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(60);
				});

			return services;
		}
	}
}
