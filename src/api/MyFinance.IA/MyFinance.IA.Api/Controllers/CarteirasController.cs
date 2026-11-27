using Microsoft.AspNetCore.Mvc;
using MyFinance.IA.Application.DTOs.CarteiraDTO;
using MyFinance.IA.Application.Interfaces;
using MyFinance.IA.Application.UseCases.Interfaces;

namespace MyFinance.IA.Api.Controllers
{
    [Route("api/carteiras")]
    public class CarteirasController(
        ICriarCarteiraUseCase criarCarteiraUseCase,
        IAtualizarCarteiraUseCase atualizarCarteiraUseCase,
        IAtivarCarteiraUseCase ativarCarteiraUseCase,
        IInativarCarteiraUseCase inativarCarteiraUseCase,
        ICarteiraQueryService carteiraQueryService) : ApiControllerBase
    {
        /// <param name="incluirInativas">false (padrão): só as ativas, para os cards. true: todas.</param>
        [HttpGet]
        [ProducesResponseType<IEnumerable<CarteiraResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Listar([FromQuery] bool incluirInativas, CancellationToken cancellationToken)
        {
            var result = await carteiraQueryService.ObterCarteirasDoUsuarioAsync(incluirInativas, cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(result.Data);
        }

        [HttpGet("resumo")]
        [ProducesResponseType<ResumoCarteirasResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> ObterResumo(CancellationToken cancellationToken)
        {
            var result = await carteiraQueryService.ObterResumoAsync(cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(result.Data);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType<CarteiraResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObterPorId(Guid id, CancellationToken cancellationToken)
        {
            var result = await carteiraQueryService.ObterPorIdAsync(id, cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(result.Data);
        }

        [HttpPost]
        [ProducesResponseType<CarteiraResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Criar([FromBody] CriarCarteiraRequest request, CancellationToken cancellationToken)
        {
            var result = await criarCarteiraUseCase.ExecutarAsync(request, cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return CreatedAtAction(nameof(ObterPorId), new { id = result.Data!.Id }, result.Data);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType<CarteiraResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarCarteiraRequest request, CancellationToken cancellationToken)
        {
            var result = await atualizarCarteiraUseCase.ExecutarAsync(id, request, cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(result.Data);
        }

        [HttpPatch("{id:guid}/ativar")]
        [ProducesResponseType<CarteiraResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Ativar(Guid id, CancellationToken cancellationToken)
        {
            var result = await ativarCarteiraUseCase.ExecutarAsync(id, cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(result.Data);
        }

        [HttpPatch("{id:guid}/inativar")]
        [ProducesResponseType<CarteiraResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Inativar(Guid id, CancellationToken cancellationToken)
        {
            var result = await inativarCarteiraUseCase.ExecutarAsync(id, cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(result.Data);
        }
    }
}
