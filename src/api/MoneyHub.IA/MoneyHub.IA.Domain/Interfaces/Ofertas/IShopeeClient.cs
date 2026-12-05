using MoneyHub.IA.Domain.Common;
using MoneyHub.IA.Domain.Ofertas;

namespace MoneyHub.IA.Domain.Interfaces.Ofertas
{
    public interface IShopeeClient
    {
        Task<Result<PaginaShopee>> BuscarProdutosAsync(int quantidade, CancellationToken ct);
    }
}
