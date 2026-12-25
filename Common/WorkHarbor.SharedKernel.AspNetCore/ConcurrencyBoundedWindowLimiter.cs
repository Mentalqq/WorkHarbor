using System.Threading.RateLimiting;

namespace WorkHarbor.SharedKernel.AspNetCore;

// Why not RateLimiter.CreateChained alone: the chain is not replenishing, ignores a used window when reporting idle
// (so eviction would reset the quota) and does not dispose its limiters.
public sealed class ConcurrencyBoundedWindowLimiter : ReplenishingRateLimiter
{
    private readonly FixedWindowRateLimiter _window;
    private readonly ConcurrencyLimiter _concurrency;
    private readonly RateLimiter _chain;

    public ConcurrencyBoundedWindowLimiter(FixedWindowRateLimiterOptions window, int maxConcurrent)
    {
        _window = new FixedWindowRateLimiter(window);
        _concurrency = new ConcurrencyLimiter(new ConcurrencyLimiterOptions { PermitLimit = maxConcurrent, QueueLimit = 0 });
        // Concurrency first: a window permit is never given back, so a concurrency rejection must not reach the window.
        _chain = RateLimiter.CreateChained(_concurrency, _window);
    }

    public override TimeSpan? IdleDuration =>
        _window.IdleDuration is null || _concurrency.IdleDuration is null ? null : _chain.IdleDuration;

    public override bool IsAutoReplenishing => _window.IsAutoReplenishing;

    public override TimeSpan ReplenishmentPeriod => _window.ReplenishmentPeriod;

    public override bool TryReplenish() => _window.TryReplenish();

    public override RateLimiterStatistics? GetStatistics() => _chain.GetStatistics();

    protected override RateLimitLease AttemptAcquireCore(int permitCount) => _chain.AttemptAcquire(permitCount);

    protected override ValueTask<RateLimitLease> AcquireAsyncCore(int permitCount, CancellationToken cancellationToken) =>
        _chain.AcquireAsync(permitCount, cancellationToken);

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _chain.Dispose();
            _concurrency.Dispose();
            _window.Dispose();
        }

        base.Dispose(disposing);
    }

    protected override async ValueTask DisposeAsyncCore()
    {
        Dispose(true);
        await base.DisposeAsyncCore();
    }
}
