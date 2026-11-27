using MyFinance.IA.Application.DTOs.CarteiraDTO;
using MyFinance.IA.Application.Interfaces;
using MyFinance.IA.Application.UseCases.Interfaces;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Entidades;
using MyFinance.IA.Domain.Exceptions;
using MyFinance.IA.Domain.Interfaces;
using MyFinance.IA.Domain.Interfaces.Carteiras;

namespace MyFinance.IA.Application.UseCases.CarteiraUseCases
{
    /// <summary>
    /// Edição dos dados cadastrais. Tipo e saldo não mudam aqui.
    /// </summary>
    public class AtualizarCarteiraUseCase : IAtualizarCarteiraUseCase
    {
        private const string MensagemNaoEncontrada = "Carteira não encontrada.";

        private readonly ICarteirasRepository _carteirasRepository;
        private readonly ICarteiraQueryService _carteiraQueryService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsuarioAtual _usuarioAtual;

        public AtualizarCarteiraUseCase(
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

        public async Task<Result<CarteiraResponse>> ExecutarAsync(Guid id, AtualizarCarteiraRequest request, CancellationToken cancellationToken = default)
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

            try
            {
                // A entidade valida os campos conforme o tipo da carteira
                carteira.Atualizar(
                    request.Nome,
                    request.Instituicao,
                    request.Agencia,
                    request.NumeroConta);
            }
            catch (DomainException ex)
            {
                return Result.Fail<CarteiraResponse>(ex.Message, ErrorType.Validation);
            }

            Result<Carteira> resultado = await _carteirasRepository.AtualizarAsync(carteira, cancellationToken);

            if (resultado.IsFailure)
            {
                return Result.Fail<CarteiraResponse>(resultado.Message, resultado.ErrorType);
            }

            await _unitOfWork.CommitAsync(cancellationToken);

            return await _carteiraQueryService.ObterPorIdAsync(carteira.Id, cancellationToken);
        }
    }
}
