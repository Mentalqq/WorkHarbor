using System.Net;
using Microsoft.Extensions.Configuration;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.SharedKernel.Tests;

public class TrustedProxyHeadersTests
{
    private static IConfiguration Configuration(params (string Key, string Value)[] entries) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(entries.ToDictionary(entry => entry.Key, entry => (string?)entry.Value))
            .Build();

    [Fact]
    public void CreateOptions_NothingConfigured_IsNull()
    {
        Assert.Null(TrustedProxyHeaders.CreateOptions(Configuration()));
    }

    [Fact]
    public void CreateOptions_ConfiguredEntries_TrustsOnlyThose()
    {
        var options = TrustedProxyHeaders.CreateOptions(Configuration(
            ("ForwardedHeaders:KnownProxies:0", "10.0.0.1"),
            ("ForwardedHeaders:KnownNetworks:0", "192.168.0.0/16")));

        Assert.NotNull(options);
        Assert.Equal(IPAddress.Parse("10.0.0.1"), Assert.Single(options.KnownProxies));
        Assert.Equal(IPNetwork.Parse("192.168.0.0/16"), Assert.Single(options.KnownIPNetworks));
    }

    [Theory]
    [InlineData("ForwardedHeaders:KnownProxies:0", "proxy.local")]
    [InlineData("ForwardedHeaders:KnownProxies:0", "10.1")]
    [InlineData("ForwardedHeaders:KnownProxies:0", "")]
    [InlineData("ForwardedHeaders:KnownProxies", "10.0.0.1")]
    [InlineData("ForwardedHeaders:KnownNetworks:0", "10.0.0.0")]
    [InlineData("ForwardedHeaders:KnownNetworks:0", "10.0.0.0/33")]
    public void CreateOptions_InvalidEntry_ThrowsNamingTheKey(string key, string value)
    {
        var exception = Assert.Throws<InvalidOperationException>(
            () => TrustedProxyHeaders.CreateOptions(Configuration((key, value))));

        Assert.Contains("ForwardedHeaders:Known", exception.Message);
    }
}
