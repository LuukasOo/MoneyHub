using MyFinance.IA.Application.DTOs.CarteiraDTO;
using MyFinance.IA.Application.Interfaces;
using MyFinance.IA.Application.Mappers;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Entidades;
using MyFinance.IA.Domain.Interfaces.Carteiras;
using MyFinance.IA.Domain.Services.Carteiras;

namespace MyFinance.IA.Application.Services
{
    /// <summary>
    /// Consultas de carteira sem regra de negócio: busca as carteiras do usuário atual
    /// e mapeia para os responses, com a participação de cada carteira no total.
    /// </summary>
    public sealed class CarteiraQueryService : ICarteiraQueryService
    {
        private const string MensagemNaoEncontrada = "Carteira não encontrada.";

        private readonly ICarteirasRepository _carteirasRepository;
        private readonly IUsuarioAtual _usuarioAtual;

        public CarteiraQueryService(ICarteirasRepository carteirasRepository, IUsuarioAtual usuarioAtual)
        {
            _carteirasRepository = carteirasRepository;
            _usuarioAtual = usuarioAtual;
        }

        public async Task<Result<IEnumerable<CarteiraResponse>>> ObterCarteirasDoUsuarioAsync(bool incluirInativas, CancellationToken cancellationToken = default)
        {
            Result<IEnumerable<Carteira>> resultado;

            if (incluirInativas)
            {
                resultado = await _carteirasRepository.ObterPorUsuarioAsync(_usuarioAtual.Id, cancellationToken);
            }
            else
            {
                resultado = await _carteirasRepository.ObterAtivasPorUsuarioAsync(_usuarioAtual.Id, cancellationToken);
            }

            if (resultado.IsFailure || resultado.Data is null)
            {
                return Result.Fail<IEnumerable<CarteiraResponse>>(resultado.Message, resultado.ErrorType);
            }

            // O resumo ignora as inativas, então a participação é sempre sobre as carteiras ativas
            ResumoCarteiras resumo = ResumoCarteiras.Calcular(resultado.Data);
            IEnumerable<CarteiraResponse> respostas = resultado.Data.ToResponse(resumo);

            return Result.Ok(respostas);
        }

        public async Task<Result<CarteiraResponse>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            Result<Carteira> carteiraResult = await _carteirasRepository.ObterPorIdAsync(id, cancellationToken);

            if (carteiraResult.IsFailure || carteiraResult.Data is null)
            {
                return Result.Fail<CarteiraResponse>(carteiraResult.Message, carteiraResult.ErrorType);
            }

            Carteira carteira = carteiraResult.Data;

            // Carteira de outro usuário responde como inexistente, sem revelar que existe
            if (!carteira.PertenceAo(_usuarioAtual.Id))
            {
                return Result.Fail<CarteiraResponse>(MensagemNaoEncontrada, ErrorType.NotFound);
            }

            Result<ResumoCarteiras> resumoResult = await CalcularResumoDoUsuarioAsync(cancellationToken);

            if (resumoResult.IsFailure || resumoResult.Data is null)
            {
                return Result.Fail<CarteiraResponse>(resumoResult.Message, resumoResult.ErrorType);
            }

            CarteiraResponse resposta = carteira.ToResponse(resumoResult.Data);

            return Result.Ok(resposta);
        }

        public async Task<Result<ResumoCarteirasResponse>> ObterResumoAsync(CancellationToken cancellationToken = default)
        {
            Result<ResumoCarteiras> resumoResult = await CalcularResumoDoUsuarioAsync(cancellationToken);

            if (resumoResult.IsFailure || resumoResult.Data is null)
            {
                return Result.Fail<ResumoCarteirasResponse>(resumoResult.Message, resumoResult.ErrorType);
            }

            ResumoCarteirasResponse resposta = resumoResult.Data.ToResponse();

            return Result.Ok(resposta);
        }

        /// <summary>
        /// Resumo das carteiras ativas do usuário: saldo total e base da participação de cada carteira.
        /// </summary>
        private async Task<Result<ResumoCarteiras>> CalcularResumoDoUsuarioAsync(CancellationToken cancellationToken)
        {
            Result<IEnumerable<Carteira>> ativasResult = await _carteirasRepository.ObterAtivasPorUsuarioAsync(_usuarioAtual.Id, cancellationToken);

            // O repositório responde NotFound quando não há carteiras ativas; para o resumo isso é tudo zerado
            if (ativasResult.ErrorType == ErrorType.NotFound)
            {
                List<Carteira> semCarteiras = new List<Carteira>();
                return Result.Ok(ResumoCarteiras.Calcular(semCarteiras));
            }

            if (ativasResult.IsFailure || ativasResult.Data is null)
            {
                return Result.Fail<ResumoCarteiras>(ativasResult.Message, ativasResult.ErrorType);
            }

            return Result.Ok(ResumoCarteiras.Calcular(ativasResult.Data));
        }
    }
}
