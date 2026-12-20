namespace FoodStuffs.Web.Startup;

/// <summary>
/// Optional settings from the "ReverseProxy" configuration section.
/// </summary>
public class ReverseProxySettings
{
    /// <summary>
    /// IP addresses (192.168.1.10) or networks (172.16.0.0/12) of proxies whose forwarded headers are trusted. A proxy on the same machine is
    /// always trusted.
    /// </summary>
    public List<string> TrustedProxies { get; init; } = [];
}
