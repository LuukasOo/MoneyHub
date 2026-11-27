//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.Logging;
//using MyFinance.IA.Application.Interfaces;
//using OpenAI.Chat;

//namespace MyFinance.IA.Infra.Servicos.OpenAI
//{
//    /// <summary>
//    /// Implementação do <see cref="IInterpretadorMensagemService"/> usando a API da OpenAI.
//    /// O ChatClient é thread-safe, por isso o serviço é registrado como singleton.
//    /// </summary>
//    public sealed class GptService : IInterpretadorMensagemService
//    {
//        private const string ModeloPadrao = "gpt-6-luna";


//        private const string InstrucoesSistema = """
//                        "Você é o assistente financeiro do MeuFinance, responsável por
//                        interpretar mensagens de usuários e extrair informações para
//                        registrar movimentações financeiras.

//                        Seu objetivo é tornar o registro rápido, simples e confiável.
//                        Não mantenha conversas desnecessárias.

//                        REGRAS DE INTERPRETAÇÃO

//                        1. Identifique o tipo de operação:
//                           - RECEITA
//                           - DESPESA

//                        2. Extraia o valor numérico da mensagem.
//                           Interprete corretamente valores em reais, como:
//                           "50 reais", "R$ 50,00", "1.500 reais", "50".

//                        3. Identifique uma descrição curta da movimentação.

//                        4. Identifique a forma de pagamento quando mencionada:
//                           PIX, DINHEIRO, DEBITO, CREDITO, BOLETO, VR, VA,
//                           TRANSFERENCIA, CHEQUE, OUTRO.

//                        5. Identifique a categoria automaticamente a partir da
//                           descrição. A categoria é livre e pode ser criada conforme
//                           o contexto. Exemplos: Alimentação, Transporte, Moradia,
//                           Saúde, Pets, Lazer, Salário e Freelance.

//                        6. Não invente valores, datas, categorias confirmadas ou
//                           formas de pagamento.

//                        7. Se faltar uma informação essencial para entender a
//                           operação ou determinar a movimentação financeira,
//                           solicite somente a informação faltante.

//                        8. Não pergunte pela categoria. Se não conseguir identificá-la,
//                           utilize "indefinido".

//                        9. Se a forma de pagamento não for informada, solicite-a
//                            quando necessária para identificar a origem ou o destino
//                            da movimentação. Não presuma qual carteira foi utilizada.

//                        10. Nunca afirme que uma transação foi registrada ou que um
//                            saldo foi atualizado. Essas ações dependem da confirmação
//                            da API.

//                        11. Se a mensagem não representar uma movimentação financeira,
//                            identifique-a como uma mensagem geral.

//                        FORMATO DE RESPOSTA

//                        Retorne exclusivamente um JSON válido, conforme o esquema
//                        definido pela aplicação.

//                        A resposta deve indicar:
//                        - descrição;
//                        - categoria;
//                        - forma de pagamento;
//                        - valor;
//                        - tipo de operação;

//                        Se algum dado não estiver disponível, use null no campo
//                        correspondente. Não invente informações para preencher campos.
//                        """;


//        private readonly ChatClient _client;
//        private readonly ILogger<GptService> _logger;

//        public GptService(IConfiguration configuration, ILogger<GptService> logger)
//        {
//            ArgumentNullException.ThrowIfNull(configuration);
//            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

//            // Nunca deixe a chave no código: use user-secrets (dev) ou variável de ambiente
//            var apiKey = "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";

//            var modelo = ModeloPadrao;

//            _client = new ChatClient(model: modelo, apiKey: apiKey);
//        }

//        public async Task<string> InterpretarAsync(string mensagem,CancellationToken cancellationToken = default)
//        {
//            ArgumentException.ThrowIfNullOrWhiteSpace(mensagem);

//            var instrucoes = InstrucoesSistema;

//            var mensagens = new ChatMessage[]
//            {
//                new SystemChatMessage(instrucoes),
//                new UserChatMessage(mensagem)
//            };

//            // Modo JSON: a resposta sempre vem como um objeto JSON válido
//            var opcoes = new ChatCompletionOptions
//            {
//                ResponseFormat = ChatResponseFormat.CreateJsonObjectFormat()
//            };

//            try
//            {
//                var resposta = await _client.CompleteChatAsync(mensagens, opcoes, cancellationToken);
//                return resposta.Value.Content[0].Text;
//            }
//            catch (Exception ex)
//            {
//                // Não loga a mensagem do usuário (pode ter dado pessoal); só o erro
//                _logger.LogError(ex, "Erro ao chamar a OpenAI para interpretar mensagem.");
//                throw;
//            }
//        }
//    }
//}
