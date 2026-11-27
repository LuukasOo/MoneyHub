using Microsoft.AspNetCore.Mvc;
using MyFinance.IA.Common.Common;

namespace MyFinance.IA.Api.Controllers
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
                ErrorType.Validation or ErrorType.Business => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError
            };

            return Problem(detail: result.Message, statusCode: status);
        }
    }
}
