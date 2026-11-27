using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MoneyHub.IA.Domain.Common;
using MoneyHub.IA.Domain.Interfaces.Mensagens;

namespace MoneyHub.IA.Infra.Servicos.Uazapi
{

    public sealed class UazapiClient(HttpClient httpClient, IOptions<UazapiOptions> options, ILogger<UazapiClient> logger) : IUazapiClient
    {
        private const string MensagemFalha = "Não foi possível comunicar com a uazapi. Tente novamente em instantes.";

        private readonly UazapiOptions _options = options.Value;

        public Task<Result<JsonElement>> EnviarTextoAsync(string grupoId, string texto, CancellationToken ct = default) =>
            PostAsync("/send/text", new { number = grupoId, text = texto }, ct);

        public Task<Result<JsonElement>> EnviarImagemAsync(string grupoId, string imagemUrl, string legenda, CancellationToken ct = default) =>
            PostAsync("/send/media", new { number = grupoId, type = "image", file = imagemUrl, text = legenda }, ct);

        private async Task<Result<JsonElement>> PostAsync(string caminho, object corpo, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(_options.BaseUrl) || string.IsNullOrWhiteSpace(_options.Token))
            {
                logger.LogError("uazapi não configurada (seção '{Secao}').", UazapiOptions.Secao);
                return Result.Fail<JsonElement>("Integração com a uazapi não configurada.", ErrorType.Internal);
            }

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_options.BaseUrl.TrimEnd('/')}{caminho}");
            request.Headers.Add("token", _options.Token);
            request.Content = JsonContent.Create(corpo);

            try
            {
                using var response = await httpClient.SendAsync(request, ct);
                var conteudo = await response.Content.ReadAsStringAsync(ct);

                logger.LogInformation("uazapi POST {Caminho} -> {Status}: {Conteudo}",
                    caminho, (int)response.StatusCode, conteudo);

                if (!response.IsSuccessStatusCode)
                    return Result.Fail<JsonElement>($"A uazapi retornou {(int)response.StatusCode}: {conteudo}", ErrorType.ExternalService);

                using var json = JsonDocument.Parse(string.IsNullOrWhiteSpace(conteudo) ? "{}" : conteudo);
                return Result.Ok(json.RootElement.Clone());
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException
                or TaskCanceledException { CancellationToken.IsCancellationRequested: false })
            {
                logger.LogError(ex, "Erro ao chamar a uazapi em POST {Caminho}.", caminho);
                return Result.Fail<JsonElement>(MensagemFalha, ErrorType.ExternalService);
            }
        }
    }
}

