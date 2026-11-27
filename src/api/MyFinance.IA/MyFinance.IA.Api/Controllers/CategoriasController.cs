using Microsoft.AspNetCore.Mvc;
using MyFinance.IA.Application.DTOs.CategoriaDTO;
using MyFinance.IA.Application.Interfaces;
using MyFinance.IA.Application.UseCases.Interfaces;
using MyFinance.IA.Domain.Enums;

namespace MyFinance.IA.Api.Controllers
{
    [Route("api/categorias")]
    public class CategoriasController(
        ICriarCategoriaUseCase criarCategoriaUseCase,
        IAtualizarCategoriaUseCase atualizarCategoriaUseCase,
        IAtivarCategoriaUseCase ativarCategoriaUseCase,
        IInativarCategoriaUseCase inativarCategoriaUseCase,
        ICategoriaQueryService categoriaQueryService) : ApiControllerBase
    {
        [HttpGet]
        [ProducesResponseType<IEnumerable<CategoriaResponse>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> Listar(CancellationToken cancellationToken)
        {
            var result = await categoriaQueryService.ObterTodosAsync(cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(result.Data);
        }

        [HttpGet("ativas")]
        [ProducesResponseType<IEnumerable<CategoriaResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ListarAtivas(CancellationToken cancellationToken)
        {
            var result = await categoriaQueryService.ObterAtivasAsync(cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(result.Data);
        }

        [HttpGet("tipo/{tipo}")]
        [ProducesResponseType<IEnumerable<CategoriaResponse>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> ListarPorTipo(TipoCategoria tipo, CancellationToken cancellationToken)
        {
            var result = await categoriaQueryService.ObterPorTipoAsync(tipo, cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(result.Data);
        }

        [HttpPost]
        [ProducesResponseType<CategoriaResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Criar([FromBody] CriarCategoriaRequest request, CancellationToken cancellationToken)
        {
            var result = await criarCategoriaUseCase.ExecutarAsync(request, cancellationToken);

            return CreatedAtAction(nameof(Criar), result.Data);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType<CategoriaResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarCategoriaRequest request, CancellationToken cancellationToken)
        {
            var result = await atualizarCategoriaUseCase.ExecutarAsync(id, request, cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(result.Data);
        }

        [HttpPatch("{id:guid}/ativar")]
        [ProducesResponseType<CategoriaResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Ativar(Guid id, CancellationToken cancellationToken)
        {
            var result = await ativarCategoriaUseCase.ExecutarAsync(id, cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(result.Data);
        }

        [HttpPatch("{id:guid}/inativar")]
        [ProducesResponseType<CategoriaResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Inativar(Guid id, CancellationToken cancellationToken)
        {
            var result = await inativarCategoriaUseCase.ExecutarAsync(id, cancellationToken);

            if (result.IsFailure)
                return Falha(result);

            return Ok(result.Data);
        }
    }
}
