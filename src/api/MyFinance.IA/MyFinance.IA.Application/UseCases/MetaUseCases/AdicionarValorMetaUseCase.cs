using MyFinance.IA.Application.DTOs.MetaDTO;
using MyFinance.IA.Application.Interfaces;
using MyFinance.IA.Application.Mappers;
using MyFinance.IA.Application.UseCases.Interfaces;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Interfaces;
using MyFinance.IA.Domain.Interfaces.Metas;

namespace MyFinance.IA.Application.UseCases.MetaUseCases
{
    /// <summary>
    /// Botão "Adicionar valor" do card: soma um valor ao que já está guardado na meta.
    /// </summary>
    public class AdicionarValorMetaUseCase : IAdicionarValorMetaUseCase
    {
        private const string MensagemNaoEncontrada = "Meta não encontrada.";

        private readonly IMetasRepository _metasRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsuarioAtual _usuarioAtual;

        public AdicionarValorMetaUseCase(IMetasRepository metasRepository, IUnitOfWork unitOfWork, IUsuarioAtual usuarioAtual)
        {
            _metasRepository = metasRepository;
            _unitOfWork = unitOfWork;
            _usuarioAtual = usuarioAtual;
        }

        public async Task<Result<MetaResponse>> ExecutarAsync(Guid id, AdicionarValorMetaRequest request, CancellationToken cancellationToken = default)
        {
            var metaResult = await _metasRepository.ObterPorIdAsync(id, cancellationToken);

            if (metaResult.IsFailure || metaResult.Data is null)
                return Result.Fail<MetaResponse>(metaResult.Message, metaResult.ErrorType);

            // O repositório busca só pelo id: o dono é conferido aqui, antes de alterar
            if (!metaResult.Data.PertenceAo(_usuarioAtual.Id))
                return Result.Fail<MetaResponse>(MensagemNaoEncontrada, ErrorType.NotFound);

            // O repositório chama meta.AdicionarAporte(); valor inválido volta como falha de regra de negócio
            var resultado = await _metasRepository.AportarAsync(id, request.Valor, cancellationToken);

            if (resultado.IsFailure || resultado.Data is null)
                return Result.Fail<MetaResponse>(resultado.Message, resultado.ErrorType);

            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Ok(resultado.Data.ToResponse(DateOnly.FromDateTime(DateTime.Today)));
        }
    }
}
