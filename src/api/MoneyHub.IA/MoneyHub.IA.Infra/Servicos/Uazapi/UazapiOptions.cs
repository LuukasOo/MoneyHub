namespace MoneyHub.IA.Infra.Servicos.Uazapi
{
    /// <summary>
    /// Seção "Uazapi" do appsettings. Token deve vir de user-secrets ou variáveis de ambiente.
    /// </summary>
    public sealed class UazapiOptions
    {
        public const string Secao = "Uazapi";

        /// <summary>URL do servidor da instância (ex.: https://seu-subdominio.uazapi.com).</summary>
        public string BaseUrl { get; set; } = string.Empty;

        /// <summary>Token da instância, enviado no header "token".</summary>
        public string Token { get; set; } = string.Empty;
    }
}
