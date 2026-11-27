using MyFinance.IA.Application.Interfaces;
using MyFinance.IA.Application.UseCases.Interfaces;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Interfaces;
using MyFinance.IA.Domain.Interfaces.Metas;

namespace MyFinance.IA.Application.UseCases.MetaUseCases
{
    public class ExcluirMetaUseCase : IExcluirMetaUseCase
    {
        private const string MensagemNaoEncontrada = "Meta não encontrada.";

        private readonly IMetasRepository _metasRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsuarioAtual _usuarioAtual;

        public ExcluirMetaUseCase(IMetasRepository metasRepository, IUnitOfWork unitOfWork, IUsuarioAtual usuarioAtual)
        {
            _metasRepository = metasRepository;
            _unitOfWork = unitOfWork;
            _usuarioAtual = usuarioAtual;
        }

        public async Task<Result> ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var metaResult = await _metasRepository.ObterPorIdAsync(id, cancellationToken);

            if (metaResult.IsFailure || metaResult.Data is null)
                return Result.Fail(metaResult.Message, metaResult.ErrorType);

            // O repositório remove só pelo id: o dono é conferido aqui, antes de excluir
            if (!metaResult.Data.PertenceAo(_usuarioAtual.Id))
                return Result.Fail(MensagemNaoEncontrada, ErrorType.NotFound);

            var resultado = await _metasRepository.RemoverAsync(id, cancellationToken);

            if (resultado.IsFailure)
                return Result.Fail(resultado.Message, resultado.ErrorType);

            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Ok();
        }
    }
}
