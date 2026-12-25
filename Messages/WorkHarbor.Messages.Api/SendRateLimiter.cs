using System.Threading.RateLimiting;

namespace WorkHarbor.Messages.Api;

public sealed class SendRateLimiter : IDisposable
{
    public const int PermitsPerMinute = 60;

    private readonly PartitionedRateLimiter<Guid> _limiter = PartitionedRateLimiter.Create<Guid, Guid>(
        userId => RateLimitPartition.GetFixedWindowLimiter(userId, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = PermitsPerMinute,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
        }));

    public RateLimitLease Acquire(Guid userId) => _limiter.AttemptAcquire(userId);

    public void Dispose() => _limiter.Dispose();
}
