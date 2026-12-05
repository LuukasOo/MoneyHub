using Microsoft.Extensions.Options;
using MoneyHub.IA.Worker.Background;
using MoneyHub.IA.Worker.Configuration;
using MoneyHub.IA.Worker.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddOptions<AutomacaoOptions>()
    .Bind(builder.Configuration.GetSection(AutomacaoOptions.Secao))
    .Validate(o => Uri.TryCreate(o.ApiBaseUrl, UriKind.Absolute, out _), $"Configuração '{AutomacaoOptions.Secao}:ApiBaseUrl' inválida.")
    .Validate(o => o.IntervaloVerificacao > TimeSpan.Zero, $"'{AutomacaoOptions.Secao}:IntervaloVerificacao' deve ser maior que zero.")
    .Validate(o => o.Envio.MensagensPorHora is > 0 and <= 60, $"'{AutomacaoOptions.Secao}:Envio:MensagensPorHora' deve estar entre 1 e 60.")
    .Validate(o => o.Envio.HoraInicio is >= 0 and < 24 && o.Envio.HoraFim is > 0 and <= 24 && o.Envio.HoraInicio < o.Envio.HoraFim,
        $"'{AutomacaoOptions.Secao}:Envio' HoraInicio/HoraFim inválidos.")
    .Validate(o => o.Envio.HoraInicioFimDeSemana is >= 0 and < 24 && o.Envio.HoraFimFimDeSemana is > 0 and <= 24 && o.Envio.HoraInicioFimDeSemana < o.Envio.HoraFimFimDeSemana,
        $"'{AutomacaoOptions.Secao}:Envio' HoraInicioFimDeSemana/HoraFimFimDeSemana inválidos.")
    .ValidateOnStart();

// Sem retry: reenviar o POST de envio poderia duplicar a mensagem no grupo
builder.Services.AddHttpClient(MoneyHubApiClient.NomeCliente, (sp, client) =>
{
    var opcoes = sp.GetRequiredService<IOptions<AutomacaoOptions>>().Value;
    client.BaseAddress = new Uri(opcoes.ApiBaseUrl.TrimEnd('/') + "/");
    client.Timeout = opcoes.TimeoutRequisicao;
});

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<MoneyHubApiClient>();
builder.Services.AddSingleton<ControleEnvioDiario>();
builder.Services.AddHostedService<AutomacaoOfertasWorker>();

var host = builder.Build();
await host.RunAsync();
