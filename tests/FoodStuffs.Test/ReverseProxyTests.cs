using FoodStuffs.Web.Startup;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using Xunit;

namespace FoodStuffs.Test;

public class ReverseProxyTests
{
    [Theory]
    [InlineData("127.0.0.1", "https")]
    [InlineData("192.168.1.10", "https")]
    [InlineData("172.18.0.2", "https")]
    [InlineData("192.168.1.11", "http")]
    public async Task Forwarded_headers_are_only_read_from_trusted_proxies(string proxyIp, string expectedScheme)
    {
        var pipeline = BuildPipeline("192.168.1.10", "172.16.0.0/12");
        var context = new DefaultHttpContext();
        context.Request.Scheme = "http";
        context.Request.Headers["X-Forwarded-Proto"] = "https";
        context.Connection.RemoteIpAddress = IPAddress.Parse(proxyIp);

        await pipeline(context);

        Assert.Equal(expectedScheme, context.Request.Scheme);
    }

    [Fact]
    public void An_invalid_trusted_proxy_fails_to_start()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => BuildPipeline("caddy"));

        Assert.Contains("caddy", exception.Message, StringComparison.Ordinal);
    }

    private static RequestDelegate BuildPipeline(params string[] trustedProxies)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(trustedProxies.Select((proxy, i) => KeyValuePair.Create<string, string?>($"ReverseProxy:TrustedProxies:{i}", proxy)))
            .Build();

        var services = new ServiceCollection().AddLogging().AddReverseProxySupport(config).BuildServiceProvider();
        var app = new ApplicationBuilder(services);
        app.UseForwardedHeaders();
        app.Run(_ => Task.CompletedTask);

        return app.Build();
    }
}
