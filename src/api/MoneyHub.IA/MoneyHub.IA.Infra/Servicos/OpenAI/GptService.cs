using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MoneyHub.IA.Domain.Common;
using MoneyHub.IA.Domain.Interfaces.IA;
using OpenAI.Chat;

namespace MoneyHub.IA.Infra.Servicos.OpenAI
{
    public sealed class GptService : IRepositoryOpenAI
    {
        private const string MensagemFalha = "Não foi possível gerar o texto com a OpenAI. Tente novamente em instantes.";

        private readonly ChatClient? _client;
        private readonly ILogger<GptService> _logger;

        public GptService(IOptions<OpenAIOptions> options, ILogger<GptService> logger)
        {
            ArgumentNullException.ThrowIfNull(options);
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            // Nunca deixe a chave no código: use user-secrets (dev) ou variável de ambiente
            var configuracao = options.Value;
            if (!string.IsNullOrWhiteSpace(configuracao.ApiKey) && !string.IsNullOrWhiteSpace(configuracao.Modelo))
                _client = new ChatClient(model: configuracao.Modelo, apiKey: configuracao.ApiKey);
        }

        public async Task<Result<string>> GerarAsync(string instrucoes, string contexto, bool respostaJson = false, CancellationToken ct = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(instrucoes);
            ArgumentException.ThrowIfNullOrWhiteSpace(contexto);

            if (_client is null)
            {
                _logger.LogError("OpenAI não configurada (seção '{Secao}').", OpenAIOptions.Secao);
                return Result.Fail<string>("Integração com a OpenAI não configurada.", ErrorType.Internal);
            }

            var mensagens = new ChatMessage[]
            {
                new SystemChatMessage(instrucoes),
                new UserChatMessage(contexto)
            };

            var opcoes = new ChatCompletionOptions();
            if (respostaJson)
                opcoes.ResponseFormat = ChatResponseFormat.CreateJsonObjectFormat();

            try
            {
                var resposta = await _client.CompleteChatAsync(mensagens, opcoes, ct);
                var texto = resposta.Value.Content.Count > 0 ? resposta.Value.Content[0].Text : null;

                if (string.IsNullOrWhiteSpace(texto))
                {
                    _logger.LogError("OpenAI retornou resposta vazia (motivo de término: {Motivo}).", resposta.Value.FinishReason);
                    return Result.Fail<string>(MensagemFalha, ErrorType.ExternalService);
                }

                return Result.Ok<string>(texto.Trim());
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                _logger.LogError(ex, "Erro ao chamar a OpenAI para gerar texto.");
                return Result.Fail<string>(MensagemFalha, ErrorType.ExternalService);
            }
        }
    }
}
