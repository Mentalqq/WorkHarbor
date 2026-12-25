using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Application.Otp;
using WorkHarbor.Identity.Application.Users;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Domain.Enums;
using WorkHarbor.SharedKernel.Time;
using static WorkHarbor.Identity.Application.Tests.TestData;

namespace WorkHarbor.Identity.Application.Tests;

public class PhoneSignInServiceTests
{
    private const string Code = "123456";

    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IAuthCredentialRepository _credentials = Substitute.For<IAuthCredentialRepository>();
    private readonly IRefreshSessionRepository _sessions = Substitute.For<IRefreshSessionRepository>();
    private readonly IAccessTokenIssuer _accessTokens = Substitute.For<IAccessTokenIssuer>();
    private readonly IOtpCodeRepository _challenges = Substitute.For<IOtpCodeRepository>();
    private readonly IIdentityUnitOfWork _unitOfWork = Substitute.For<IIdentityUnitOfWork>();
    private readonly IOtpCodeGenerator _codes = Substitute.For<IOtpCodeGenerator>();
    private readonly IPhoneOtpSender _sender = Substitute.For<IPhoneOtpSender>();
    private readonly IClock _clock = Substitute.For<IClock>();
    private readonly RateLimitingOptions _limits = new();
    private readonly OtpCodeHasher _hasher = new(new OtpOptions { HashKey = "test-only-otp-hash-key-0123456789-abcdef" });
    private readonly PhoneSignInService _sut;
    private readonly List<DateTime> _issued = [];

    public PhoneSignInServiceTests()
    {
        _clock.UtcNow.Returns(Now);
        _codes.Generate().Returns(Code);
        _challenges.FindUnconsumedForPhoneAsync(Phone, Arg.Any<CancellationToken>()).Returns([]);
        // Mirrors the repository contract: strictly after `since`, newest first, at most `maxCount`.
        _challenges.FindIssueTimesSinceAsync(Phone, Arg.Any<DateTime>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(call => _issued.Where(time => time > call.ArgAt<DateTime>(1))
                .OrderByDescending(time => time)
                .Take(call.ArgAt<int>(2))
                .ToList());
        _accessTokens.Issue(Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<Guid>()).Returns("access");
        _credentials.FindByIdentityAsync(AuthProvider.Phone, Phone, Arg.Any<CancellationToken>()).Returns((AuthCredentialEntity?)null);

        var issuer = new SessionIssuer(_sessions, _accessTokens, new SessionOptions(), _clock);
        var signIn = new SignInCompletionService(_credentials, _users, issuer, _unitOfWork);
        _sut = new PhoneSignInService(_challenges, _unitOfWork, _codes, _hasher, _sender, signIn, _limits, _clock);
    }

    private void GivenIssuedTimes(params DateTime[] times) => _issued.AddRange(times);

    private void GivenRedeemedCodeIssuedAt(DateTime issuedAt)
    {
        GivenIssuedTimes(issuedAt);
        _challenges.FindLatestRedeemedIssueTimeAsync(Phone, Arg.Any<CancellationToken>()).Returns(issuedAt);
    }

    private OtpCodeEntity GivenActiveChallenge()
    {
        var challenge = OtpCodeEntity.Issue(Phone, _hasher.Hash(Phone, Code), Now);
        _challenges.FindLatestUnconsumedForPhoneAsync(Phone, Arg.Any<CancellationToken>()).Returns(challenge);
        return challenge;
    }

    [Fact]
    public async Task RequestOtpAsync_NewPhone_StoresTheCodeThenSendsIt()
    {
        OtpCodeEntity? stored = null;
        _challenges.When(c => c.Add(Arg.Any<OtpCodeEntity>())).Do(call => stored = call.Arg<OtpCodeEntity>());

        await _sut.RequestOtpAsync(Phone, CancellationToken.None);

        Assert.NotNull(stored);
        Assert.True(stored.Matches(_hasher.Hash(Phone, Code)));
        Received.InOrder(() =>
        {
            _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>());
            _sender.SendAsync(Phone, Code, Arg.Any<CancellationToken>());
        });
    }

    [Fact]
    public async Task RequestOtpAsync_StoredChallenge_NeverHoldsThePlaintextCode()
    {
        OtpCodeEntity? stored = null;
        _challenges.When(c => c.Add(Arg.Any<OtpCodeEntity>())).Do(call => stored = call.Arg<OtpCodeEntity>());

        await _sut.RequestOtpAsync(Phone, CancellationToken.None);

        Assert.NotNull(stored);
        var storedTexts = typeof(OtpCodeEntity).GetProperties()
            .Where(property => property.PropertyType == typeof(string))
            .Select(property => property.GetValue(stored) as string);
        Assert.DoesNotContain(Code, storedTexts);
        Assert.Equal(_hasher.Hash(Phone, Code), stored.CodeHash);
    }

    [Fact]
    public async Task RequestOtpAsync_PriorUnconsumedChallenge_InvalidatesIt()
    {
        var previous = OtpCodeEntity.Issue(Phone, _hasher.Hash(Phone, "111111"), Now.AddMinutes(-1));
        _challenges.FindUnconsumedForPhoneAsync(Phone, Arg.Any<CancellationToken>()).Returns([previous]);

        await _sut.RequestOtpAsync(Phone, CancellationToken.None);

        Assert.False(previous.IsUsable(Now));
        _challenges.Received(1).Add(Arg.Any<OtpCodeEntity>());
    }

    private async Task<TimeSpan> RefusedRetryAfterAsync()
    {
        var exception = await Assert.ThrowsAsync<TooManyRequestsException>(
            () => _sut.RequestOtpAsync(Phone, CancellationToken.None));
        _challenges.DidNotReceive().Add(Arg.Any<OtpCodeEntity>());

        return exception.RetryAfter;
    }

    private async Task AssertAllowedAsync()
    {
        await _sut.RequestOtpAsync(Phone, CancellationToken.None);

        _challenges.Received(1).Add(Arg.Any<OtpCodeEntity>());
    }

    [Fact]
    public async Task RequestOtpAsync_AnotherRequestWithinThirtySeconds_ThrowsWithTheRemainingWaitAndSendsNothing()
    {
        GivenIssuedTimes(Now.AddSeconds(-10));

        Assert.Equal(TimeSpan.FromSeconds(20), await RefusedRetryAfterAsync());
        await _sender.DidNotReceive().SendAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RequestOtpAsync_ExactlyThirtySecondsAfterTheLastOne_IsAllowed()
    {
        GivenIssuedTimes(Now.AddSeconds(-30));

        await AssertAllowedAsync();
    }

    [Fact]
    public async Task RequestOtpAsync_WithinThirtySecondsOfARedeemedCode_IsStillRefused()
    {
        GivenRedeemedCodeIssuedAt(Now.AddSeconds(-10));

        Assert.Equal(TimeSpan.FromSeconds(20), await RefusedRetryAfterAsync());
    }

    [Fact]
    public async Task RequestOtpAsync_FifthRequestAlreadyInTheLastHour_ThrowsWithTheTimeUntilTheOldestAgesOut()
    {
        _limits.OtpRequestMaxSendsPerPhone = 100;
        GivenIssuedTimes(
            Now.AddSeconds(-40), Now.AddMinutes(-10), Now.AddMinutes(-20), Now.AddMinutes(-30), Now.AddMinutes(-50));

        Assert.Equal(TimeSpan.FromMinutes(10), await RefusedRetryAfterAsync());
    }

    [Fact]
    public async Task RequestOtpAsync_FourRequestsInTheLastHour_IsAllowedByTheHourlyLimit()
    {
        _limits.OtpRequestMaxSendsPerPhone = 100;
        GivenIssuedTimes(Now.AddSeconds(-40), Now.AddMinutes(-10), Now.AddMinutes(-20), Now.AddMinutes(-30));

        await AssertAllowedAsync();
    }

    [Fact]
    public async Task RequestOtpAsync_FourthSendWithinADayOfTheThirdSend_ThrowsWithTheTimeUntilTheOldestAgesOut()
    {
        GivenIssuedTimes(Now.AddHours(-1), Now.AddHours(-10), Now.AddHours(-20));

        Assert.Equal(TimeSpan.FromHours(4), await RefusedRetryAfterAsync());
    }

    [Fact]
    public async Task RequestOtpAsync_FourthSendADayAfterTheEarliestOfTheThree_IsAllowed()
    {
        GivenIssuedTimes(Now.AddHours(-1), Now.AddHours(-10), Now.AddHours(-24));

        await AssertAllowedAsync();
    }

    [Fact]
    public async Task RequestOtpAsync_ManySendsThatEndedInASignIn_AreNotCounted()
    {
        GivenIssuedTimes(Now.AddHours(-3), Now.AddHours(-2), Now.AddMinutes(-20), Now.AddMinutes(-10), Now.AddMinutes(-5));
        GivenRedeemedCodeIssuedAt(Now.AddMinutes(-1));

        await AssertAllowedAsync();
    }

    [Fact]
    public async Task RequestOtpAsync_TwoSendsAfterTheLastSignIn_AreAllowed()
    {
        GivenRedeemedCodeIssuedAt(Now.AddHours(-3));
        GivenIssuedTimes(Now.AddHours(-5), Now.AddHours(-2), Now.AddHours(-1));

        await AssertAllowedAsync();
    }

    [Fact]
    public async Task RequestOtpAsync_ThreeSendsAfterTheLastSignIn_AreBlocked()
    {
        GivenRedeemedCodeIssuedAt(Now.AddHours(-4));
        GivenIssuedTimes(Now.AddHours(-3), Now.AddHours(-2), Now.AddHours(-1));

        Assert.Equal(TimeSpan.FromHours(21), await RefusedRetryAfterAsync());
    }

    [Fact]
    public async Task RequestOtpAsync_FiveSendsInTheHourAfterTheLastSignIn_HitTheHourlyLimit()
    {
        _limits.OtpRequestMaxSendsPerPhone = 100;
        GivenRedeemedCodeIssuedAt(Now.AddMinutes(-55));
        GivenIssuedTimes(
            Now.AddMinutes(-50), Now.AddMinutes(-40), Now.AddMinutes(-30), Now.AddMinutes(-20), Now.AddMinutes(-10));

        Assert.Equal(TimeSpan.FromMinutes(10), await RefusedRetryAfterAsync());
    }

    [Fact]
    public async Task VerifyOtpAsync_CorrectCodeForNewPhone_CreatesCredentialAccountAndSessionInOneSave()
    {
        var challenge = GivenActiveChallenge();
        AuthCredentialEntity? credential = null;
        UserEntity? account = null;
        RefreshSessionEntity? session = null;
        _credentials.When(c => c.Add(Arg.Any<AuthCredentialEntity>())).Do(call => credential = call.Arg<AuthCredentialEntity>());
        _users.When(u => u.Add(Arg.Any<UserEntity>())).Do(call => account = call.Arg<UserEntity>());
        _sessions.When(s => s.Add(Arg.Any<RefreshSessionEntity>())).Do(call => session = call.Arg<RefreshSessionEntity>());

        var result = await _sut.VerifyOtpAsync(Phone, Code, CancellationToken.None);

        Assert.NotNull(credential);
        Assert.NotNull(account);
        Assert.NotNull(session);
        Assert.Equal(AuthProvider.Phone, credential.Provider);
        Assert.Equal(Phone, credential.ExternalSubject);
        Assert.Equal(credential.Id, account.AuthCredentialId);
        Assert.Equal(account.Id, session.UserId);
        Assert.Equal(credential.Id, session.AuthCredentialId);
        Assert.Equal(RefreshSessionEntity.HashToken(result.Tokens.RefreshToken), session.TokenHash);
        Assert.Equal("access", result.Tokens.AccessToken);
        Assert.Equal(account.Id, result.User.Id);
        Assert.Equal(credential.Id, result.User.AuthCredentialId);
        Assert.Equal(Phone, result.User.Phone);
        Assert.False(result.User.IsRegistrationComplete);
        Assert.False(challenge.IsUsable(Now));
        Assert.Equal(Now, challenge.RedeemedAt);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task VerifyOtpAsync_KnownCredential_ReusesItAndItsOldestAccount()
    {
        GivenActiveChallenge();
        var credential = PhoneCredential();
        var oldest = AccountOf(credential, "Ann");
        _credentials.FindByIdentityAsync(AuthProvider.Phone, Phone, Arg.Any<CancellationToken>()).Returns(credential);
        _users.FindOldestByAuthCredentialAsync(credential.Id, Arg.Any<CancellationToken>()).Returns(oldest);
        var issued = new List<RefreshSessionEntity>();
        _sessions.When(s => s.Add(Arg.Any<RefreshSessionEntity>())).Do(call => issued.AddRange(call.Args().OfType<RefreshSessionEntity>()));

        var result = await _sut.VerifyOtpAsync(Phone, Code, CancellationToken.None);

        Assert.Equal(oldest.Id, result.User.Id);
        Assert.Equal(credential.Id, result.User.AuthCredentialId);
        _credentials.DidNotReceive().Add(Arg.Any<AuthCredentialEntity>());
        _users.DidNotReceive().Add(Arg.Any<UserEntity>());
        Assert.Equal(oldest.Id, Assert.Single(issued).UserId);
    }

    [Fact]
    public async Task VerifyOtpAsync_KnownCredentialWithExternalPhoto_LeavesItUntouched()
    {
        GivenActiveChallenge();
        var credential = PhoneCredential();
        var oldest = AccountOf(credential, "Ann");
        oldest.SetExternalPhotoUrl("https://example.com/a.jpg");
        _credentials.FindByIdentityAsync(AuthProvider.Phone, Phone, Arg.Any<CancellationToken>()).Returns(credential);
        _users.FindOldestByAuthCredentialAsync(credential.Id, Arg.Any<CancellationToken>()).Returns(oldest);

        var result = await _sut.VerifyOtpAsync(Phone, Code, CancellationToken.None);

        Assert.Equal("https://example.com/a.jpg", result.User.ExternalPhotoUrl);
        await _users.DidNotReceive().FindOldestByAuthCredentialForUpdateAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task VerifyOtpAsync_KnownCredentialWhoseAccountsAreAllDeleted_GetsANewAccount()
    {
        GivenActiveChallenge();
        var credential = PhoneCredential();
        _credentials.FindByIdentityAsync(AuthProvider.Phone, Phone, Arg.Any<CancellationToken>()).Returns(credential);
        _users.FindOldestByAuthCredentialAsync(credential.Id, Arg.Any<CancellationToken>()).Returns((UserEntity?)null);
        var created = new List<UserEntity>();
        _users.When(u => u.Add(Arg.Any<UserEntity>())).Do(call => created.AddRange(call.Args().OfType<UserEntity>()));

        var result = await _sut.VerifyOtpAsync(Phone, Code, CancellationToken.None);

        _credentials.DidNotReceive().Add(Arg.Any<AuthCredentialEntity>());
        var account = Assert.Single(created);
        Assert.Equal(credential.Id, account.AuthCredentialId);
        Assert.Equal(account.Id, result.User.Id);
    }

    [Fact]
    public async Task VerifyOtpAsync_WrongCode_RegistersFailedAttemptAndThrows()
    {
        var challenge = GivenActiveChallenge();

        await Assert.ThrowsAsync<InvalidOtpException>(() => _sut.VerifyOtpAsync(Phone, "000000", CancellationToken.None));

        Assert.Equal(1, challenge.Attempts);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        _credentials.DidNotReceive().Add(Arg.Any<AuthCredentialEntity>());
        _sessions.DidNotReceive().Add(Arg.Any<RefreshSessionEntity>());
    }

    [Fact]
    public async Task VerifyOtpAsync_NoChallengeForPhone_Throws()
    {
        _challenges.FindLatestUnconsumedForPhoneAsync(Phone, Arg.Any<CancellationToken>()).Returns((OtpCodeEntity?)null);

        await Assert.ThrowsAsync<InvalidOtpException>(() => _sut.VerifyOtpAsync(Phone, Code, CancellationToken.None));
    }

    [Fact]
    public async Task VerifyOtpAsync_ExpiredChallenge_Throws()
    {
        GivenActiveChallenge();
        _clock.UtcNow.Returns(Now.AddMinutes(5));

        await Assert.ThrowsAsync<InvalidOtpException>(() => _sut.VerifyOtpAsync(Phone, Code, CancellationToken.None));
    }

    [Fact]
    public async Task VerifyOtpAsync_AlreadyConsumedChallenge_Throws()
    {
        var challenge = GivenActiveChallenge();
        challenge.Redeem(Now);

        await Assert.ThrowsAsync<InvalidOtpException>(() => _sut.VerifyOtpAsync(Phone, Code, CancellationToken.None));
    }

    [Fact]
    public async Task VerifyOtpAsync_FiveWrongAttempts_LocksOutEvenTheCorrectCode()
    {
        GivenActiveChallenge();
        for (var i = 0; i < OtpCodeEntity.MaxFailedAttempts; i++)
            await Assert.ThrowsAsync<InvalidOtpException>(() => _sut.VerifyOtpAsync(Phone, "000000", CancellationToken.None));

        await Assert.ThrowsAsync<InvalidOtpException>(() => _sut.VerifyOtpAsync(Phone, Code, CancellationToken.None));

        _credentials.DidNotReceive().Add(Arg.Any<AuthCredentialEntity>());
    }

    [Fact]
    public async Task VerifyOtpAsync_WrongExpiredAndConsumed_ProduceTheSameMessage()
    {
        var wrong = GivenActiveChallenge();
        var wrongMessage = (await Assert.ThrowsAsync<InvalidOtpException>(
            () => _sut.VerifyOtpAsync(Phone, "000000", CancellationToken.None))).Message;

        _clock.UtcNow.Returns(Now.AddMinutes(6));
        var expiredMessage = (await Assert.ThrowsAsync<InvalidOtpException>(
            () => _sut.VerifyOtpAsync(Phone, Code, CancellationToken.None))).Message;

        _clock.UtcNow.Returns(Now);
        wrong.Redeem(Now);
        var consumedMessage = (await Assert.ThrowsAsync<InvalidOtpException>(
            () => _sut.VerifyOtpAsync(Phone, Code, CancellationToken.None))).Message;

        Assert.Equal(wrongMessage, expiredMessage);
        Assert.Equal(wrongMessage, consumedMessage);
    }
}
