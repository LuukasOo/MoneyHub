using Microsoft.Extensions.Options;
using MoneyHub.IA.Worker.Configuration;
using MoneyHub.IA.Worker.Services;

namespace MoneyHub.IA.Worker.Background
{
    /// <summary>
    /// A cada verificação executa, em sequência (nunca em paralelo), os processos que estiverem no horário:
    /// expurgo, busca de ofertas na Shopee e envio de uma oferta ao grupo.
    /// </summary>
    public sealed class AutomacaoOfertasWorker(
        MoneyHubApiClient api,
        ControleEnvioDiario controleEnvio,
        IOptions<AutomacaoOptions> options,
        TimeProvider timeProvider,
        ILogger<AutomacaoOfertasWorker> logger) : BackgroundService
    {
        private readonly AutomacaoOptions _opcoes = options.Value;

        private DateTimeOffset _proximoExpurgo = DateTimeOffset.MinValue;
        private DateTimeOffset _proximaBusca = DateTimeOffset.MinValue;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            logger.LogInformation("Automação de ofertas iniciada. API: {Api}", _opcoes.ApiBaseUrl);
            if (!_opcoes.Busca.Ativa)
                logger.LogInformation("Busca de ofertas na Shopee desativada (Automacao:Busca:Ativa = false): apenas envio e expurgo.");

            using var timer = new PeriodicTimer(_opcoes.IntervaloVerificacao, timeProvider);
            try
            {
                do
                {
                    await ExecutarCicloAsync(stoppingToken);
                }
                while (await timer.WaitForNextTickAsync(stoppingToken));
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                logger.LogInformation("Automação de ofertas encerrada.");
            }
        }

        private async Task ExecutarCicloAsync(CancellationToken ct)
        {
            if (Venceu(_proximoExpurgo))
            {
                await ExecutarAsync("Expurgo de ofertas enviadas", api.ExpurgarOfertasEnviadasAsync, ct);
                _proximoExpurgo = timeProvider.GetUtcNow() + _opcoes.Expurgo.Intervalo;
            }

            if (_opcoes.Busca.Ativa && Venceu(_proximaBusca))
            {
                await ExecutarAsync("Busca de ofertas na Shopee", api.BuscarOfertasAsync, ct);
                _proximaBusca = timeProvider.GetUtcNow() + _opcoes.Busca.Intervalo;
            }

            // Uma tentativa por intervalo, mesmo se falhar: reenviar poderia duplicar a mensagem no grupo
            if (controleEnvio.ReservarEnvio())
                await ExecutarAsync("Envio de oferta ao grupo", api.EnviarOfertaAsync, ct);
        }

        private bool Venceu(DateTimeOffset proximaExecucao) => timeProvider.GetUtcNow() >= proximaExecucao;

        /// <summary>Uma falha inesperada é registrada e não derruba o worker: o processo roda de novo no próximo horário.</summary>
        private async Task ExecutarAsync(string processo, Func<CancellationToken, Task> acao, CancellationToken ct)
        {
            logger.LogInformation("{Processo}: iniciando.", processo);
            try
            {
                await acao(ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "{Processo}: falha inesperada.", processo);
            }
        }
    }
}
