using MyFinance.IA.Application.DTOs.CategoriaDTO;
using MyFinance.IA.Application.Mappers;
using MyFinance.IA.Application.UseCases.Interfaces;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Exceptions;
using MyFinance.IA.Domain.Interfaces;
using MyFinance.IA.Domain.Interfaces.Categorias;

namespace MyFinance.IA.Application.UseCases.CategoriaUseCases
{
    public class AtualizarCategoriaUseCase : IAtualizarCategoriaUseCase
    {
        private readonly ICategoriasRepository _categoriasRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AtualizarCategoriaUseCase(ICategoriasRepository categoriasRepository, IUnitOfWork unitOfWork)
        {
            _categoriasRepository = categoriasRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<CategoriaResponse>> ExecutarAsync(Guid id, AtualizarCategoriaRequest request, CancellationToken cancellationToken = default)
        {
            var categoriaResult = await _categoriasRepository.ObterPorIdAsync(id, cancellationToken);

            if (categoriaResult.IsFailure || categoriaResult.Data is null)
                return Result.Fail<CategoriaResponse>(categoriaResult.Message, categoriaResult.ErrorType);

            var categoria = categoriaResult.Data;

            try
            {
                categoria.Atualizar(
                    request.Nome,
                    request.Tipo,
                    request.Cor,
                    request.LimiteMensal,
                    request.Descricao);
            }
            catch (DomainException ex)
            {
                return Result.Fail<CategoriaResponse>(ex.Message, ErrorType.Validation);
            }

            var resultado = await _categoriasRepository.AtualizarAsync(categoria, cancellationToken);

            if (resultado.IsFailure)
                return Result.Fail<CategoriaResponse>(resultado.Message, resultado.ErrorType);

            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Ok(categoria.ToResponse());
        }
    }
}
