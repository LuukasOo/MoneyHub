using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyFinance.IA.Domain.Exceptions;

namespace MyFinance.IA.Api.Handlers
{
    /// <summary>
    /// Converte violações de regra de negócio (DomainException) em 422 com ProblemDetails.
    /// Demais exceções seguem para o tratamento padrão (500).
    /// </summary>
    public sealed class DomainExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is not DomainException domainException)
                return false;

            httpContext.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;

            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status422UnprocessableEntity,
                    Title = "Regra de negócio violada.",
                    Detail = domainException.Message,
                    Instance = httpContext.Request.Path
                }
            });
        }
    }
}
