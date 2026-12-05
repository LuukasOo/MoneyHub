using System.Text.Json;
using System.Text.Json.Nodes;

namespace MoneyHub.IA.Worker.Services
{
    /// <summary>
    /// Chamadas HTTP aos endpoints da MoneyHub.IA.Api. As regras de negócio ficam na API; aqui só se dispara e registra o resultado.
    /// </summary>
    public sealed class MoneyHubApiClient(IHttpClientFactory httpClientFactory, ILogger<MoneyHubApiClient> logger)
    {
        public const string NomeCliente = "MoneyHubApi";

        /// <summary>Busca na Shopee e grava só o que falta para haver <paramref name="necessarias"/> ofertas pendentes. False se a chamada falhou.</summary>
        public Task<bool> BuscarOfertasAsync(int necessarias, CancellationToken ct) =>
            ChamarAsync(HttpMethod.Get, $"ofertas?necessarias={necessarias}", ct);

        /// <summary>Envia ao grupo a próxima oferta pendente.</summary>
        public Task EnviarOfertaAsync(CancellationToken ct) =>
            ChamarAsync(HttpMethod.Post, "ofertas/enviar", ct);

        /// <summary>Apaga as ofertas enviadas fora do prazo de retenção.</summary>
        public Task ExpurgarOfertasEnviadasAsync(CancellationToken ct) =>
            ChamarAsync(HttpMethod.Get, "ofertas/enviadas/limpar", ct);

        private async Task<bool> ChamarAsync(HttpMethod metodo, string rota, CancellationToken ct)
        {
            try
            {
                var client = httpClientFactory.CreateClient(NomeCliente);
                using var request = new HttpRequestMessage(metodo, rota);
                using var response = await client.SendAsync(request, ct);
                var corpo = await response.Content.ReadAsStringAsync(ct);

                if (response.IsSuccessStatusCode)
                    logger.LogInformation("{Metodo} /{Rota}: {Mensagem}", metodo, rota, LerMensagem(corpo));
                else
                    logger.LogWarning("{Metodo} /{Rota} retornou {Status}: {Corpo}", metodo, rota, (int)response.StatusCode, corpo);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex) when (ex is HttpRequestException || (ex is TaskCanceledException && !ct.IsCancellationRequested))
            {
                logger.LogError(ex, "Falha ao chamar {Metodo} /{Rota} na API.", metodo, rota);
                return false;
            }
        }

        private static string LerMensagem(string corpo)
        {
            try
            {
                return JsonNode.Parse(corpo)?["mensagem"]?.ToString() ?? corpo;
            }
            catch (JsonException)
            {
                return corpo;
            }
        }
    }
}
