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

        /// <summary>
        /// Busca achadinhos da Shopee que atendem às regras de seleção e grava no banco. Com <paramref name="necessarias"/>,
        /// grava só o que falta para haver essa quantidade de ofertas pendentes; sem ele, preenche até a meta diária.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
        public async Task<IActionResult> Buscar([FromQuery] int? necessarias, CancellationToken cancellationToken = default)
        {
            if (necessarias is < 0)
                return Problem(detail: "'necessarias' não pode ser negativo.", statusCode: StatusCodes.Status400BadRequest);

            var result = await buscarOfertas.ExecutarAsync(ShopeeOptions.LimiteMaximoPorPagina, necessarias, cancellationToken);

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
