using Microsoft.AspNetCore.HttpOverrides;
using System.Net;

namespace FoodStuffs.Web.Startup;

public static class ReverseProxyStartupExtensions
{
    /// <summary>
    /// Read the client's scheme and IP address from a trusted reverse proxy, so the app builds https URLs when the proxy handles HTTPS.
    /// Needs UseForwardedHeaders() before any middleware that uses the scheme or IP address.
    /// </summary>
    public static IServiceCollection AddReverseProxySupport(this IServiceCollection services, IConfiguration config)
    {
        // The section is optional because a proxy on the same machine needs no settings.
        var settings = config.GetSection("ReverseProxy").Get<ReverseProxySettings>() ?? new();

        return services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

            // These add to the framework's defaults, which trust loopback addresses.
            foreach (var proxy in settings.TrustedProxies)
            {
                if (IPAddress.TryParse(proxy, out var address))
                {
                    options.KnownProxies.Add(address);
                }
                else if (System.Net.IPNetwork.TryParse(proxy, out var network))
                {
                    options.KnownIPNetworks.Add(network);
                }
                else
                {
                    throw new InvalidOperationException($"ReverseProxy:TrustedProxies has '{proxy}', which isn't an IP address or a network like 172.16.0.0/12.");
                }
            }
        });
    }
}
