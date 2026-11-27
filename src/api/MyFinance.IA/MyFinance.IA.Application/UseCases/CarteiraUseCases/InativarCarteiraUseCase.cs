using MyFinance.IA.Application.DTOs.CarteiraDTO;
using MyFinance.IA.Application.Interfaces;
using MyFinance.IA.Application.UseCases.Interfaces;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Entidades;
using MyFinance.IA.Domain.Interfaces;
using MyFinance.IA.Domain.Interfaces.Carteiras;

namespace MyFinance.IA.Application.UseCases.CarteiraUseCases
{
    public class InativarCarteiraUseCase : IInativarCarteiraUseCase
    {
        private const string MensagemNaoEncontrada = "Carteira não encontrada.";

        private readonly ICarteirasRepository _carteirasRepository;
        private readonly ICarteiraQueryService _carteiraQueryService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsuarioAtual _usuarioAtual;

        public InativarCarteiraUseCase(
            ICarteirasRepository carteirasRepository,
            ICarteiraQueryService carteiraQueryService,
            IUnitOfWork unitOfWork,
            IUsuarioAtual usuarioAtual)
        {
            _carteirasRepository = carteirasRepository;
            _carteiraQueryService = carteiraQueryService;
            _unitOfWork = unitOfWork;
            _usuarioAtual = usuarioAtual;
        }

        public async Task<Result<CarteiraResponse>> ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
        {
            Result<Carteira> carteiraResult = await _carteirasRepository.ObterPorIdAsync(id, cancellationToken);

            if (carteiraResult.IsFailure || carteiraResult.Data is null)
            {
                return Result.Fail<CarteiraResponse>(carteiraResult.Message, carteiraResult.ErrorType);
            }

            // Carteira de outro usuário responde como inexistente
            if (!carteiraResult.Data.PertenceAo(_usuarioAtual.Id))
            {
                return Result.Fail<CarteiraResponse>(MensagemNaoEncontrada, ErrorType.NotFound);
            }

            // O repositório chama carteira.Inativar(); se já estiver inativa, devolve falha de regra de negócio
            Result<Carteira> resultado = await _carteirasRepository.InativarAsync(id, cancellationToken);

            if (resultado.IsFailure)
            {
                return Result.Fail<CarteiraResponse>(resultado.Message, resultado.ErrorType);
            }

            await _unitOfWork.CommitAsync(cancellationToken);

            return await _carteiraQueryService.ObterPorIdAsync(id, cancellationToken);
        }
    }
}
