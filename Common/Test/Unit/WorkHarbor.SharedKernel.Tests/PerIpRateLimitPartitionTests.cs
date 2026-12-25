using System.Net;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Http;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.SharedKernel.Tests;

public class PerIpRateLimitPartitionTests
{
    private static readonly TimeSpan Window = TimeSpan.FromHours(1);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Partition_TwoAddresses_HaveSeparateQuotas(bool withConcurrency)
    {
        using var limiter = Create(withConcurrency);

        Assert.True(TryAcquire(limiter, "203.0.113.1"));
        Assert.False(TryAcquire(limiter, "203.0.113.1"));
        Assert.True(TryAcquire(limiter, "203.0.113.2"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Partition_NoAddress_SharesOneBucket(bool withConcurrency)
    {
        using var limiter = Create(withConcurrency);

        Assert.True(TryAcquire(limiter, address: null));
        Assert.False(TryAcquire(limiter, address: null));
    }

    private static PartitionedRateLimiter<HttpContext> Create(bool withConcurrency) =>
        PartitionedRateLimiter.Create<HttpContext, string>(context => withConcurrency
            ? PerIpRateLimitPartition.FixedWindowWithConcurrency(context, permitLimit: 1, Window, maxConcurrent: 5)
            : PerIpRateLimitPartition.FixedWindow(context, permitLimit: 1, Window));

    private static bool TryAcquire(PartitionedRateLimiter<HttpContext> limiter, string? address)
    {
        var context = new DefaultHttpContext();
        context.Connection.RemoteIpAddress = address is null ? null : IPAddress.Parse(address);

        using var lease = limiter.AttemptAcquire(context);

        return lease.IsAcquired;
    }
}
