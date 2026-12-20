using FoodStuffs.Model.Auth;
using FoodStuffs.Model.Data;
using FoodStuffs.Model.Events.Recipes;
using FoodStuffs.Model.HomeAssistant;
using FoodStuffs.Model.Identity;
using FoodStuffs.Model.ImageCompression;
using FoodStuffs.Model.RecycleBin;
using FoodStuffs.Model.Search;
using FoodStuffs.Model.Search.GroceryItems;
using FoodStuffs.Model.Search.Recipes;
using FoodStuffs.Web.Auth;
using FoodStuffs.Web.Health;
using FoodStuffs.Web.Startup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Serilog;
using System.Globalization;
using System.Net.Http.Headers;
using VoidCore.AspNet.Auth;
using VoidCore.AspNet.ClientApp;
using VoidCore.AspNet.Configuration;
using VoidCore.AspNet.Health;
using VoidCore.AspNet.Logging;
using VoidCore.AspNet.Routing;
using VoidCore.AspNet.Security;
using VoidCore.EntityFramework;
using VoidCore.Model.Auth;
using VoidCore.Model.Configuration;

try
{
    // Suppress browser refresh during development because it refreshes the page during Lucene indexing.
    Environment.SetEnvironmentVariable("ASPNETCORE_HOSTINGSTARTUPEXCLUDEASSEMBLIES", "Microsoft.AspNetCore.Watch.BrowserRefresh");

    var builder = WebApplication.CreateBuilder(args);
    var env = builder.Environment;
    var config = builder.Configuration;
    var services = builder.Services;

    builder.Host.UseDefaultServiceProvider((_, options) =>
    {
        options.ValidateScopes = true;
        options.ValidateOnBuild = true;
    });

    Log.Logger = new LoggerConfiguration()
        // Set a default logger if none configured or configuration not found.
        .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture)
        .ReadFrom.Configuration(config)
        .CreateLogger();

    builder.Host.UseSerilog();

    Log.Information("Configuring host for {Name} v{Version}", ThisAssembly.AssemblyTitle, ThisAssembly.AssemblyInformationalVersion);

    // Settings
    services.AddSettingsSingleton<WebApplicationSettings>(config, true).Validate();
    services.AddSettingsSingleton<SearchSettings>(config, true).Validate();
    services.AddSettingsSingleton<HomeAssistantSettings>(config);

    // Authentication must be configured on purpose: either a provider or an explicit Disabled. A missing section stops the app from starting.
    var authenticationSettings = services.AddSettingsSingleton<AuthenticationSettings>(config);

    // The section is optional because an app with no policies only needs a signed-in user.
    var authorizationSettings = config.GetSection("Authorization").Get<AuthorizationSettings>() ?? new();
    services.AddSingleton(authorizationSettings);

    if (authenticationSettings.Disabled)
    {
        Log.Warning("Authentication is disabled. Every request acts as {User} with every role.", authenticationSettings.DisabledUserEmail);
    }

    // Infrastructure
    services.AddControllers();
    services.AddSpaSecurityServices(env);
    services.AddApiProblemDetails();
    services.AddSwagger(env);
    services.AddReverseProxySupport(config);

    // Authentication and authorization
    services.AddScoped<IAuthUserStore, AppUserAuthStore>();
    services.AddScoped<IApiKeyStore, ApiKeyStore>();
    services.AddAppAuthentication(env, authenticationSettings, authorizationSettings);

    // Dependencies
    services.AddHttpContextAccessor();
    services.AddSingleton(TimeProvider.System);
    services.AddSingleton<AuditableSaveChangesInterceptor>();
    services.AddSingleton(provider => new SoftDeletableSaveChangesInterceptor(
        provider.GetRequiredService<TimeProvider>(),
        provider.GetRequiredService<ICurrentUserAccessor>())
    {
        RequireRecycleBin = true
    });
    services.AddSingleton<IImageCompressionService, ImageCompressionService>();

    config.GetRequiredConnectionString<FoodStuffsContext>();
    services.AddDbContext<FoodStuffsContext>((provider, options) => options
        .UseSqlServer("Name=FoodStuffs", sqlOptions =>
        {
            sqlOptions.MigrationsAssembly(typeof(FoodStuffsContext).Assembly.FullName);
            sqlOptions.EnableRetryOnFailure();
        })
        .AddInterceptors(
            provider.GetRequiredService<AuditableSaveChangesInterceptor>(),
            provider.GetRequiredService<SoftDeletableSaveChangesInterceptor>())
        // Meal plan relations are only reached through their recipe, so they are hidden along with it.
        .ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning)));

    services.AddScoped<IRecipeIndexService, RecipeIndexService>();
    services.AddScoped<IRecipeQueryService, RecipeQueryService>();

    services.AddScoped<IGroceryItemIndexService, GroceryItemIndexService>();
    services.AddScoped<IGroceryItemQueryService, GroceryItemQueryService>();

    services.AddScoped<ISearchIndexService, SearchIndexService>();
    services.AddHostedService<EnsureIndexHostedService>();

    services.AddHealthChecks()
        .AddDbContextCheck<FoodStuffsContext>("database")
        .AddCheck<SearchIndexHealthCheck>("search-index");

    services.AddHttpClient("HomeAssistant", (serviceProvider, client) =>
    {
        var settings = serviceProvider.GetRequiredService<HomeAssistantSettings>();
        client.BaseAddress = new Uri(settings.ApiEndpoint);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", settings.AccessToken);
    });

    services.AddScoped<HomeAssistantClient>();

    // Auto-register Domain Events
    services.AddDomainEvents(
        ServiceLifetime.Scoped,
        typeof(GetWebClientInfo).Assembly,
        typeof(SearchRecipesHandler).Assembly);

    // Workers and background services
    services.AddSingleton<SearchIndexBackgroundChannel>();
    services.AddHostedService<SearchIndexBackgroundService>();

    // The section is optional so the defaults apply when it's missing.
    var recycleBinSettings = config.GetSection("RecycleBin").Get<RecycleBinSettings>() ?? new();
    services.AddSingleton(recycleBinSettings);
    services.AddHostedService<RecycleBinPurgeHostedService>();

    var app = builder.Build();

    // Apply pending migrations before hosted services (like search indexing) start.
    // EF tooling aborts the host at Build(), so this doesn't run during dotnet ef commands.
    using (var scope = app.Services.CreateScope())
    {
        Log.Information("Applying database migrations.");
        await scope.ServiceProvider.GetRequiredService<FoodStuffsContext>().Database.MigrateAsync();
    }

    await app.EnsureBootstrapUsersAsync();

    // Middleware pipeline
    // First, so everything after it sees the scheme and IP address that the client used.
    app.UseForwardedHeaders();
    app.UseAlwaysOnShortCircuit();
    app.UseSpaExceptionPage(env);
    app.UseSecureTransport(env);
    app.UseSecurityHeaders(env, config);
    // The sign-in and signed-out pages need the styles before anyone is signed in.
    app.MapStaticAssets().AllowAnonymous();
    app.UseRouting();
    app.UseRequestLoggingScope();
    app.UseSerilogRequestLogging();
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseCurrentUserLogging();
    app.UseSwaggerAndUi();
    // Anyone can see if the app is up. Details are only for signed-in users.
    app.MapHealthEndpoint(includeDetails: HealthCheckDetails.AuthenticatedUsers).AllowAnonymous();
    app.UseSpaEndpoints();

    Log.Information("Starting host.");
    await app.RunAsync();
    return 0;
}
catch (HostAbortedException)
{
    // For EF tooling, let the exception throw and the tooling will catch it.
    throw;
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly.");
    return 1;
}
finally
{
    Log.Information("Stopping host.");
    await Log.CloseAndFlushAsync();
}
