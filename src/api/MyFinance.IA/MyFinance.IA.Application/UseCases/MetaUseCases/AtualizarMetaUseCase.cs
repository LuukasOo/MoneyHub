using MyFinance.IA.Application.DTOs.MetaDTO;
using MyFinance.IA.Application.Interfaces;
using MyFinance.IA.Application.Mappers;
using MyFinance.IA.Application.UseCases.Interfaces;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Exceptions;
using MyFinance.IA.Domain.Interfaces;
using MyFinance.IA.Domain.Interfaces.Metas;

namespace MyFinance.IA.Application.UseCases.MetaUseCases
{
    public class AtualizarMetaUseCase : IAtualizarMetaUseCase
    {
        private const string MensagemNaoEncontrada = "Meta não encontrada.";

        private readonly IMetasRepository _metasRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsuarioAtual _usuarioAtual;

        public AtualizarMetaUseCase(IMetasRepository metasRepository, IUnitOfWork unitOfWork, IUsuarioAtual usuarioAtual)
        {
            _metasRepository = metasRepository;
            _unitOfWork = unitOfWork;
            _usuarioAtual = usuarioAtual;
        }

        public async Task<Result<MetaResponse>> ExecutarAsync(Guid id, AtualizarMetaRequest request, CancellationToken cancellationToken = default)
        {
            var metaResult = await _metasRepository.ObterPorIdAsync(id, cancellationToken);

            if (metaResult.IsFailure || metaResult.Data is null)
                return Result.Fail<MetaResponse>(metaResult.Message, metaResult.ErrorType);

            var meta = metaResult.Data;

            // Meta de outro usuário responde como inexistente
            if (!meta.PertenceAo(_usuarioAtual.Id))
                return Result.Fail<MetaResponse>(MensagemNaoEncontrada, ErrorType.NotFound);

            try
            {
                // Id, UsuarioId e DataCriacao são preservados pela entidade
                meta.Atualizar(
                    request.Nome,
                    request.Descricao,
                    request.ValorAlvo,
                    request.ValorGuardado,
                    request.Prazo,
                    request.NomeIcone);
            }
            catch (DomainException ex)
            {
                return Result.Fail<MetaResponse>(ex.Message, ErrorType.Validation);
            }

            var resultado = await _metasRepository.AtualizarAsync(meta, cancellationToken);

            if (resultado.IsFailure)
                return Result.Fail<MetaResponse>(resultado.Message, resultado.ErrorType);

            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Ok(meta.ToResponse(DateOnly.FromDateTime(DateTime.Today)));
        }
    }
}
