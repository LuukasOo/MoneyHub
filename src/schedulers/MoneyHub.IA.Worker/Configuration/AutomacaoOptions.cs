namespace MoneyHub.IA.Worker.Configuration
{
    /// <summary>Seção "Automacao" do appsettings.</summary>
    public sealed class AutomacaoOptions
    {
        public const string Secao = "Automacao";

        /// <summary>URL base da MoneyHub.IA.Api, ex.: https://localhost:7361/.</summary>
        public string ApiBaseUrl { get; set; } = string.Empty;

        /// <summary>A busca pode consultar várias páginas da Shopee em uma única chamada.</summary>
        public TimeSpan TimeoutRequisicao { get; set; } = TimeSpan.FromMinutes(5);

        /// <summary>De quanto em quanto tempo o worker verifica se há processo a executar.</summary>
        public TimeSpan IntervaloVerificacao { get; set; } = TimeSpan.FromMinutes(1);

        public string FusoHorario { get; set; } = "America/Sao_Paulo";

        public BuscaOptions Busca { get; set; } = new();

        public EnvioOptions Envio { get; set; } = new();

        public ExpurgoOptions Expurgo { get; set; } = new();
    }

    public sealed class BuscaOptions
    {
        /// <summary>De quanto em quanto tempo busca ofertas.</summary>
        public TimeSpan Intervalo { get; set; } = TimeSpan.FromHours(1);

        /// <summary>Cada busca garante ofertas pendentes para os envios previstos neste período (folga maior que o intervalo).</summary>
        public TimeSpan Horizonte { get; set; } = TimeSpan.FromHours(2);

        /// <summary>Se a busca falhar, tenta de novo após este tempo em vez de esperar o intervalo inteiro.</summary>
        public TimeSpan IntervaloRetentativa { get; set; } = TimeSpan.FromMinutes(10);
    }

    public sealed class EnvioOptions
    {
        /// <summary>Hora do primeiro envio do dia (inclusive), de segunda a sexta.</summary>
        public int HoraInicio { get; set; } = 7;

        /// <summary>Hora em que os envios param (exclusive), de segunda a sexta.</summary>
        public int HoraFim { get; set; } = 23;

        /// <summary>Hora do primeiro envio do dia (inclusive), sábado e domingo.</summary>
        public int HoraInicioFimDeSemana { get; set; } = 9;

        /// <summary>Hora em que os envios param (exclusive), sábado e domingo.</summary>
        public int HoraFimFimDeSemana { get; set; } = 23;

        /// <summary>Envios por hora; o intervalo entre envios é 60 / MensagensPorHora minutos (12 = a cada 5 min).</summary>
        public int MensagensPorHora { get; set; } = 12;

        /// <summary>(HoraFim - HoraInicio) * MensagensPorHora: 16h * 12 = 192. No fim de semana a janela menor já limita os envios.</summary>
        public int LimiteDiario { get; set; } = 192;
    }

    public sealed class ExpurgoOptions
    {
        public TimeSpan Intervalo { get; set; } = TimeSpan.FromDays(1);
    }
}
