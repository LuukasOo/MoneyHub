using MyFinance.IA.Application.DTOs.CategoriaDTO;
using MyFinance.IA.Application.Mappers;
using MyFinance.IA.Application.UseCases.Interfaces;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Entidades;
using MyFinance.IA.Domain.Enums;
using MyFinance.IA.Domain.Interfaces;
using MyFinance.IA.Domain.Interfaces.Categorias;

namespace MyFinance.IA.Application.UseCases.CategoriaUseCases
{
    /// <summary>
    /// Garante que exista exatamente uma categoria padrão de despesa e uma de receita.
    /// Hoje roda na inicialização da API; quando existir usuário, roda na criação da estrutura financeira dele.
    /// </summary>
    public class GarantirCategoriasPadraoUseCase : IGarantirCategoriasPadraoUseCase
    {
        private static readonly TipoCategoria[] TiposPadrao = [TipoCategoria.Despesa, TipoCategoria.Receita];

        private readonly ICategoriasRepository _categoriasRepository;
        private readonly IUnitOfWork _unitOfWork;

        public GarantirCategoriasPadraoUseCase(ICategoriasRepository categoriasRepository, IUnitOfWork unitOfWork)
        {
            _categoriasRepository = categoriasRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<IEnumerable<CategoriaResponse>>> ExecutarAsync(CancellationToken cancellationToken = default)
        {
            var categoriasPadrao = new List<Categoria>();
            var criouAlguma = false;

            foreach (var tipo in TiposPadrao)
            {
                var existenteResult = await _categoriasRepository.ObterPadraoPorTipoAsync(tipo, cancellationToken);

                if (existenteResult.Success && existenteResult.Data is not null)
                {
                    categoriasPadrao.Add(existenteResult.Data);
                    continue;
                }

                // Qualquer falha diferente de "não existe" interrompe (ex.: erro de banco)
                if (existenteResult.ErrorType != ErrorType.NotFound)
                    return Result.Fail<IEnumerable<CategoriaResponse>>(existenteResult.Message, existenteResult.ErrorType);

                var novaCategoria = Categoria.CriarPadrao(tipo);

                var adicionarResult = await _categoriasRepository.AdicionarAsync(novaCategoria, cancellationToken);

                if (adicionarResult.IsFailure)
                    return Result.Fail<IEnumerable<CategoriaResponse>>(adicionarResult.Message, adicionarResult.ErrorType);

                categoriasPadrao.Add(novaCategoria);
                criouAlguma = true;
            }

            // O índice único (Tipo onde EhPadrao) barra duplicidade mesmo em chamadas simultâneas
            if (criouAlguma)
                await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Ok(categoriasPadrao.ToResponse());
        }
    }
}
