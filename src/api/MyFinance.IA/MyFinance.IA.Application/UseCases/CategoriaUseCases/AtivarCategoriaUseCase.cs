using MyFinance.IA.Application.DTOs.CategoriaDTO;
using MyFinance.IA.Application.Mappers;
using MyFinance.IA.Application.UseCases.Interfaces;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Enums;
using MyFinance.IA.Domain.Exceptions;
using MyFinance.IA.Domain.Interfaces;
using MyFinance.IA.Domain.Interfaces.Categorias;
using MyFinance.IA.Domain.Services.Categoria;

namespace MyFinance.IA.Application.UseCases.CategoriaUseCases
{
    public class AtivarCategoriaUseCase : IAtivarCategoriaUseCase
    {
        //PLANO CHUMBADO POR ENQUANTO FUTURAMENTE VAI TER QUE PEGAR O PLANO DO USUÁRIO E VALIDAR SE ELE PODE ATIVAR MAIS CATEGORIAS
        TipoPlano plano = TipoPlano.Basico;

        private readonly ICategoriasRepository _categoriasRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AtivarCategoriaUseCase(ICategoriasRepository categoriasRepository, IUnitOfWork unitOfWork)
        {
            _categoriasRepository = categoriasRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<CategoriaResponse>> ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var categoriaResult = await _categoriasRepository.ObterPorIdAsync(id, cancellationToken);

            if (categoriaResult.IsFailure || categoriaResult.Data is null)
                return Result.Fail<CategoriaResponse>(categoriaResult.Message, categoriaResult.ErrorType);

            var categoria = categoriaResult.Data;

            // Só conta o limite se a categoria ainda estiver inativa.
            // Se já estiver ativa, o repositório devolve "A categoria já está ativa."
            if (!categoria.Ativo)
            {
                // As categorias padrão não contam no limite do plano
                var quantidadeAtivasResult = await _categoriasRepository.ObterQuantidadePersonalizadasAtivasAsync(cancellationToken);

                if (quantidadeAtivasResult.IsFailure)
                    return Result.Fail<CategoriaResponse>(quantidadeAtivasResult.Message, quantidadeAtivasResult.ErrorType);

                try
                {
                    CategoriaPlanoService.ValidarQuantidadeCategoriasAtivasPorPlano(plano, quantidadeAtivasResult.Data);
                }
                catch (DomainException ex)
                {
                    return Result.Fail<CategoriaResponse>(ex.Message, ErrorType.Business);
                }
            }

            var resultado = await _categoriasRepository.Ativar(id, cancellationToken);

            if (resultado.IsFailure)
                return Result.Fail<CategoriaResponse>(resultado.Message, resultado.ErrorType);

            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Ok(categoria.ToResponse());
        }
    }
}
