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

        // After the save: a code must never be sent for a challenge that was not persisted.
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

        challenge.Consume(now);

        return await _signIn.CompleteAsync(AuthCredentialEntity.CreateFromPhone(phone), fullName: null, photo: null, cancellationToken);
    }

    // Counted from the stored challenges, so the limits hold across instances and need no request-body buffering.
    private async Task EnsureWithinPerPhoneLimitsAsync(string phone, DateTime now, CancellationToken cancellationToken)
    {
        var perHour = _limits.OtpRequestPerPhonePerHour;
        var interval = TimeSpan.FromSeconds(_limits.OtpRequestPerPhoneIntervalSeconds);

        var issuedTimes = await _challenges.FindIssueTimesSinceAsync(phone, now - PerPhoneHourWindow, perHour, cancellationToken);

        if (issuedTimes.Count > 0 && now - issuedTimes[0] < interval)
            throw new TooManyRequestsException(interval - (now - issuedTimes[0]));

        if (issuedTimes.Count >= perHour)
            throw new TooManyRequestsException(issuedTimes[perHour - 1] + PerPhoneHourWindow - now);

        await EnsureWithinSendBlockWindowAsync(phone, now, cancellationToken);
    }

    // A separate, hard 24h send-block: distinct from the rolling per-hour count above, not a replacement for it.
    private async Task EnsureWithinSendBlockWindowAsync(string phone, DateTime now, CancellationToken cancellationToken)
    {
        var blockWindow = TimeSpan.FromHours(_limits.OtpRequestBlockWindowHours);
        var maxSends = _limits.OtpRequestMaxSendsPerPhone;

        var issuedTimes = await _challenges.FindIssueTimesSinceAsync(phone, now - blockWindow, maxSends, cancellationToken);

        if (issuedTimes.Count >= maxSends)
            throw new TooManyRequestsException(issuedTimes[maxSends - 1] + blockWindow - now);
    }
}
