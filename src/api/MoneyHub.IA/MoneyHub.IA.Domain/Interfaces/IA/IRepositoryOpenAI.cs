using MoneyHub.IA.Domain.Common;

namespace MoneyHub.IA.Domain.Interfaces.IA
{
    /// <summary>
    /// Geração de texto por IA (ex.: frases de impacto para ofertas).
    /// Falhas do provedor retornam <see cref="ErrorType.ExternalService"/>.
    /// </summary>
    public interface IRepositoryOpenAI
    {
        /// <param name="instrucoes">Papel e regras da IA (mensagem de sistema), ex.: "Você é um copywriter de ofertas...".</param>
        /// <param name="contexto">Dados para a geração (mensagem do usuário), ex.: nome, preço e desconto do produto.</param>
        /// <param name="respostaJson">Quando verdadeiro, força a resposta a ser um objeto JSON válido (as instruções devem pedir JSON).</param>
        Task<Result<string>> GerarAsync(string instrucoes, string contexto, bool respostaJson = false, CancellationToken ct = default);
    }
}
