using Microsoft.AspNetCore.Mvc;
using MoneyHub.IA.Application.UseCases;
using MoneyHub.IA.Domain.Ofertas;

namespace MoneyHub.IA.Api.Controllers
{
    [Route("ofertas")]
    public class OfertasController(
        BuscarOfertasUseCase buscarOfertas,
        EnviarOfertaSalvaUseCase enviarOferta,
        LimparOfertasEnviadasUseCase limparOfertas,
        CadastrarOfertaManualUseCase cadastrarOferta) : ApiControllerBase
    {
        /// <summary>
        /// Cadastra uma oferta manualmente (status Aguardando). Se o ItemId não for informado, um é gerado.
        /// </summary>
        [HttpPost("cadastrar")]
        [ProducesResponseType<OfertaSalva>(StatusCodes.Status201Created)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Cadastrar([FromBody] CadastrarOfertaManualRequest request, CancellationToken cancellationToken)
        {
            var result = await cadastrarOferta.ExecutarAsync(request, cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return StatusCode(StatusCodes.Status201Created, new { mensagem = result.Message, oferta = result.Data });
        }

        /// <summary>mo p
        /// Ofertas da Shopee exatamente como a API retorna, sem filtros nem regras de negócio.
        /// </summary>
        [HttpGet("shopee/buscar")]
        [ProducesResponseType<List<ProdutoShopee>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
        public async Task<IActionResult> Listar(CancellationToken cancellationToken = default)
        {
            var result = await buscarOfertas.ListarAsync(ShopeeOptions.LimiteMaximoPorPagina, cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(result.Data);
        }

        /// <summary>
        /// Busca achadinhos da Shopee que atendem às regras de seleção (preço, comissão, vendas e nota, em qualquer categoria) e grava no banco até atingir a meta diária.
        /// </summary>
        [HttpGet("shopee/selecionadas")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
        public async Task<IActionResult> ListarShopee(CancellationToken cancellationToken = default)
        {
            int quantidade = ShopeeOptions.LimiteMaximoPorPagina;

            if (quantidade < 1)
                return Problem(detail: "A quantidade deve ser maior que zero.", statusCode: StatusCodes.Status400BadRequest);

            var result = await buscarOfertas.ExecutarAsync(quantidade, cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(new { mensagem = result.Message, resumo = result.Data });
        }


        [HttpPost("enviar")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Enviar(CancellationToken cancellationToken)
        {
            var result = await enviarOferta.ExecutarAsync(cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(new { mensagem = result.Message });
        }

        /// <summary>
        /// Apaga as ofertas enviadas há mais dias que a retenção configurada (pela data de envio). Pendentes não são apagadas.
        /// </summary>
        [HttpGet("enviadas/limpar")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> LimparEnviadas(CancellationToken cancellationToken)
        {
            var result = await limparOfertas.ApagarOfertasEnviadasAntigasAsync(cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(new { mensagem = result.Message, apagadas = result.Data });
        }


    }
}
