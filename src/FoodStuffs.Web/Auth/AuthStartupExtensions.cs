using FoodStuffs.Model.Auth;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using VoidCore.AspNet.Auth;
using VoidCore.Model.Auth;

namespace FoodStuffs.Web.Auth;

public static class AuthStartupExtensions
{
    /// <summary>
    /// Add authentication and authorization. Sign-in is OpenID Connect against any provider and is remembered with a cookie. Callers can use an
    /// API key instead. Every endpoint requires a signed-in caller unless it opts out. Needs <see cref="IAuthUserStore"/> and
    /// <see cref="IApiKeyStore"/> registered, and the antiforgery services added first (AddSpaSecurityServices).
    /// </summary>
    public static IServiceCollection AddAppAuthentication(
        this IServiceCollection services,
        IHostEnvironment environment,
        AuthenticationSettings settings,
        AuthorizationSettings authorizationSettings)
    {
        settings.Validate();

        // The handlers and controller read these, so the instances passed in are the ones registered.
        services.TryAddSingleton(settings);
        services.AddSingleton(new BootstrapUsers(settings.BootstrapEmails));
        services.TryAddSingleton(authorizationSettings);
        services.AddMemoryCache();
        services.TryAddSingleton<IUserNameFormatStrategy, EmailUserNameFormatStrategy>();

        AddAuthorization(services, authorizationSettings);
        AddApiKeyAntiforgeryBypass(services);

        if (settings.Disabled)
        {
            services.AddAuthentication(AuthConstants.Schemes.Disabled)
                .AddScheme<AuthenticationSchemeOptions, DisabledAuthenticationHandler>(AuthConstants.Schemes.Disabled, null);

            return services;
        }

        AddDataProtection(services, environment, settings);
        AddSignIn(services, environment, settings);

        return services;
    }

    /// <summary>
    /// Add each of the emails in settings to the user list if missing. Run after migrations so the first person can sign in.
    /// </summary>
    public static async Task EnsureBootstrapUsersAsync(this WebApplication app)
    {
        var settings = app.Services.GetRequiredService<AuthenticationSettings>();

        if (settings.BootstrapEmails.Count == 0)
        {
            return;
        }

        using var scope = app.Services.CreateScope();

        await scope.ServiceProvider.GetRequiredService<IAuthUserStore>()
            .EnsureUsersAsync(settings.BootstrapEmails, CancellationToken.None);
    }

    private static void AddAuthorization(IServiceCollection services, AuthorizationSettings authorizationSettings)
    {
        services.AddAuthorizationPoliciesFromSettings(authorizationSettings);

        services.AddAuthorizationBuilder()
            .AddPolicy(AuthConstants.Policies.Interactive, policy => policy
                .RequireClaim(AuthConstants.Claims.Method, AuthConstants.Methods.User, AuthConstants.Methods.Disabled));

        services.AddFallbackAuthorizationPolicy();
        services.AddApiAuthorizationStatusCodes();
        services.AddWebCurrentUserAccessor();
    }

    private static void AddDataProtection(IServiceCollection services, IHostEnvironment environment, AuthenticationSettings settings)
    {
        var dataProtection = services.AddDataProtection().SetApplicationName(environment.ApplicationName);

        if (!string.IsNullOrWhiteSpace(settings.DataProtectionKeysPath))
        {
            dataProtection.PersistKeysToFileSystem(new DirectoryInfo(settings.DataProtectionKeysPath));
        }
    }

    private static void AddSignIn(IServiceCollection services, IHostEnvironment environment, AuthenticationSettings settings)
    {
        services
            .AddAuthentication(options =>
            {
                options.DefaultScheme = AuthConstants.Schemes.Selector;
                options.DefaultChallengeScheme = AuthConstants.Schemes.Oidc;
            })
            .AddPolicyScheme(AuthConstants.Schemes.Selector, "Cookie or API key", options =>
            {
                options.ForwardDefaultSelector = context => context.Request.Headers.ContainsKey(settings.ApiKeyHeader)
                    ? AuthConstants.Schemes.ApiKey
                    : AuthConstants.Schemes.Cookie;
            })
            .AddCookie(AuthConstants.Schemes.Cookie, options =>
            {
                // Apps on different ports of the same host (localhost) share cookies, so each app needs its own name.
                options.Cookie.Name = $".{environment.ApplicationName}.Auth";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.ExpireTimeSpan = settings.SessionLifetime;
                options.SlidingExpiration = true;
                options.LoginPath = AuthConstants.Paths.Login;
                options.AccessDeniedPath = AuthConstants.Paths.Forbidden;
                options.Events.OnValidatePrincipal = context => AuthenticationEvents.ValidateCookiePrincipalAsync(context, settings);
            })
            .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(AuthConstants.Schemes.ApiKey, null)
            .AddOpenIdConnect(AuthConstants.Schemes.Oidc, options =>
            {
                options.SignInScheme = AuthConstants.Schemes.Cookie;
                options.Authority = settings.Authority;
                options.ClientId = settings.ClientId;
                options.ClientSecret = settings.ClientSecret;
                options.ResponseType = OpenIdConnectResponseType.Code;
                options.UsePkce = true;
                options.SaveTokens = false;
                options.GetClaimsFromUserInfoEndpoint = false;
                options.MapInboundClaims = false;

                options.Scope.Clear();

                foreach (var scope in settings.EffectiveScopes)
                {
                    options.Scope.Add(scope);
                }

                options.Events = AuthenticationEvents.CreateOidcEvents(settings);
            });
    }

    // The cookie is the only thing a browser sends on its own. An API key is added deliberately, so requests that use one skip the antiforgery token.
    private static void AddApiKeyAntiforgeryBypass(IServiceCollection services)
    {
        var original = services.LastOrDefault(d => d.ServiceType == typeof(IAntiforgery))
            ?? throw new InvalidOperationException("Antiforgery isn't registered. Call AddSpaSecurityServices before AddAppAuthentication.");

        services.Remove(original);

        services.AddSingleton<IAntiforgery>(provider => new ApiKeyAwareAntiforgery(CreateInnerAntiforgery(provider, original)));
    }

    private static IAntiforgery CreateInnerAntiforgery(IServiceProvider provider, ServiceDescriptor descriptor)
    {
        if (descriptor.ImplementationFactory is not null)
        {
            return (IAntiforgery)descriptor.ImplementationFactory(provider);
        }

        if (descriptor.ImplementationInstance is not null)
        {
            return (IAntiforgery)descriptor.ImplementationInstance;
        }

        return (IAntiforgery)ActivatorUtilities.CreateInstance(provider, descriptor.ImplementationType!);
    }
}
