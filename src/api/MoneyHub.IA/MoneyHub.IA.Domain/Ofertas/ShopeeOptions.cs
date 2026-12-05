namespace MoneyHub.IA.Domain.Ofertas
{
    /// <summary>
    /// Seção "ShopeeIntegration" do appsettings. AppId e PassWord devem vir de user-secrets ou variáveis de ambiente.
    /// </summary>
    public sealed class ShopeeOptions
    {
        public const string Secao = "ShopeeIntegration";

        public const int LimiteMaximoPorPagina = 50;

        /// <summary>Valor gravado em ofertas_salvas.categoria_id para as ofertas vindas da busca na Shopee.</summary>
        public const int CategoriaShopee = 2;

        public string Url { get; set; } = "https://open-api.affiliate.shopee.com.br/graphql";
        public string AppId { get; set; } = string.Empty;
        public string PassWord { get; set; } = string.Empty;

        /// <summary>Ofertas a gravar por dia: 16 horas de envio (07:00 às 23:00) x 12 mensagens (1 a cada 5 min).</summary>
        public int MetaOfertasDia { get; set; } = 192;

        /// <summary>Máximo de páginas da Shopee consultadas em uma busca, para não varrer o catálogo se os filtros aprovarem pouco.</summary>
        public int MaxPaginasPorBusca { get; set; } = 10;

        /// <summary>Similaridade mínima (0 a 1, Jaccard dos tokens do nome) para considerar a oferta repetida no dia e descartá-la.</summary>
        public double SimilaridadeNomeMax { get; set; } = 0.6;

        /// <summary>Máximo de ofertas natalinas (natal, pisca pisca, guirlanda...) gravadas por dia; as demais são descartadas.</summary>
        public int MaxOfertasNatalDia { get; set; } = 5;

        public decimal PrecoMin { get; set; } = 15m;
        public decimal PrecoMax { get; set; } = 200m;

        /// <summary>Comissão mínima em reais (campo commission da Shopee).</summary>
        public decimal ComissaoMin { get; set; } = 1.50m;

        public long VendasMin { get; set; } = 1000;
        public decimal NotaMin { get; set; } = 4.6m;
    }
}
