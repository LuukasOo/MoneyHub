using MyFinance.IA.Application.DTOs.CategoriaDTO;
using MyFinance.IA.Application.Mappers;
using MyFinance.IA.Application.UseCases.Interfaces;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Entidades;
using MyFinance.IA.Domain.Enums;
using MyFinance.IA.Domain.Interfaces;
using MyFinance.IA.Domain.Interfaces.Categorias;
using MyFinance.IA.Domain.Services.Categoria;

namespace MyFinance.IA.Application.UseCases.CategoriaUseCases
{
    public class CriarCategoriaUseCase : ICriarCategoriaUseCase
    {
        //PLANO CHUMBADO POR ENQUANTO FUTURAMENTE VAI TER QUE PEGAR O PLANO DO USUÁRIO E VALIDAR SE ELE PODE CRIAR MAIS CATEGORIAS
        TipoPlano plano = TipoPlano.Basico;

        private readonly ICategoriasRepository _categoriasRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CriarCategoriaUseCase(ICategoriasRepository categoriasRepository, IUnitOfWork unitOfWork)
        {
            _categoriasRepository = categoriasRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<CategoriaResponse>> ExecutarAsync(CriarCategoriaRequest request, CancellationToken cancellationToken = default)
        {
            // As categorias padrão não contam no limite do plano
            var quantidadeCategoriasCadastrada = await _categoriasRepository.ObterQuantidadePersonalizadasAsync(cancellationToken);

            CategoriaPlanoService.ValidarQuantidadeCategoriasPorPlano(plano, quantidadeCategoriasCadastrada.Data);

            var categoria = new Categoria
                (request.Nome, 
                 request.Tipo, 
                 request.Cor, 
                 request.LimiteMensal, 
                 request.Descricao);


            var resultado = await _categoriasRepository.AdicionarAsync(categoria, cancellationToken);

            if (resultado.IsFailure)
                return Result.Fail<CategoriaResponse>(resultado.Message, resultado.ErrorType);

            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Ok(categoria.ToResponse());
        }
    }
}
