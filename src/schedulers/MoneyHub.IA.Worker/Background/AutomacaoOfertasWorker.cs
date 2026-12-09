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

            // Busca só o necessário para os envios das próximas horas; a API não chama a Shopee se as pendentes já bastam
            if (Venceu(_proximaBusca))
            {
                var sucesso = true;
                var necessarias = controleEnvio.EnviosPrevistos(_opcoes.Busca.Horizonte);
                if (necessarias > 0)
                    // sucesso = await BuscarAsync(necessarias, ct);
                    logger.LogInformation("Busca de ofertas na Shopee: desativada (chamada comentada).");
                else
                    logger.LogInformation("Busca de ofertas na Shopee: nenhum envio previsto em {Horizonte}, busca ignorada.", _opcoes.Busca.Horizonte);

                _proximaBusca = timeProvider.GetUtcNow() + (sucesso ? _opcoes.Busca.Intervalo : _opcoes.Busca.IntervaloRetentativa);
            }

            // Uma tentativa por intervalo, mesmo se falhar: reenviar poderia duplicar a mensagem no grupo
            if (controleEnvio.ReservarEnvio())
                await ExecutarAsync("Envio de oferta ao grupo", api.EnviarOfertaAsync, ct);
        }

        private bool Venceu(DateTimeOffset proximaExecucao) => timeProvider.GetUtcNow() >= proximaExecucao;

        private async Task<bool> BuscarAsync(int necessarias, CancellationToken ct)
        {
            logger.LogInformation("Busca de ofertas na Shopee: iniciando ({Necessarias} envios previstos).", necessarias);
            try
            {
                if (await api.BuscarOfertasAsync(necessarias, ct))
                    return true;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Busca de ofertas na Shopee: falha inesperada.");
            }

            logger.LogWarning("Busca de ofertas na Shopee: falhou, nova tentativa em {Retentativa}.", _opcoes.Busca.IntervaloRetentativa);
            return false;
        }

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
