namespace MoneyHub.IA.Domain.Ofertas
{
    /// <summary>
    /// Seção "ShopeeIntegration" do appsettings. AppId e PassWord devem vir de user-secrets ou variáveis de ambiente.
    /// </summary>
    public sealed class ShopeeOptions
    {
        public const string Secao = "ShopeeIntegration";

        public const int LimiteMaximoPorPagina = 50;

        public string Url { get; set; } = "https://open-api.affiliate.shopee.com.br/graphql";
        public string AppId { get; set; } = string.Empty;
        public string PassWord { get; set; } = string.Empty;

        /// <summary>Ofertas a gravar por dia:         14 horas de envio (09:00 às 23:00) x 6 mensagens (1 a cada 10 min).</summary>
                public int MetaOfertasDia { get; set; } = 84;

        /// <summary>Similaridade mínima (0 a 1, Jaccard dos tokens do nome) para considerar a oferta repetida no dia e descartá-la.</summary>
        public double SimilaridadeNomeMax { get; set; } = 0.6;

        /// <summary>Páginas consultadas no máximo por chamada da busca; a próxima chamada continua de onde parou.</summary>
        public int MaxPaginasPorBusca { get; set; } = 20;

        /// <summary>Ao passar desta página a busca recomeça da 1: em páginas altas a Shopee repete os mesmos produtos.</summary>
        public int PaginaMaxima { get; set; } = 100;

        public decimal PrecoMin { get; set; } = 15m;
        public decimal PrecoMax { get; set; } = 80m;

        /// <summary>Fração: 0.15 = 15%.</summary>
        public decimal ComissaoMin { get; set; } = 0.15m;

        public long VendasMin { get; set; } = 2000;
        public decimal NotaMin { get; set; } = 4.8m;
    }
}
