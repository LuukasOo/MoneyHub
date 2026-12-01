using MoneyHub.IA.Domain.Ofertas;

namespace MoneyHub.IA.Domain.Interfaces.Ofertas
{
    public interface IOfertaSalvaRepository
    {
        /// <summary>Grava as ofertas que ainda não existem (ItemId já salvo é ignorado).</summary>
        Task SalvarNovasAsync(IEnumerable<OfertaSalva> ofertas, CancellationToken ct);

        /// <summary>Grava uma oferta. Retorna false se o ItemId já existir.</summary>
        Task<bool> SalvarAsync(OfertaSalva oferta, CancellationToken ct);

        /// <summary>Quantidade de ofertas gravadas (CriadaEm) entre inicio e fim, inclusive, qualquer que seja o status.</summary>
        Task<int> ContarGravadasEntreAsync(DateTimeOffset inicio, DateTimeOffset fim, CancellationToken ct);

        /// <summary>Nomes das ofertas gravadas (CriadaEm) entre inicio e fim, inclusive, qualquer que seja o status.</summary>
        Task<IReadOnlyList<string>> ListarNomesGravadasEntreAsync(DateTimeOffset inicio, DateTimeOffset fim, CancellationToken ct);

        /// <summary>Muda o status para Enviado e grava a data/hora do envio da mensagem.</summary>
        Task MarcarEnviadaAsync(string itemId, DateTimeOffset enviadoEm, CancellationToken ct);

        /// <summary>Uma oferta com status Aguardando. Null se não houver.</summary>
        Task<OfertaSalva?> ObterProximaParaEnvioAsync(CancellationToken ct);

        /// <summary>Apaga em lote as ofertas enviadas com data de envio anterior ao corte. Pendentes nunca são apagadas.</summary>
        Task<int> ApagarEnviadasAntesDeAsync(DateTimeOffset corte, CancellationToken ct);
    }
}
