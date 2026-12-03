using MoneyHub.IA.Domain.Common;
using MoneyHub.IA.Domain.Interfaces.Ofertas;
using MoneyHub.IA.Domain.Ofertas;

namespace MoneyHub.IA.Application.UseCases
{
    public sealed record CadastrarOfertaManualRequest(
        string Nome,
        decimal Preco,
        string LinkAfiliado,
        int? DescontoPercentual = null,
        string? UrlImagem = null,
        string? ItemId = null,
        int? CategoriaId = null);

    /// <summary>Cadastra uma oferta manualmente com status Aguardando, para entrar na fila de envio.</summary>
    public sealed class CadastrarOfertaManualUseCase(IOfertaSalvaRepository ofertas, TimeProvider timeProvider)
    {
        public async Task<Result<OfertaSalva>> ExecutarAsync(CadastrarOfertaManualRequest request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.Nome))
                return Result.Fail<OfertaSalva>("O nome é obrigatório.", ErrorType.Validation);

            if (request.Preco <= 0)
                return Result.Fail<OfertaSalva>("O preço deve ser maior que zero.", ErrorType.Validation);

            if (!Uri.TryCreate(request.LinkAfiliado, UriKind.Absolute, out var link) || (link.Scheme != Uri.UriSchemeHttp && link.Scheme != Uri.UriSchemeHttps))
                return Result.Fail<OfertaSalva>("O link de afiliado deve ser uma URL http(s) válida.", ErrorType.Validation);

            if (request.DescontoPercentual is < 0 or >= 100)
                return Result.Fail<OfertaSalva>("O desconto deve estar entre 0 e 99.", ErrorType.Validation);

            if (!string.IsNullOrWhiteSpace(request.UrlImagem) &&
                (!Uri.TryCreate(request.UrlImagem, UriKind.Absolute, out var imagem) || (imagem.Scheme != Uri.UriSchemeHttp && imagem.Scheme != Uri.UriSchemeHttps)))
                return Result.Fail<OfertaSalva>("A URL da imagem deve ser uma URL http(s) válida.", ErrorType.Validation);

            var itemId = string.IsNullOrWhiteSpace(request.ItemId) ? $"manual-{Guid.NewGuid():N}" : request.ItemId.Trim();

            var oferta = new OfertaSalva(
                itemId,
                request.Nome.Trim(),
                request.Preco,
                request.DescontoPercentual,
                string.IsNullOrWhiteSpace(request.UrlImagem) ? null : request.UrlImagem.Trim(),
                request.LinkAfiliado.Trim(),
                StatusOferta.Aguardando,
                timeProvider.GetUtcNow(),
                CategoriaId: request.CategoriaId);

            if (!await ofertas.SalvarAsync(oferta, ct))
                return Result.Fail<OfertaSalva>($"Já existe uma oferta com o ItemId '{itemId}'.", ErrorType.Conflict);

            return Result.Ok(oferta, "Oferta cadastrada e aguardando envio.");
        }
    }
}
