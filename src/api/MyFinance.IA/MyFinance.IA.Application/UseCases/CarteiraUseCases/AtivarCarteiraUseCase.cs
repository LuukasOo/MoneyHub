using MyFinance.IA.Application.DTOs.CarteiraDTO;
using MyFinance.IA.Application.Interfaces;
using MyFinance.IA.Application.UseCases.Interfaces;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Entidades;
using MyFinance.IA.Domain.Enums;
using MyFinance.IA.Domain.Exceptions;
using MyFinance.IA.Domain.Interfaces;
using MyFinance.IA.Domain.Interfaces.Carteiras;
using MyFinance.IA.Domain.Services.Carteiras;

namespace MyFinance.IA.Application.UseCases.CarteiraUseCases
{
    public class AtivarCarteiraUseCase : IAtivarCarteiraUseCase
    {
        //PLANO CHUMBADO POR ENQUANTO FUTURAMENTE VAI TER QUE PEGAR O PLANO DO USUÁRIO E VALIDAR SE ELE PODE ATIVAR MAIS CARTEIRAS
        TipoPlano plano = TipoPlano.Basico;

        private const string MensagemNaoEncontrada = "Carteira não encontrada.";

        private readonly ICarteirasRepository _carteirasRepository;
        private readonly ICarteiraQueryService _carteiraQueryService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsuarioAtual _usuarioAtual;

        public AtivarCarteiraUseCase(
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

            Carteira carteira = carteiraResult.Data;

            // Carteira de outro usuário responde como inexistente
            if (!carteira.PertenceAo(_usuarioAtual.Id))
            {
                return Result.Fail<CarteiraResponse>(MensagemNaoEncontrada, ErrorType.NotFound);
            }

            // Só confere o limite se a carteira ainda estiver inativa.
            // Se já estiver ativa, o repositório devolve "A carteira já está ativa."
            if (!carteira.Ativo)
            {
                Result<int> quantidadeAtivasResult = await _carteirasRepository.ObterQuantidadeAtivasPorUsuarioAsync(_usuarioAtual.Id, cancellationToken);

                if (quantidadeAtivasResult.IsFailure)
                {
                    return Result.Fail<CarteiraResponse>(quantidadeAtivasResult.Message, quantidadeAtivasResult.ErrorType);
                }

                try
                {
                    CarteiraPlanoService.ValidarQuantidadeCarteirasAtivasPorPlano(plano, quantidadeAtivasResult.Data);
                }
                catch (DomainException ex)
                {
                    return Result.Fail<CarteiraResponse>(ex.Message, ErrorType.Business);
                }
            }

            Result<Carteira> resultado = await _carteirasRepository.AtivarAsync(id, cancellationToken);

            if (resultado.IsFailure)
            {
                return Result.Fail<CarteiraResponse>(resultado.Message, resultado.ErrorType);
            }

            await _unitOfWork.CommitAsync(cancellationToken);

            return await _carteiraQueryService.ObterPorIdAsync(id, cancellationToken);
        }
    }
}
