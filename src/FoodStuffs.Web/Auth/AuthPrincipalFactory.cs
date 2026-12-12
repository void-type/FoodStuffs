using FoodStuffs.Model.Auth;
using System.Security.Claims;

namespace FoodStuffs.Web.Auth;

public static class AuthPrincipalFactory
{
    public static ClaimsPrincipal CreateForUser(AuthUser user)
    {
        var identity = CreateIdentity(AuthConstants.Schemes.Cookie, user.Email, user.Roles, AuthConstants.Methods.User);

        identity.AddClaim(new Claim(ClaimTypes.Email, user.Email));

        if (!string.IsNullOrWhiteSpace(user.DisplayName))
        {
            identity.AddClaim(new Claim(AuthConstants.Claims.DisplayName, user.DisplayName));
        }

        return new ClaimsPrincipal(identity);
    }

    public static ClaimsPrincipal CreateForApiKey(ApiKeyIdentity key)
    {
        return new ClaimsPrincipal(CreateIdentity(AuthConstants.Schemes.ApiKey, $"apikey:{key.Name}", key.Roles, AuthConstants.Methods.ApiKey));
    }

    public static ClaimsPrincipal CreateForDisabled(string email, IEnumerable<string> roles)
    {
        return new ClaimsPrincipal(CreateIdentity(AuthConstants.Schemes.Disabled, email, roles, AuthConstants.Methods.Disabled));
    }

    private static ClaimsIdentity CreateIdentity(string authenticationType, string name, IEnumerable<string> roles, string method)
    {
        var identity = new ClaimsIdentity(authenticationType, ClaimTypes.Name, ClaimTypes.Role);

        identity.AddClaim(new Claim(ClaimTypes.Name, name));
        identity.AddClaim(new Claim(AuthConstants.Claims.Method, method));
        identity.AddClaims(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        return identity;
    }
}
