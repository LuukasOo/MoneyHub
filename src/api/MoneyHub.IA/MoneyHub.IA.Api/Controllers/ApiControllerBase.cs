using Microsoft.AspNetCore.Mvc;
using MoneyHub.IA.Domain.Common;

namespace MoneyHub.IA.Api.Controllers
{
    /// <summary>
    /// Converte o Result da Application na resposta HTTP correspondente
    /// </summary>
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected IActionResult Falha(Result result)
        {
            var status = result.ErrorType switch
            {
                ErrorType.Validation or ErrorType.BusinessRule => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.ExternalService or ErrorType.Network => StatusCodes.Status502BadGateway,
                _ => StatusCodes.Status500InternalServerError
            };

            return Problem(detail: result.Message, statusCode: status);
        }
    }
}