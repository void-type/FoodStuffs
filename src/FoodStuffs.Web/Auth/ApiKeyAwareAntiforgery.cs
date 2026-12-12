using Microsoft.AspNetCore.Antiforgery;

namespace FoodStuffs.Web.Auth;

/// <summary>
/// Skips antiforgery validation for requests authenticated with an API key. The token protects requests a browser authenticates on its own,
/// like cookies. An API key is sent deliberately in a header, so there is nothing to forge and a script can't get a token.
/// </summary>
public sealed class ApiKeyAwareAntiforgery(IAntiforgery inner) : IAntiforgery
{
    public AntiforgeryTokenSet GetAndStoreTokens(HttpContext httpContext)
    {
        return inner.GetAndStoreTokens(httpContext);
    }

    public AntiforgeryTokenSet GetTokens(HttpContext httpContext)
    {
        return inner.GetTokens(httpContext);
    }

    public Task<bool> IsRequestValidAsync(HttpContext httpContext)
    {
        return IsApiKeyRequest(httpContext) ? Task.FromResult(true) : inner.IsRequestValidAsync(httpContext);
    }

    public Task ValidateRequestAsync(HttpContext httpContext)
    {
        return IsApiKeyRequest(httpContext) ? Task.CompletedTask : inner.ValidateRequestAsync(httpContext);
    }

    public void SetCookieTokenAndHeader(HttpContext httpContext)
    {
        inner.SetCookieTokenAndHeader(httpContext);
    }

    private static bool IsApiKeyRequest(HttpContext httpContext)
    {
        return httpContext.User.HasClaim(AuthConstants.Claims.Method, AuthConstants.Methods.ApiKey);
    }
}
