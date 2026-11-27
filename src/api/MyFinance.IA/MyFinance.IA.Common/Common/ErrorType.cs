namespace MyFinance.IA.Common.Common
{
    public enum ErrorType
    {
        None = 0,

        //Entrada e validação
        Validation = 1,

        //Consulta
        NotFound = 2,

        //Regras de negócio
        BusinessRule = 3,
        Conflict = 4,

        //Segurança
        Unauthorized = 5,
        Forbidden = 6,

        //Infraestrutura
        Network = 7,
        Database = 8,
        ExternalService = 9,

        //Sistema
        Internal = 10
    }
}
