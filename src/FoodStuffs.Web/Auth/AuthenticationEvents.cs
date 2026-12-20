using FoodStuffs.Model.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;

namespace FoodStuffs.Web.Auth;

/// <summary>
/// Connects the provider's sign-in to the app's user list. The provider proves who someone is and the user list decides whether they have access.
/// </summary>
public static partial class AuthenticationEvents
{
    /// <summary>
    /// The TempData key for the email that the denied page shows.
    /// </summary>
    public const string DeniedEmailKey = "DeniedEmail";

    private const string LoggerCategory = "FoodStuffs.Web.Auth";
    private const string SubjectClaim = "sub";
    private const string EmailVerifiedClaim = "email_verified";
    private const string PromptItem = "prompt";

    private static readonly string[] _allowedRequestedPrompts = ["select_account", "login"];

    public static OpenIdConnectEvents CreateOidcEvents(AuthenticationSettings settings)
    {
        return new OpenIdConnectEvents
        {
            OnRedirectToIdentityProvider = context => OnRedirectToIdentityProvider(context, settings),
            OnTokenValidated = context => OnTokenValidated(context, settings),
            OnRemoteFailure = OnRemoteFailure,
        };
    }

    /// <summary>
    /// The sign-in link can ask the provider to pick an account, so someone who was denied can try another.
    /// </summary>
    public static void RequestPrompt(AuthenticationProperties properties, string? prompt)
    {
        if (prompt is not null && _allowedRequestedPrompts.Contains(prompt, StringComparer.Ordinal))
        {
            properties.Items[PromptItem] = prompt;
        }
    }

    public static async Task ValidateCookiePrincipalAsync(CookieValidatePrincipalContext context, AuthenticationSettings settings)
    {
        var email = context.Principal?.FindFirstValue(ClaimTypes.Email);

        if (string.IsNullOrWhiteSpace(email))
        {
            await RejectAsync(context);
            return;
        }

        var services = context.HttpContext.RequestServices;
        var user = await FindUserAsync(services, settings, email, context.HttpContext.RequestAborted);

        if (user is null)
        {
            await RejectAsync(context);
            return;
        }

        // Rebuilding from the user list picks up changes like new roles without the person signing in again.
        context.ReplacePrincipal(AuthPrincipalFactory.CreateForUser(user));
    }

    /// <summary>
    /// Look up a user for an ongoing session, at most once per refresh interval per user instead of on every call.
    /// </summary>
    public static async Task<AuthUser?> FindUserAsync(IServiceProvider services, AuthenticationSettings settings, string email, CancellationToken cancellationToken)
    {
        var store = services.GetRequiredService<IAuthUserStore>();

        if (settings.UserRefreshInterval <= TimeSpan.Zero)
        {
            return await store.FindAsync(email, cancellationToken);
        }

        var cache = services.GetRequiredService<IMemoryCache>();
        var cacheKey = $"auth-user:{email}";

        if (cache.TryGetValue(cacheKey, out AuthUser? cachedUser))
        {
            return cachedUser;
        }

        var user = await store.FindAsync(email, cancellationToken);

        // A missing user isn't cached. Otherwise someone who was just added back would sign in and be rejected until the entry expired.
        if (user is not null)
        {
            cache.Set(cacheKey, user, settings.UserRefreshInterval);
        }

        return user;
    }

    private static Task OnRedirectToIdentityProvider(RedirectContext context, AuthenticationSettings settings)
    {
        if (context.Properties.Items.TryGetValue(PromptItem, out var prompt) && !string.IsNullOrWhiteSpace(prompt))
        {
            context.ProtocolMessage.Prompt = prompt;
        }
        else if (!string.IsNullOrWhiteSpace(settings.Prompt))
        {
            context.ProtocolMessage.Prompt = settings.Prompt;
        }

        return Task.CompletedTask;
    }

    private static async Task OnTokenValidated(TokenValidatedContext context, AuthenticationSettings settings)
    {
        var services = context.HttpContext.RequestServices;
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(LoggerCategory);
        var principal = context.Principal;

        var email = principal?.FindFirstValue(settings.EmailClaim);
        var subject = principal?.FindFirstValue(SubjectClaim);
        var issuer = context.SecurityToken.Issuer;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(subject))
        {
            LogMissingClaims(logger, settings.EmailClaim);
            Deny(context, email);
            return;
        }

        var isVerified = bool.TryParse(principal?.FindFirstValue(EmailVerifiedClaim), out var verified) && verified;

        if (settings.RequireVerifiedEmail && !isVerified)
        {
            LogUnverifiedEmail(logger, email);
            Deny(context, email);
            return;
        }

        var displayName = principal?.FindFirstValue(settings.NameClaim);

        var user = await services.GetRequiredService<IAuthUserStore>()
            .SignInAsync(new ExternalLogin(issuer, subject, email, displayName), context.HttpContext.RequestAborted);

        if (user is null)
        {
            LogNotAllowed(logger, email);
            Deny(context, email);
            return;
        }

        LogSignedIn(logger, user.Email);
        context.Principal = AuthPrincipalFactory.CreateForUser(user);

        // Persistent user logins across browser sessions
        context.Properties!.IsPersistent = true;
    }

    private static Task OnRemoteFailure(RemoteFailureContext context)
    {
        var logger = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(LoggerCategory);
        LogRemoteFailure(logger, context.Failure);

        context.Response.Redirect(AuthConstants.Paths.Failed);
        context.HandleResponse();

        return Task.CompletedTask;
    }

    private static void Deny(TokenValidatedContext context, string? email)
    {
        // TempData is an encrypted cookie. In the URL, anyone could make a link that shows their own text on the denied page.
        var tempData = context.HttpContext.RequestServices.GetRequiredService<ITempDataDictionaryFactory>().GetTempData(context.HttpContext);
        tempData[DeniedEmailKey] = email;
        tempData.Save();

        context.Response.Redirect(AuthConstants.Paths.Denied);
        context.HandleResponse();
    }

    private static async Task RejectAsync(CookieValidatePrincipalContext context)
    {
        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync(AuthConstants.Schemes.Cookie);
    }

    [LoggerMessage(0, LogLevel.Warning, "Sign-in rejected because the provider didn't send the {EmailClaim} and sub claims.")]
    private static partial void LogMissingClaims(ILogger logger, string emailClaim);

    [LoggerMessage(1, LogLevel.Warning, "Sign-in rejected for {Email} because the provider hasn't verified the email.")]
    private static partial void LogUnverifiedEmail(ILogger logger, string email);

    [LoggerMessage(2, LogLevel.Warning, "Sign-in rejected for {Email} because they aren't on the user list or are bound to another account.")]
    private static partial void LogNotAllowed(ILogger logger, string email);

    [LoggerMessage(3, LogLevel.Information, "{Email} signed in.")]
    private static partial void LogSignedIn(ILogger logger, string email);

    [LoggerMessage(4, LogLevel.Warning, "Sign-in with the provider failed.")]
    private static partial void LogRemoteFailure(ILogger logger, Exception? exception);
}
