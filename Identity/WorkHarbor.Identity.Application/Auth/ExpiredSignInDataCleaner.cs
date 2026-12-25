using WorkHarbor.Identity.Application.Otp;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Identity.Application.Auth;

public sealed class ExpiredSignInDataCleaner
{
    // Must stay longer than RateLimiting:OtpRequestBlockWindowHours, which counts these rows.
    private static readonly TimeSpan OtpCodeRetention = TimeSpan.FromHours(48);

    private readonly IOtpCodeRepository _codes;
    private readonly IRefreshSessionRepository _sessions;
    private readonly IClock _clock;

    public ExpiredSignInDataCleaner(IOtpCodeRepository codes, IRefreshSessionRepository sessions, IClock clock)
    {
        _codes = codes;
        _sessions = sessions;
        _clock = clock;
    }

    public async Task<int> CleanAsync(CancellationToken cancellationToken)
    {
        var now = _clock.UtcNow;

        var codes = await _codes.DeleteIssuedBeforeAsync(now - OtpCodeRetention, cancellationToken);
        var sessions = await _sessions.DeleteExpiredAsync(now, cancellationToken);

        return codes + sessions;
    }
}
