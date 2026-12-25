using System.Net;
using System.Net.Sockets;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Configuration;
using IPNetwork = System.Net.IPNetwork;

namespace WorkHarbor.SharedKernel.AspNetCore;

public static class TrustedProxyHeaders
{
    private const string ProxiesKey = "ForwardedHeaders:KnownProxies";
    private const string NetworksKey = "ForwardedHeaders:KnownNetworks";

    // Must be first in the pipeline: everything after it reads the client IP and scheme.
    public static WebApplication UseTrustedProxyHeaders(this WebApplication app)
    {
        if (CreateOptions(app.Configuration) is { } options)
            app.UseForwardedHeaders(options);

        return app;
    }

    // Null when no proxy is configured. Throws on an invalid entry.
    public static ForwardedHeadersOptions? CreateOptions(IConfiguration configuration)
    {
        var proxies = Entries(configuration, ProxiesKey).Select(ParseProxy).ToList();
        var networks = Entries(configuration, NetworksKey).Select(ParseNetwork).ToList();
        if (proxies.Count == 0 && networks.Count == 0)
            return null;

        var options = new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
        };

        // The defaults trust loopback; only the configured proxies may be trusted.
        options.KnownProxies.Clear();
        options.KnownIPNetworks.Clear();
        foreach (var proxy in proxies)
            options.KnownProxies.Add(proxy);
        foreach (var network in networks)
            options.KnownIPNetworks.Add(network);

        return options;
    }

    private static IEnumerable<string?> Entries(IConfiguration configuration, string key)
    {
        var section = configuration.GetSection(key);
        // A single value instead of a list would otherwise be ignored without a word.
        if (!string.IsNullOrEmpty(section.Value))
            throw new InvalidOperationException($"{key} must be a list, for example {key}:0.");

        return section.GetChildren().Select(child => child.Value);
    }

    // IPAddress.TryParse alone accepts shorthand such as "10.1" as an IPv4 address.
    private static IPAddress ParseProxy(string? value) =>
        IPAddress.TryParse(value, out var address)
        && (address.AddressFamily != AddressFamily.InterNetwork || address.ToString() == value)
            ? address
            : throw new InvalidOperationException($"{ProxiesKey}: '{value}' is not an IP address.");

    private static IPNetwork ParseNetwork(string? value) =>
        IPNetwork.TryParse(value, out var network)
            ? network
            : throw new InvalidOperationException($"{NetworksKey}: '{value}' is not a CIDR network such as 10.0.0.0/8.");
}
