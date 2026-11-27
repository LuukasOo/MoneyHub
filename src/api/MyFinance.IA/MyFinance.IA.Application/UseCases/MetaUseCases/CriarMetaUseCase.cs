using MyFinance.IA.Application.DTOs.MetaDTO;
using MyFinance.IA.Application.Interfaces;
using MyFinance.IA.Application.Mappers;
using MyFinance.IA.Application.UseCases.Interfaces;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Entidades;
using MyFinance.IA.Domain.Exceptions;
using MyFinance.IA.Domain.Interfaces;
using MyFinance.IA.Domain.Interfaces.Metas;

namespace MyFinance.IA.Application.UseCases.MetaUseCases
{
    public class CriarMetaUseCase : ICriarMetaUseCase
    {
        private readonly IMetasRepository _metasRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsuarioAtual _usuarioAtual;

        public CriarMetaUseCase(IMetasRepository metasRepository, IUnitOfWork unitOfWork, IUsuarioAtual usuarioAtual)
        {
            _metasRepository = metasRepository;
            _unitOfWork = unitOfWork;
            _usuarioAtual = usuarioAtual;
        }

        public async Task<Result<MetaResponse>> ExecutarAsync(CriarMetaRequest request, CancellationToken cancellationToken = default)
        {
            Meta meta;

            try
            {
                // A meta é sempre do usuário atual; a entidade valida os campos
                meta = new Meta(
                    _usuarioAtual.Id,
                    request.Nome,
                    request.Descricao,
                    request.ValorAlvo,
                    request.Prazo,
                    request.NomeIcone,
                    request.ValorGuardado ?? 0m);
            }
            catch (DomainException ex)
            {
                return Result.Fail<MetaResponse>(ex.Message, ErrorType.Validation);
            }

            var resultado = await _metasRepository.AdicionarAsync(meta, cancellationToken);

            if (resultado.IsFailure)
                return Result.Fail<MetaResponse>(resultado.Message, resultado.ErrorType);

            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Ok(meta.ToResponse(DateOnly.FromDateTime(DateTime.Today)));
        }
    }
}
