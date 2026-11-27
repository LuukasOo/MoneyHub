using MyFinance.IA.Application.DTOs.CategoriaDTO;
using MyFinance.IA.Application.Interfaces;
using MyFinance.IA.Application.Mappers;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Enums;
using MyFinance.IA.Domain.Interfaces.Categorias;

namespace MyFinance.IA.Application.Services
{
    /// <summary>
    /// Consultas de categoria sem regra de negócio: só busca no repositório e mapeia para CategoriaResponse.
    /// </summary>
    public sealed class CategoriaQueryService : ICategoriaQueryService
    {
        private readonly ICategoriasRepository _categoriasRepository;

        public CategoriaQueryService(ICategoriasRepository categoriasRepository)
        {
            _categoriasRepository = categoriasRepository;
        }

        public async Task<Result<IEnumerable<CategoriaResponse>>> ObterTodosAsync(CancellationToken cancellationToken = default)
        {
            var resultado = await _categoriasRepository.ObterTodosAsync(cancellationToken);

            if (resultado.IsFailure || resultado.Data is null)
                return Result.Fail<IEnumerable<CategoriaResponse>>(resultado.Message, resultado.ErrorType);

            var categorias = new List<CategoriaResponse>();

            if (resultado.Data is not null)
            {
                foreach (var categoria in resultado.Data)
                {
                    categorias.Add(categoria.ToResponse());
                }
            }

            return Result.Ok<IEnumerable<CategoriaResponse>>(categorias);
        }

        public async Task<Result<IEnumerable<CategoriaResponse>>> ObterAtivasAsync(CancellationToken cancellationToken = default)
        {
            var resultado = await _categoriasRepository.ObterAtivasAsync(cancellationToken);

            if (resultado.IsFailure || resultado.Data is null)
                return Result.Fail<IEnumerable<CategoriaResponse>>(resultado.Message, resultado.ErrorType);

            var categorias = new List<CategoriaResponse>();

            foreach (var categoria in resultado.Data)
            {
                categorias.Add(categoria.ToResponse());
            }

            return Result.Ok<IEnumerable<CategoriaResponse>>(categorias);
        }

        public async Task<Result<IEnumerable<CategoriaResponse>>> ObterPorTipoAsync(TipoCategoria tipo, CancellationToken cancellationToken = default)
        {
            var resultado = await _categoriasRepository.ObterPorTipoAsync(tipo, cancellationToken);

            if (resultado.IsFailure || resultado.Data is null)
                return Result.Fail<IEnumerable<CategoriaResponse>>(resultado.Message, resultado.ErrorType);

            var categorias = new List<CategoriaResponse>();

            if (resultado.Data is not null)
            {
                foreach (var categoria in resultado.Data)
                {
                    categorias.Add(categoria.ToResponse());
                }
            }

            return Result.Ok<IEnumerable<CategoriaResponse>>(categorias);
        }

    }
}
