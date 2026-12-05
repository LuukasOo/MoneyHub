using Microsoft.Extensions.Options;
using MoneyHub.IA.Worker.Configuration;

namespace MoneyHub.IA.Worker.Services
{
    /// <summary>
    /// Decide se pode haver envio agora: dentro do horário permitido, respeitando o intervalo mínimo
    /// desde o último envio (60 / MensagensPorHora minutos) e sem ultrapassar o limite diário.
    /// </summary>
    /// <remarks>O controle fica em memória: reiniciar o worker zera a contagem do dia.</remarks>
    public sealed class ControleEnvioDiario(IOptions<AutomacaoOptions> options, TimeProvider timeProvider, ILogger<ControleEnvioDiario> logger)
    {
        // Folga para a verificação periódica (1 min) não atrasar um envio inteiro por milissegundos
        private static readonly TimeSpan Tolerancia = TimeSpan.FromSeconds(30);

        private readonly AutomacaoOptions _opcoes = options.Value;
        private readonly TimeZoneInfo _fuso = TimeZoneInfo.FindSystemTimeZoneById(options.Value.FusoHorario);

        private DateOnly _dia;
        private int _enviosNoDia;
        private DateTimeOffset? _ultimoEnvio;

        private TimeSpan IntervaloEntreEnvios => TimeSpan.FromMinutes(60.0 / _opcoes.Envio.MensagensPorHora);

        /// <summary>Reserva um envio para agora. False se fora do horário, cedo demais desde o último envio ou limite atingido.</summary>
        public bool ReservarEnvio()
        {
            var agora = TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), _fuso);
            IniciarDiaSeMudou(DateOnly.FromDateTime(agora.DateTime));

            if (!DentroDoHorario(agora) || _enviosNoDia >= _opcoes.Envio.LimiteDiario || !IntervaloCumprido(agora))
                return false;

            _ultimoEnvio = agora;
            _enviosNoDia++;

            if (_enviosNoDia == _opcoes.Envio.LimiteDiario)
                logger.LogInformation("Limite diário de {Limite} envios atingido. Envios retomam amanhã.", _opcoes.Envio.LimiteDiario);

            return true;
        }

        private void IniciarDiaSeMudou(DateOnly hoje)
        {
            if (hoje == _dia)
                return;

            _dia = hoje;
            _enviosNoDia = 0;
        }

        private bool DentroDoHorario(DateTimeOffset agora)
        {
            var (inicio, fim) = Janela(agora);
            return agora.Hour >= inicio && agora.Hour < fim;
        }

        private (int Inicio, int Fim) Janela(DateTimeOffset dia) =>
            dia.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday
                ? (_opcoes.Envio.HoraInicioFimDeSemana, _opcoes.Envio.HoraFimFimDeSemana)
                : (_opcoes.Envio.HoraInicio, _opcoes.Envio.HoraFim);

        /// <summary>
        /// Quantos envios cabem no período a partir de agora: parte do período dentro do horário de hoje dividida pelo
        /// intervalo entre envios, limitada ao que resta do limite diário.
        /// </summary>
        public int EnviosPrevistos(TimeSpan periodo)
        {
            var agora = TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), _fuso);
            IniciarDiaSeMudou(DateOnly.FromDateTime(agora.DateTime));

            var (horaInicio, horaFim) = Janela(agora);
            var inicioJanela = new DateTimeOffset(agora.Date.AddHours(horaInicio), agora.Offset);
            var fimJanela = new DateTimeOffset(agora.Date.AddHours(horaFim), agora.Offset);

            var de = agora > inicioJanela ? agora : inicioJanela;
            var ate = agora + periodo < fimJanela ? agora + periodo : fimJanela;
            if (ate <= de)
                return 0;

            var envios = (int)Math.Ceiling((ate - de) / IntervaloEntreEnvios);
            return Math.Min(envios, Math.Max(0, _opcoes.Envio.LimiteDiario - _enviosNoDia));
        }

        private bool IntervaloCumprido(DateTimeOffset agora) =>
            _ultimoEnvio is null || agora - _ultimoEnvio.Value >= IntervaloEntreEnvios - Tolerancia;
    }
}
