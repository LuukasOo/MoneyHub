namespace MoneyHub.IA.Infra.Servicos.OpenAI
{
    /// <summary>
    /// Seção "OpenAI" do appsettings. ApiKey deve vir de user-secrets ou variáveis de ambiente.
    /// </summary>
    public sealed class OpenAIOptions
    {
        public const string Secao = "OpenAI";

        public string ApiKey { get; set; } = string.Empty;

        public string Modelo { get; set; } = "gpt-6-luna";
    }
}
