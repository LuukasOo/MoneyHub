using Microsoft.AspNetCore.Mvc;
using MyFinance.IA.Application.DTOs.MetaDTO;
using MyFinance.IA.Application.Interfaces;
using MyFinance.IA.Application.UseCases.Interfaces;

namespace MyFinance.IA.Api.Controllers
{
    [Route("api/metas")]
    public class MetasController(
        ICriarMetaUseCase criarMetaUseCase,
        IAtualizarMetaUseCase atualizarMetaUseCase,
        IAdicionarValorMetaUseCase adicionarValorMetaUseCase,
        IExcluirMetaUseCase excluirMetaUseCase,
        IMetaQueryService metaQueryService) : ApiControllerBase
    {

        [HttpGet]
        [ProducesResponseType<IEnumerable<MetaResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Listar(CancellationToken cancellationToken)
        {
            var result = await metaQueryService.ObterMetasDoUsuarioAsync(cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(result.Data);
        }

        [HttpGet("resumo")]
        [ProducesResponseType<ResumoMetasResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> ObterResumo(CancellationToken cancellationToken)
        {
            var result = await metaQueryService.ObterResumoAsync(cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(result.Data);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType<MetaResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObterPorId(Guid id, CancellationToken cancellationToken)
        {
            var result = await metaQueryService.ObterPorIdAsync(id, cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(result.Data);
        }

        [HttpPost]
        [ProducesResponseType<MetaResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Criar([FromBody] CriarMetaRequest request, CancellationToken cancellationToken)
        {
            var result = await criarMetaUseCase.ExecutarAsync(request, cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return CreatedAtAction(nameof(ObterPorId), new { id = result.Data!.Id }, result.Data);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType<MetaResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarMetaRequest request, CancellationToken cancellationToken)
        {
            var result = await atualizarMetaUseCase.ExecutarAsync(id, request, cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(result.Data);
        }

        [HttpPatch("{id:guid}/adicionar-valor")]
        [ProducesResponseType<MetaResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AdicionarValor(Guid id, [FromBody] AdicionarValorMetaRequest request, CancellationToken cancellationToken)
        {
            var result = await adicionarValorMetaUseCase.ExecutarAsync(id, request, cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(result.Data);
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Excluir(Guid id, CancellationToken cancellationToken)
        {
            var result = await excluirMetaUseCase.ExecutarAsync(id, cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return NoContent();
        }
    }
}
