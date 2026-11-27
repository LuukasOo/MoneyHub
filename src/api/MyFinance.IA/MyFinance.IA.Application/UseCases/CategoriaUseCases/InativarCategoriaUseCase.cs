using MyFinance.IA.Application.DTOs.CategoriaDTO;
using MyFinance.IA.Application.Mappers;
using MyFinance.IA.Application.UseCases.Interfaces;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Interfaces;
using MyFinance.IA.Domain.Interfaces.Categorias;

namespace MyFinance.IA.Application.UseCases.CategoriaUseCases
{
    public class InativarCategoriaUseCase : IInativarCategoriaUseCase
    {
        private readonly ICategoriasRepository _categoriasRepository;
        private readonly IUnitOfWork _unitOfWork;

        public InativarCategoriaUseCase(ICategoriasRepository categoriasRepository, IUnitOfWork unitOfWork)
        {
            _categoriasRepository = categoriasRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<CategoriaResponse>> ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var categoriaResult = await _categoriasRepository.ObterPorIdAsync(id, cancellationToken);

            if (categoriaResult.IsFailure || categoriaResult.Data is null)
                return Result.Fail<CategoriaResponse>(categoriaResult.Message, categoriaResult.ErrorType);

            // O repositório chama categoria.Inativar(); se já estiver inativa, devolve falha de regra de negócio
            var resultado = await _categoriasRepository.Inativar(id, cancellationToken);

            if (resultado.IsFailure)
                return Result.Fail<CategoriaResponse>(resultado.Message, resultado.ErrorType);

            await _unitOfWork.CommitAsync(cancellationToken);

            // Mesma instância rastreada que o repositório alterou
            return Result.Ok(categoriaResult.Data.ToResponse());
        }
    }
}
