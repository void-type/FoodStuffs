using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Text.Encodings.Web;
using VoidCore.AspNet.Auth;

namespace FoodStuffs.Web.Auth;

/// <summary>
/// Authenticates every request as the configured user with every role. Only used when authentication is explicitly disabled, for local development and tests.
/// </summary>
public class DisabledAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    AuthenticationSettings settings,
    AuthorizationSettings authorizationSettings) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var roles = authorizationSettings.Policies.Values.SelectMany(r => r).Distinct(StringComparer.Ordinal);
        var principal = AuthPrincipalFactory.CreateForDisabled(settings.DisabledUserEmail, roles);

        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name)));
    }
}
