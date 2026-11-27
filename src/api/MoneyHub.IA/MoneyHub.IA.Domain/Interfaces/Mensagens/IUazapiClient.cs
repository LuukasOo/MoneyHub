using System.Text.Json;
using MoneyHub.IA.Domain.Common;

namespace MoneyHub.IA.Domain.Interfaces.Mensagens
{
    /// <summary>
    /// Cliente da uazapi (API de WhatsApp). Os retornos são o JSON bruto da uazapi.
    /// Falhas da uazapi retornam <see cref="ErrorType.ExternalService"/>.
    /// </summary>
    public interface IUazapiClient
    {
        /// <param name="grupoId">JID do grupo (ex.: 120363000000000000@g.us).</param>
        Task<Result<JsonElement>> EnviarTextoAsync(string grupoId, string texto, CancellationToken ct = default);

        /// <param name="grupoId">JID do grupo (ex.: 120363000000000000@g.us).</param>
        Task<Result<JsonElement>> EnviarImagemAsync(string grupoId, string imagemUrl, string legenda, CancellationToken ct = default);
    }
}
