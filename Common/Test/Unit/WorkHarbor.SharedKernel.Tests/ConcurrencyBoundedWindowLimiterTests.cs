using System.Threading.RateLimiting;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.SharedKernel.Tests;

public class ConcurrencyBoundedWindowLimiterTests
{
    private static ConcurrencyBoundedWindowLimiter Create(int permitLimit, int maxConcurrent) =>
        new(
            new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = TimeSpan.FromHours(1),
                QueueLimit = 0,
                AutoReplenishment = false,
            },
            maxConcurrent);

    [Fact]
    public void AttemptAcquire_OverTheConcurrencyBound_IsRejectedWithoutSpendingTheWindow()
    {
        using var limiter = Create(permitLimit: 2, maxConcurrent: 1);
        var first = limiter.AttemptAcquire();

        using var rejected = limiter.AttemptAcquire();
        first.Dispose();
        using var second = limiter.AttemptAcquire();

        Assert.False(rejected.IsAcquired);
        Assert.False(rejected.TryGetMetadata(MetadataName.RetryAfter, out _));
        Assert.True(second.IsAcquired);
    }

    [Fact]
    public async Task AcquireAsync_WindowSpent_IsRejectedWithRetryAfter()
    {
        await using var limiter = Create(permitLimit: 1, maxConcurrent: 3);
        limiter.AttemptAcquire().Dispose();

        using var rejected = await limiter.AcquireAsync();

        Assert.False(rejected.IsAcquired);
        Assert.True(rejected.TryGetMetadata(MetadataName.RetryAfter, out _));
    }

    // An idle limiter is evicted by the partitioned limiter, which would hand the caller a fresh quota.
    [Fact]
    public void IdleDuration_WindowPartlySpent_IsNull()
    {
        using var limiter = Create(permitLimit: 2, maxConcurrent: 1);

        limiter.AttemptAcquire().Dispose();

        Assert.Null(limiter.IdleDuration);
    }

    [Fact]
    public void IdleDuration_Unused_IsReported()
    {
        using var limiter = Create(permitLimit: 2, maxConcurrent: 1);

        Assert.NotNull(limiter.IdleDuration);
    }
}
