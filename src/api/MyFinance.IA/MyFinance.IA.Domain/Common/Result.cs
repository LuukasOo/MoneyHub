namespace MyFinance.IA.Common.Common
{
    public class Result
    {
        public bool Success { get; }
        public bool IsFailure => !Success;
        public string Message { get; }
        public ErrorType ErrorType { get; }

        protected Result(bool success, string message, ErrorType errorType)
        {
            if (success && errorType != ErrorType.None)
                throw new InvalidOperationException("Um resultado de sucesso não pode ter um tipo de erro.");

            if (!success && errorType == ErrorType.None)
                throw new InvalidOperationException("Um resultado de falha precisa de um tipo de erro.");

            Success = success;
            Message = message;
            ErrorType = errorType;
        }

        public static Result Ok(string message = "") => new(true, message, ErrorType.None);
        public static Result Fail(string message, ErrorType errorType = ErrorType.Internal) => new(false, message, errorType);
        public static Result<T> Ok<T>(T data, string message = "") => new(data, true, message, ErrorType.None);
        public static Result<T> Fail<T>(string message, ErrorType errorType = ErrorType.Internal) =>  new(default, false, message, errorType);
    }

    public class Result<T> : Result
    {
        public T? Data { get; }

        internal Result(T? data, bool success, string message, ErrorType errorType) : base(success, message, errorType)
        {
            Data = data;
        }
    }
}
