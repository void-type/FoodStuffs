using FoodStuffs.Model.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Text.Encodings.Web;

namespace FoodStuffs.Web.Auth;

/// <summary>
/// Authenticates a request that sends an API key in the configured header.
/// </summary>
public class ApiKeyAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    AuthenticationSettings settings,
    IApiKeyStore apiKeyStore) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(settings.ApiKeyHeader, out var values))
        {
            return AuthenticateResult.NoResult();
        }

        var key = values.ToString().Trim();

        if (key.Length == 0)
        {
            return AuthenticateResult.Fail("The API key is empty.");
        }

        var identity = await apiKeyStore.FindAsync(ApiKeyGenerator.Hash(key), Context.RequestAborted);

        if (identity is null)
        {
            return AuthenticateResult.Fail("The API key isn't valid.");
        }

        var principal = AuthPrincipalFactory.CreateForApiKey(identity);

        return AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name));
    }
}
