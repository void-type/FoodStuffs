using FoodStuffs.Model.Auth;
using FoodStuffs.Web.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Reflection;
using System.Security.Claims;
using VoidCore.AspNet.Auth;
using VoidCore.AspNet.Routing;
using VoidCore.AspNet.Security;
using Xunit;

namespace FoodStuffs.Test;

public class AuthenticationPipelineTests
{
    private const string ApiKey = "vk_test-key";

    [Fact]
    public async Task When_disabled_every_request_acts_as_the_configured_user()
    {
        using var client = await CreateClient(new AuthenticationSettings { Disabled = true, DisabledUserEmail = "dev@localhost" });

        var me = await client.GetAsync(new Uri("/api/auth-test/me", UriKind.Relative));
        var manage = await client.GetAsync(new Uri("/api/auth-test/manage", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        Assert.Equal("dev@localhost", await me.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, manage.StatusCode);
    }

    [Fact]
    public async Task An_anonymous_api_request_is_a_401_not_a_redirect_to_the_provider()
    {
        using var client = await CreateClient(EnabledSettings());

        var response = await client.GetAsync(new Uri("/api/auth-test/me", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task A_valid_api_key_authenticates_and_skips_the_antiforgery_token()
    {
        using var client = await CreateClient(EnabledSettings());

        var me = await Send(client, HttpMethod.Get, "/api/auth-test/me", ApiKey);
        var write = await Send(client, HttpMethod.Post, "/api/auth-test/write", ApiKey);

        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        Assert.Equal("apikey:Home Assistant", await me.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, write.StatusCode);
    }

    [Fact]
    public async Task An_invalid_api_key_is_a_401()
    {
        using var client = await CreateClient(EnabledSettings());

        var response = await Send(client, HttpMethod.Get, "/api/auth-test/me", "vk_wrong");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task An_api_key_cannot_use_endpoints_that_manage_access()
    {
        using var client = await CreateClient(EnabledSettings());

        var response = await Send(client, HttpMethod.Get, "/api/auth-test/manage", ApiKey);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task A_signed_in_person_can_manage_access_but_still_needs_the_antiforgery_token()
    {
        using var client = await CreateClient(EnabledSettings());
        var cookie = await SignIn(client, "jeff@example.com");

        var manage = await Send(client, HttpMethod.Get, "/api/auth-test/manage", cookie: cookie);
        var write = await Send(client, HttpMethod.Post, "/api/auth-test/write", cookie: cookie);

        Assert.Equal(HttpStatusCode.OK, manage.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, write.StatusCode);
    }

    [Fact]
    public async Task A_session_ends_when_the_user_is_removed_from_the_list()
    {
        var store = new FakeAuthStore();
        using var client = await CreateClient(EnabledSettings(), store);
        var cookie = await SignIn(client, "jeff@example.com");

        var before = await Send(client, HttpMethod.Get, "/api/auth-test/me", cookie: cookie);
        store.Emails.Clear();
        var after = await Send(client, HttpMethod.Get, "/api/auth-test/me", cookie: cookie);

        Assert.Equal(HttpStatusCode.OK, before.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, after.StatusCode);
    }

    [Fact]
    public async Task A_user_who_is_added_back_to_the_list_is_accepted_right_away()
    {
        var store = new FakeAuthStore();
        using var client = await CreateClient(EnabledSettings(TimeSpan.FromMinutes(1)), store);
        var cookie = await SignIn(client, "jeff@example.com");

        store.Emails.Clear();
        var removed = await Send(client, HttpMethod.Get, "/api/auth-test/me", cookie: cookie);
        store.Emails.Add("jeff@example.com");
        var addedBack = await Send(client, HttpMethod.Get, "/api/auth-test/me", cookie: cookie);

        Assert.Equal(HttpStatusCode.Unauthorized, removed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, addedBack.StatusCode);
    }

    [Fact]
    public async Task The_denied_page_shows_the_denied_email_but_not_text_from_the_url()
    {
        using var client = await CreateClient(EnabledSettings());

        var denial = await client.GetAsync(new Uri("/provider-callback?email=stranger@example.com", UriKind.Relative));
        var cookie = denial.Headers.GetValues("Set-Cookie").Single().Split(';')[0];
        var denied = await Send(client, HttpMethod.Get, "/auth/denied", cookie: cookie);
        var crafted = await client.GetAsync(new Uri("/auth/denied?email=Call-555-0100", UriKind.Relative));

        Assert.Equal("/auth/denied", denial.Headers.Location?.ToString());
        Assert.Contains("stranger@example.com", await denied.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, crafted.StatusCode);
        Assert.DoesNotContain("555-0100", await crafted.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public void Authentication_that_is_neither_configured_nor_disabled_fails_to_start()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => new AuthenticationSettings { ClientId = "id" }.Validate());

        Assert.Contains("Authority", exception.Message, StringComparison.Ordinal);
        Assert.Contains("ClientSecret", exception.Message, StringComparison.Ordinal);
        Assert.Contains("Disabled", exception.Message, StringComparison.Ordinal);
    }

    private static AuthenticationSettings EnabledSettings(TimeSpan userRefreshInterval = default)
    {
        return new AuthenticationSettings
        {
            Authority = "https://idp.example.com",
            ClientId = "id",
            ClientSecret = "secret",
            UserRefreshInterval = userRefreshInterval,
        };
    }

    private static async Task<string> SignIn(HttpClient client, string email)
    {
        var response = await client.GetAsync(new Uri($"/api/auth-test/sign-in?email={email}", UriKind.Relative));

        return response.Headers.GetValues("Set-Cookie").Single().Split(';')[0];
    }

    private static Task<HttpResponseMessage> Send(HttpClient client, HttpMethod method, string path, string? apiKey = null, string? cookie = null)
    {
        using var request = new HttpRequestMessage(method, new Uri(path, UriKind.Relative));

        if (apiKey is not null)
        {
            request.Headers.Add("X-Api-Key", apiKey);
        }

        if (cookie is not null)
        {
            request.Headers.Add("Cookie", cookie);
        }

        return client.SendAsync(request);
    }

    private static async Task<HttpClient> CreateClient(AuthenticationSettings settings, FakeAuthStore? store = null)
    {
        store ??= new FakeAuthStore();

        var host = await new HostBuilder()
            .ConfigureWebHost(webHost => webHost
                .UseTestServer()
                .UseEnvironment(Environments.Production)
                .ConfigureServices((context, services) => ConfigureServices(context.HostingEnvironment, services, settings, store))
                .Configure(ConfigurePipeline))
            .StartAsync();

        return host.GetTestClient();
    }

    private static void ConfigureServices(IHostEnvironment environment, IServiceCollection services, AuthenticationSettings settings, FakeAuthStore store)
    {
        services.AddSpaSecurityServices(environment);
        services.AddControllers()
            .AddApplicationPart(typeof(AuthenticationPipelineTests).Assembly)
            .ConfigureApplicationPartManager(manager => manager.ApplicationParts.Add(new AuthControllerPart()));
        services.AddSingleton<IActionResultExecutor<ViewResult>, DescriptionViewExecutor>();
        services.AddSingleton<IAuthUserStore>(store);
        services.AddSingleton<IApiKeyStore>(store);
        services.AddAppAuthentication(environment, settings, new AuthorizationSettings());

        // Skips fetching the provider's discovery document, which isn't reachable from tests.
        services.PostConfigure<OpenIdConnectOptions>(AuthConstants.Schemes.Oidc, options =>
            options.ConfigurationManager = new StaticConfigurationManager<OpenIdConnectConfiguration>(
                new OpenIdConnectConfiguration { AuthorizationEndpoint = "https://idp.example.com/authorize" }));
    }

    private static void ConfigurePipeline(IApplicationBuilder app)
    {
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapGet("/provider-callback", ProviderCallback).AllowAnonymous();
        });
    }

    /// <summary>
    /// Runs the app's handling of a completed provider sign-in without a provider.
    /// </summary>
    private static async Task ProviderCallback(HttpContext httpContext, string email, AuthenticationSettings settings)
    {
        var identity = new ClaimsIdentity([new Claim("email", email), new Claim("sub", "1"), new Claim("email_verified", "true")]);
        var scheme = new AuthenticationScheme(AuthConstants.Schemes.Oidc, null, typeof(OpenIdConnectHandler));
        var context = new TokenValidatedContext(httpContext, scheme, new OpenIdConnectOptions(), new ClaimsPrincipal(identity), new AuthenticationProperties())
        {
            SecurityToken = new JwtSecurityToken(issuer: "https://idp.example.com"),
        };

        await AuthenticationEvents.CreateOidcEvents(settings).OnTokenValidated(context);
    }

    /// <summary>
    /// Adds only the sign-in controller, because the app's other controllers need services that these tests don't register.
    /// </summary>
    private sealed class AuthControllerPart : ApplicationPart, IApplicationPartTypeProvider
    {
        public override string Name => nameof(AuthControllerPart);

        public IEnumerable<TypeInfo> Types => [typeof(AuthController).GetTypeInfo()];
    }

    /// <summary>
    /// Writes the message page's description instead of rendering its view, which needs the rest of the app.
    /// </summary>
    private sealed class DescriptionViewExecutor : IActionResultExecutor<ViewResult>
    {
        public Task ExecuteAsync(ActionContext context, ViewResult result)
        {
            return context.HttpContext.Response.WriteAsync(((AuthMessageViewModel)result.Model!).Description);
        }
    }

    private sealed class FakeAuthStore : IAuthUserStore, IApiKeyStore
    {
        public HashSet<string> Emails { get; } = ["jeff@example.com"];

        public Task<AuthUser?> SignInAsync(ExternalLogin login, CancellationToken cancellationToken)
        {
            return FindAsync(login.Email, cancellationToken);
        }

        public Task<AuthUser?> FindAsync(string email, CancellationToken cancellationToken)
        {
            return Task.FromResult(Emails.Contains(email) ? new AuthUser(email, null, []) : null);
        }

        public Task EnsureUsersAsync(IReadOnlyCollection<string> emails, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        Task<ApiKeyIdentity?> IApiKeyStore.FindAsync(string keyHash, CancellationToken cancellationToken)
        {
            return Task.FromResult(keyHash == ApiKeyGenerator.Hash(ApiKey) ? new ApiKeyIdentity("Home Assistant", []) : null);
        }
    }
}

[Route(ApiRoutes.BasePath + "/auth-test")]
public class AuthTestApiController : ControllerBase
{
    [HttpGet("me")]
    public IActionResult Me() => Ok(User.Identity?.Name);

    [HttpPost("write")]
    public IActionResult Write() => Ok();

    [HttpGet("manage")]
    [InteractiveOnly]
    public IActionResult Manage() => Ok();

    [HttpGet("sign-in")]
    [AllowAnonymous]
    public async Task<IActionResult> SignIn(string email)
    {
        await HttpContext.SignInAsync(AuthConstants.Schemes.Cookie, AuthPrincipalFactory.CreateForUser(new AuthUser(email, null, [])));

        return Ok();
    }
}
