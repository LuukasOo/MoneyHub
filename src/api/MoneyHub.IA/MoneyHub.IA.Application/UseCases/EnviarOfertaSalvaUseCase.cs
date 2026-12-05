using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MoneyHub.IA.Domain.Common;
using MoneyHub.IA.Domain.Interfaces.Mensagens;
using MoneyHub.IA.Domain.Interfaces.Ofertas;
using MoneyHub.IA.Domain.Ofertas;
using MoneyHub.IA.Domain.Services.Ofertas;

namespace MoneyHub.IA.Application.UseCases
{
    /// <summary>
    /// Busca uma oferta salva no banco, monta a mensagem com um gatilho aleatório, envia ao grupo e marca como enviada.
    /// </summary>
    public sealed class EnviarOfertaSalvaUseCase(
        IOfertaSalvaRepository ofertas,
        IUazapiClient uazapi,
        IOptions<OfertasOptions> options,
        TimeProvider timeProvider,
        ILogger<EnviarOfertaSalvaUseCase> logger)
    {
        private const string ArquivoGatilhos = "Gatilhos.txt";
        private const string AvisoPadrao = "⚠️ Promoção sujeita à alteração de preço e estoque do site";

        private static readonly Lazy<string[]> Gatilhos = new(CarregarGatilhos);

        public async Task<Result> ExecutarAsync(CancellationToken ct)
        {
            var oferta = await ofertas.ObterProximaParaEnvioAsync(options.Value.CortePendentes(timeProvider.GetUtcNow()), ct);
            if (oferta is null)
            {
                logger.LogInformation("Nenhuma oferta salva disponível para envio.");
                return Result.Ok("Nenhuma oferta disponível.");
            }

            var mensagem = MontarMensagem(oferta);

            var grupoId = options.Value.Envio.GrupoId;

            // Com imagem, a mensagem vai como legenda da foto do produto
            var envio = string.IsNullOrWhiteSpace(oferta.UrlImagem)
                ? await uazapi.EnviarTextoAsync(grupoId, mensagem, ct)
                : await uazapi.EnviarImagemAsync(grupoId, oferta.UrlImagem, mensagem, ct);
            if (envio.IsFailure)
            {
                logger.LogWarning("Falha ao enviar a oferta {ItemId}: {Mensagem}", oferta.ItemId, envio.Message);
                return Result.Fail(envio.Message, ErrorType.ExternalService);
            }

            // A mensagem já saiu: grava mesmo se a requisição for cancelada agora
            await ofertas.MarcarEnviadaAsync(oferta.ItemId, timeProvider.GetUtcNow(), CancellationToken.None);

            logger.LogInformation("Oferta salva {ItemId} enviada ao grupo.", oferta.ItemId);
            return Result.Ok("Mensagem enviada ao grupo.");
        }

        private string MontarMensagem(OfertaSalva oferta)
        {
            var preco = oferta.Preco!.Value;
            var aviso = string.IsNullOrWhiteSpace(options.Value.Mensagem.Aviso) ? AvisoPadrao : options.Value.Mensagem.Aviso;

            return FormatadorDeMensagem.MontarMensagem(
                SortearGatilho(),
                oferta.Nome!,
                preco,
                FormatadorDeMensagem.CalcularPrecoOriginal(preco, oferta.DescontoPercentual),
                oferta.LinkAfiliado!,
                aviso);
        }

        private static string SortearGatilho()
        {
            var gatilhos = Gatilhos.Value;
            return gatilhos.Length == 0 ? "🔥 Achadinho que vale cada centavo!" : gatilhos[Random.Shared.Next(gatilhos.Length)];
        }

        private static string[] CarregarGatilhos()
        {
            var caminho = Path.Combine(AppContext.BaseDirectory, ArquivoGatilhos);
            return File.Exists(caminho)
                ? File.ReadAllLines(caminho).Select(l => l.Trim()).Where(l => l.Length > 0).ToArray()
                : Array.Empty<string>();
        }
    }
}
