using MyFinance.IA.Application.DTOs.MetaDTO;
using MyFinance.IA.Application.Interfaces;
using MyFinance.IA.Application.Mappers;
using MyFinance.IA.Common.Common;
using MyFinance.IA.Domain.Entidades;
using MyFinance.IA.Domain.Interfaces.Metas;
using MyFinance.IA.Domain.Services.Metas;

namespace MyFinance.IA.Application.Services
{
    /// <summary>
    /// Consultas de meta sem regra de negócio: busca as metas do usuário atual e mapeia para MetaResponse.
    /// </summary>
    public sealed class MetaQueryService : IMetaQueryService
    {
        private const string MensagemNaoEncontrada = "Meta não encontrada.";

        private readonly IMetasRepository _metasRepository;
        private readonly IUsuarioAtual _usuarioAtual;

        public MetaQueryService(IMetasRepository metasRepository, IUsuarioAtual usuarioAtual)
        {
            _metasRepository = metasRepository;
            _usuarioAtual = usuarioAtual;
        }

        public async Task<Result<IEnumerable<MetaResponse>>> ObterMetasDoUsuarioAsync(CancellationToken cancellationToken = default)
        {
            var resultado = await _metasRepository.ObterPorUsuarioAsync(_usuarioAtual.Id, cancellationToken);

            if (resultado.IsFailure || resultado.Data is null)
                return Result.Fail<IEnumerable<MetaResponse>>(resultado.Message, resultado.ErrorType);

            return Result.Ok(resultado.Data.ToResponse(Hoje()));
        }

        public async Task<Result<MetaResponse>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var resultado = await _metasRepository.ObterPorIdAsync(id, cancellationToken);

            if (resultado.IsFailure || resultado.Data is null)
                return Result.Fail<MetaResponse>(resultado.Message, resultado.ErrorType);

            // Meta de outro usuário responde como inexistente, sem revelar que existe
            if (!resultado.Data.PertenceAo(_usuarioAtual.Id))
                return Result.Fail<MetaResponse>(MensagemNaoEncontrada, ErrorType.NotFound);

            return Result.Ok(resultado.Data.ToResponse(Hoje()));
        }

        public async Task<Result<ResumoMetasResponse>> ObterResumoAsync(CancellationToken cancellationToken = default)
        {
            Result<IEnumerable<Meta>> resultado = await _metasRepository.ObterPorUsuarioAsync(_usuarioAtual.Id, cancellationToken);

            // O repositório responde NotFound quando não há metas; para o resumo isso é tudo zerado
            if (resultado.ErrorType == ErrorType.NotFound)
            {
                ResumoMetas resumoVazio = ResumoMetas.Vazio();
                return Result.Ok(resumoVazio.ToResponse());
            }

            if (resultado.IsFailure || resultado.Data is null)
            {
                return Result.Fail<ResumoMetasResponse>(resultado.Message, resultado.ErrorType);
            }

            ResumoMetas resumo = ResumoMetas.Calcular(resultado.Data);

            return Result.Ok(resumo.ToResponse());
        }

        private static DateOnly Hoje() => DateOnly.FromDateTime(DateTime.Today);
    }
}
