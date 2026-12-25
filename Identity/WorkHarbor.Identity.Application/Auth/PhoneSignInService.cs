using WorkHarbor.Identity.Application.Otp;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Identity.Application.Auth;

public sealed class PhoneSignInService
{
    private static readonly TimeSpan PerPhoneHourWindow = TimeSpan.FromHours(1);

    private readonly IOtpCodeRepository _challenges;
    private readonly IIdentityUnitOfWork _unitOfWork;
    private readonly IOtpCodeGenerator _codes;
    private readonly OtpCodeHasher _hasher;
    private readonly IPhoneOtpSender _sender;
    private readonly SignInCompletionService _signIn;
    private readonly RateLimitingOptions _limits;
    private readonly IClock _clock;

    public PhoneSignInService(
        IOtpCodeRepository challenges,
        IIdentityUnitOfWork unitOfWork,
        IOtpCodeGenerator codes,
        OtpCodeHasher hasher,
        IPhoneOtpSender sender,
        SignInCompletionService signIn,
        RateLimitingOptions limits,
        IClock clock)
    {
        _challenges = challenges;
        _unitOfWork = unitOfWork;
        _codes = codes;
        _hasher = hasher;
        _sender = sender;
        _signIn = signIn;
        _limits = limits;
        _clock = clock;
    }

    public async Task RequestOtpAsync(string phone, CancellationToken cancellationToken)
    {
        var now = _clock.UtcNow;
        await EnsureWithinPerPhoneLimitsAsync(phone, now, cancellationToken);

        var code = _codes.Generate();
        var challenge = OtpCodeEntity.Issue(phone, _hasher.Hash(phone, code), now);

        foreach (var superseded in await _challenges.FindUnconsumedForPhoneAsync(phone, cancellationToken))
            superseded.Invalidate(now);

        _challenges.Add(challenge);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // After the save: a code must never be sent for a challenge that was not persited.
        await _sender.SendAsync(phone, code, cancellationToken);
    }

    public async Task<AuthenticatedSession> VerifyOtpAsync(string phone, string code, CancellationToken cancellationToken)
    {
        var now = _clock.UtcNow;

        var challenge = await _challenges.FindLatestUnconsumedForPhoneAsync(phone, cancellationToken);
        if (challenge is null || !challenge.IsUsable(now))
            throw new InvalidOtpException();

        if (!challenge.Matches(_hasher.Hash(phone, code)))
        {
            challenge.RegisterFailedAttempt();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            throw new InvalidOtpException();
        }

        challenge.Redeem(now);

        return await _signIn.CompleteAsync(AuthCredentialEntity.CreateFromPhone(phone), fullName: null, photo: null, cancellationToken);
    }

    // Counted from the stored challenges, so the limits hold across instances and need no request-body buffering.
    private async Task EnsureWithinPerPhoneLimitsAsync(string phone, DateTime now, CancellationToken cancellationToken)
    {
        var interval = TimeSpan.FromSeconds(_limits.OtpRequestPerPhoneIntervalSeconds);
        var recent = await _challenges.FindIssueTimesSinceAsync(phone, now - interval, 1, cancellationToken);
        if (recent.Count > 0)
            throw new TooManyRequestsException(recent[0] + interval - now);

        // A sign-in that worked proves the sends up to it were wanted: they no longer count.
        var redeemed = await _challenges.FindLatestRedeemedIssueTimeAsync(phone, cancellationToken);

        await EnsureWithinCountAsync(
            phone, now, PerPhoneHourWindow, _limits.OtpRequestPerPhonePerHour, redeemed, cancellationToken);

        // A separate, hard send-block: distinct from the rolling per-hour count above, not a replacement for it.
        await EnsureWithinCountAsync(
            phone, now, TimeSpan.FromHours(_limits.OtpRequestBlockWindowHours), _limits.OtpRequestMaxSendsPerPhone,
            redeemed, cancellationToken);
    }

    private async Task EnsureWithinCountAsync(
        string phone, DateTime now, TimeSpan window, int maxSends, DateTime? redeemed, CancellationToken cancellationToken)
    {
        var windowStart = now - window;
        var since = redeemed > windowStart ? redeemed.Value : windowStart;

        var issuedTimes = await _challenges.FindIssueTimesSinceAsync(phone, since, maxSends, cancellationToken);
        if (issuedTimes.Count >= maxSends)
            throw new TooManyRequestsException(issuedTimes[maxSends - 1] + window - now);
    }
}
