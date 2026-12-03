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
        /// <summary>Desligada: o worker não busca ofertas na Shopee e só envia as que já estão na fila.</summary>
        public bool Ativa { get; set; } = true;

        public TimeSpan Intervalo { get; set; } = TimeSpan.FromMinutes(15);
    }

    public sealed class EnvioOptions
    {
        /// <summary>Hora do primeiro envio do dia (inclusive).</summary>
        public int HoraInicio { get; set; } = 9;

        /// <summary>Hora em que os envios param (exclusive).</summary>
        public int HoraFim { get; set; } = 22;

        /// <summary>Envios por hora; o intervalo entre envios é 60 / MensagensPorHora minutos (3 = a cada 20 min).</summary>
        public int MensagensPorHora { get; set; } = 3;

        /// <summary>(HoraFim - HoraInicio) * MensagensPorHora: 13h * 3 = 39.</summary>
        public int LimiteDiario { get; set; } = 39;
    }

    public sealed class ExpurgoOptions
    {
        public TimeSpan Intervalo { get; set; } = TimeSpan.FromDays(1);
    }
}
