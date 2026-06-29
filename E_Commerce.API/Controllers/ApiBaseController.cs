using E_Commerce.Application.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [ApiController]

    [Route("api/[controller]")]
    public class ApiBaseController : ControllerBase
    {
        public static ActionResult<T> ToActionResult<T>(Result result)
        {
            if (result.IsSuccess)
            {
                return new ObjectResult(result);
            }
            else
            {
                return ToProblem(result.Errors);
            }
        }
        public static ActionResult<T> ToActionResult<T>(Result<T> result)
        {
            if (result.IsSuccess)
            {
                return new ObjectResult(result.Data);
            }
            else
            {
                return ToProblem(result.Errors);
            }
        }

        protected static ObjectResult ToProblem(IReadOnlyList<Error> errors)
        {
            var firstError = errors[0];
            var statuscode = firstError.ErrorTyp switch
            {

                ErrorType.NotFound => StatusCodes.Status404NotFound,

                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.Confilct => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError,

            };

            var problems = new ProblemDetails()
            {
                Status = statuscode,
                Detail = firstError.Description,
                Title = firstError.Code,
                Extensions = { ["Errors"] = errors }


            };

            return new ObjectResult(problems) { StatusCode = statuscode };

        }
    }
}
