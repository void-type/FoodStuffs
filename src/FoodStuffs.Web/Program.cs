using FoodStuffs.Model.Data;
using FoodStuffs.Model.Events.Recipes;
using FoodStuffs.Model.HomeAssistant;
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

    // Infrastructure
    services.AddControllers();
    services.AddSpaSecurityServices(env);
    services.AddApiProblemDetails();
    services.AddSwagger(env);

    // Authorization
    services.AddSingleton<ICurrentUserAccessor, SingleUserAccessor>();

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
        // Images and meal plan relations are only reached through their recipe, so they are hidden along with it.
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

    // Middleware pipeline
    app.UseAlwaysOnShortCircuit();
    app.UseSpaExceptionPage(env);
    app.UseSecureTransport(env);
    app.UseSecurityHeaders(env, config);
    app.MapStaticAssets();
    app.UseRouting();
    app.UseRequestLoggingScope();
    app.UseSerilogRequestLogging();
    app.UseCurrentUserLogging();
    app.UseSwaggerAndUi();
    // TODO: Details are shown to everyone until the app has authentication. Then restrict them to signed-in users:
    // includeDetails: context => context.User.Identity?.IsAuthenticated == true
    app.MapHealthEndpoint(includeDetails: _ => true);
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
