using Microsoft.AspNetCore.Mvc;

namespace FoodStuffs.Web.Controllers.Api;

/// <summary>
/// Base for API controllers. [ApiController] infers parameter binding sources, returns ProblemDetails for requests that can't be
/// bound, and is what gives an unhandled exception in a controller its problem+json body in VoidCore 18.
/// </summary>
[ApiController]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError, "application/problem+json")]
public abstract class ApiControllerBase : ControllerBase
{
}
