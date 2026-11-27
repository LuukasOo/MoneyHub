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
    public class CriarCarteiraUseCase : ICriarCarteiraUseCase
    {
        //PLANO CHUMBADO POR ENQUANTO FUTURAMENTE VAI TER QUE PEGAR O PLANO DO USUÁRIO E VALIDAR SE ELE PODE CRIAR MAIS CARTEIRAS
        TipoPlano plano = TipoPlano.Basico;

        private readonly ICarteirasRepository _carteirasRepository;
        private readonly ICarteiraQueryService _carteiraQueryService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsuarioAtual _usuarioAtual;

        public CriarCarteiraUseCase(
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

        public async Task<Result<CarteiraResponse>> ExecutarAsync(CriarCarteiraRequest request, CancellationToken cancellationToken = default)
        {
            // 1. Limite do plano: conta todas as carteiras do usuário, de qualquer tipo, inclusive as inativas
            Result<int> quantidadeResult = await _carteirasRepository.ObterQuantidadePorUsuarioAsync(_usuarioAtual.Id, cancellationToken);

            if (quantidadeResult.IsFailure)
            {
                return Result.Fail<CarteiraResponse>(quantidadeResult.Message, quantidadeResult.ErrorType);
            }

            try
            {
                CarteiraPlanoService.ValidarQuantidadeCarteirasPorPlano(plano, quantidadeResult.Data);
            }
            catch (DomainException ex)
            {
                return Result.Fail<CarteiraResponse>(ex.Message, ErrorType.Business);
            }

            // 2. A carteira é sempre do usuário atual; a entidade valida os campos conforme o tipo
            Carteira carteira;

            try
            {
                decimal saldoInicial = request.SaldoInicial ?? 0m;

                carteira = new Carteira(
                    _usuarioAtual.Id,
                    request.Nome,
                    request.Tipo,
                    request.Instituicao,
                    request.Agencia,
                    request.NumeroConta,
                    saldoInicial);
            }
            catch (DomainException ex)
            {
                return Result.Fail<CarteiraResponse>(ex.Message, ErrorType.Validation);
            }

            // 3. Grava
            Result<Carteira> resultado = await _carteirasRepository.AdicionarAsync(carteira, cancellationToken);

            if (resultado.IsFailure)
            {
                return Result.Fail<CarteiraResponse>(resultado.Message, resultado.ErrorType);
            }

            await _unitOfWork.CommitAsync(cancellationToken);

            // 4. Devolve o card já com a participação recalculada
            return await _carteiraQueryService.ObterPorIdAsync(carteira.Id, cancellationToken);
        }
    }
}
