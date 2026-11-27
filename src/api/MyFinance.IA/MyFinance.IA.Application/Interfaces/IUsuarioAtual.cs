namespace MyFinance.IA.Application.Interfaces
{
    /// <summary>
    /// Usuário da requisição atual. Os casos de uso usam este Id, nunca um UserId vindo do corpo.
    /// </summary>
    public interface IUsuarioAtual
    {
        Guid Id { get; }
    }
}
