using MyFinance.IA.Application.Interfaces;

namespace MyFinance.IA.Api.Services
{
    /// <summary>
    /// PROVISÓRIO: a API ainda não tem autenticação, então todas as requisições usam o mesmo usuário.
    /// TODO: quando houver login, trocar por uma implementação que lê o Id das claims do HttpContext.
    /// O Id nunca deve vir do corpo ou de um header enviado pelo frontend.
    /// </summary>
    public sealed class UsuarioAtualDesenvolvimento : IUsuarioAtual
    {
        public static readonly Guid IdUsuarioDesenvolvimento = Guid.Parse("00000000-0000-0000-0000-000000000001");

        public Guid Id => IdUsuarioDesenvolvimento;
    }
}
