using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MoneyHub.IA.Domain.Common;
using MoneyHub.IA.Domain.Interfaces.Ofertas;
using MoneyHub.IA.Domain.Ofertas;

namespace MoneyHub.IA.Application.UseCases
{
    /// <summary>
    /// Expurgo das ofertas já enviadas há mais dias que a retenção configurada. Ofertas pendentes nunca são apagadas.
    /// </summary>
    public sealed class LimparOfertasEnviadasUseCase(
        IOfertaSalvaRepository ofertas,
        IOptions<OfertasOptions> options,
        TimeProvider timeProvider,
        ILogger<LimparOfertasEnviadasUseCase> logger)
    {
        private static readonly TimeZoneInfo FusoBrasilia = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

        public async Task<Result<int>> ApagarOfertasEnviadasAntigasAsync(CancellationToken ct)
        {
            var dias = options.Value.DiasRetencaoOfertasEnviadas;
            if (dias < 1)
                return Result.Fail<int>($"'{OfertasOptions.Secao}:DiasRetencaoOfertasEnviadas' deve ser maior que zero.", ErrorType.Validation);

            // Corte: início do dia (hoje - dias) no horário de Brasília
            var diaCorte = TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), FusoBrasilia).Date.AddDays(-dias);
            var corte = new DateTimeOffset(diaCorte, FusoBrasilia.GetUtcOffset(diaCorte));

            var apagadas = await ofertas.ApagarEnviadasAntesDeAsync(corte, ct);

            logger.LogInformation("Expurgo de ofertas enviadas: {Apagadas} registro(s) apagado(s) com envio anterior a {Corte:yyyy-MM-dd HH:mm:ss zzz}.", apagadas, corte);
            return Result.Ok(apagadas, $"{apagadas} oferta(s) enviada(s) antes de {corte:dd/MM/yyyy} apagada(s).");
        }
    }
}
