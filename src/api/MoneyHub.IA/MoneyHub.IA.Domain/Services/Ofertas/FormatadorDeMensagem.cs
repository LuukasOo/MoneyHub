using System.Globalization;

namespace MoneyHub.IA.Domain.Services.Ofertas
{
    /// <summary>
    /// Monta o texto enviado ao grupo. O preço vem sempre do produto, nunca do modelo de IA.
    /// </summary>
    public static class FormatadorDeMensagem
    {
        public const string MarcadorPreco = "{preco}";

        /// <summary>19.9 vira "R$ 19,90" (independe da cultura do servidor).</summary>
        public static string FormatarPreco(decimal preco) =>
            "R$ " + preco.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',');

        public static string SubstituirPreco(string frase, decimal preco)
        {
            ArgumentNullException.ThrowIfNull(frase);
            return frase.Replace(MarcadorPreco, FormatarPreco(preco), StringComparison.Ordinal);
        }

        /// <summary>
        /// Preço antes do desconto, estimado a partir do preço atual e do percentual de desconto.
        /// Null se não houver desconto (1 a 99%).
        /// </summary>
        public static decimal? CalcularPrecoOriginal(decimal preco, int? descontoPercentual) =>
            descontoPercentual is > 0 and < 100
                ? Math.Round(preco / (1 - descontoPercentual.Value / 100m), 2, MidpointRounding.AwayFromZero)
                : null;

        /// <summary>
        /// Post de oferta: frase de impacto (já com o preço) no topo, nome, "De/Por" (o "De" só aparece se houver desconto),
        /// link de afiliado e aviso.
        /// </summary>
        // TODO (melhoria futura): enviar a imagem do produto com esta mensagem como legenda (IUazapiClient.EnviarImagemAsync).
        public static string MontarMensagem(
            string fraseComPreco,
            string nomeProduto,
            decimal preco,
            decimal? precoOriginal,
            string linkAfiliado,
            string? aviso)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(fraseComPreco);
            ArgumentException.ThrowIfNullOrWhiteSpace(nomeProduto);
            ArgumentException.ThrowIfNullOrWhiteSpace(linkAfiliado);

            var sb = new System.Text.StringBuilder();
            sb.Append(fraseComPreco.Trim()).Append("\n\n");
            sb.Append("🛍️").Append(nomeProduto.Trim()).Append("\n\n");

            if (precoOriginal is { } original && original > preco)
                sb.Append("De ❌ ").Append(FormatarPreco(original)).Append('\n');

            sb.Append("🔥 Por ✅ ").Append(FormatarPreco(preco)).Append("\n\n");
            sb.Append("🛒 Compre aqui 👉 ").Append(linkAfiliado.Trim());

            if (!string.IsNullOrWhiteSpace(aviso))
                sb.Append("\n\n").Append(aviso.Trim());

            return sb.ToString();
        }    }
}
