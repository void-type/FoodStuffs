using Microsoft.AspNetCore.Mvc;

namespace FoodStuffs.Web.Controllers.Api;

/// <summary>
/// Base for API controllers. [ApiController] infers parameter binding sources, returns ProblemDetails for requests that can't be
/// bound, and is what gives an unhandled exception in a controller its problem+json body in VoidCore 18.
/// </summary>
[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
}
