using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Application.Users;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.SharedKernel.Time;
using WorkHarbor.SharedKernel.Exceptions;
using static WorkHarbor.Identity.Application.Tests.TestData;

namespace WorkHarbor.Identity.Application.Tests;

public class RefreshSessionServiceTests
{
    private const string Token = "refresh-1";

    private readonly IRefreshSessionRepository _sessions = Substitute.For<IRefreshSessionRepository>();
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IAuthCredentialRepository _credentials = Substitute.For<IAuthCredentialRepository>();
    private readonly IAccessTokenIssuer _accessTokens = Substitute.For<IAccessTokenIssuer>();
    private readonly IIdentityUnitOfWork _unitOfWork = Substitute.For<IIdentityUnitOfWork>();
    private readonly IClock _clock = Substitute.For<IClock>();
    private readonly SessionOptions _options = new();
    private readonly AuthCredentialEntity _credential = PhoneCredential();
    private readonly UserEntity _user;
    private readonly RefreshSessionEntity _session;
    private readonly RefreshSessionService _sut;

    public RefreshSessionServiceTests()
    {
        _user = AccountOf(_credential, "Ann");
        _session = SessionOf(_user, Token);

        _clock.UtcNow.Returns(Now);
        _accessTokens.Issue(Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<Guid>()).Returns("access-2");
        _sessions.FindByTokenHashAsync(RefreshSessionEntity.HashToken(Token), Arg.Any<CancellationToken>()).Returns(_session);
        _users.FindByIdAsync(_user.Id, Arg.Any<CancellationToken>()).Returns(_user);
        _credentials.FindByIdAsync(_credential.Id, Arg.Any<CancellationToken>()).Returns(_credential);

        var issuer = new SessionIssuer(_sessions, _accessTokens, _options, _clock);
        _sut = new RefreshSessionService(_sessions, _users, _credentials, issuer, new SessionRevoker(_sessions), _unitOfWork, _options, _clock);
    }

    [Fact]
    public async Task RefreshAsync_ValidToken_RotatesAndStartsANewSessionInTheSameFamily()
    {
        RefreshSessionEntity? successor = null;
        _sessions.When(s => s.Add(Arg.Any<RefreshSessionEntity>())).Do(call => successor = call.Arg<RefreshSessionEntity>());

        var result = await _sut.RefreshAsync(Token, CancellationToken.None);

        Assert.Equal(Now, _session.RotatedAt);
        Assert.NotNull(successor);
        Assert.Equal(_session.FamilyId, successor.FamilyId);
        Assert.Equal(_user.Id, successor.UserId);
        Assert.Equal(Now.AddDays(_options.RefreshTokenDays), successor.ExpiresAt);
        Assert.Equal(RefreshSessionEntity.HashToken(result.Tokens.RefreshToken), successor.TokenHash);
        Assert.NotEqual(_session.TokenHash, successor.TokenHash);
        Assert.Equal("access-2", result.Tokens.AccessToken);
        Assert.Equal(_user.Id, result.User.Id);
        Assert.Equal(_credential.Id, result.User.AuthCredentialId);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RefreshAsync_UnknownToken_ThrowsAndChangesNothing()
    {
        await Assert.ThrowsAsync<InvalidRefreshTokenException>(
            () => _sut.RefreshAsync("never-issued", CancellationToken.None));

        _sessions.DidNotReceive().Add(Arg.Any<RefreshSessionEntity>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RefreshAsync_RevokedSession_ThrowsWithoutTouchingTheFamily()
    {
        MarkRevoked(_session);

        await Assert.ThrowsAsync<InvalidRefreshTokenException>(() => _sut.RefreshAsync(Token, CancellationToken.None));

        _sessions.DidNotReceive().Revoke(Arg.Any<RefreshSessionEntity>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RefreshAsync_ExpiredSession_Throws()
    {
        _clock.UtcNow.Returns(_session.ExpiresAt);

        await Assert.ThrowsAsync<InvalidRefreshTokenException>(() => _sut.RefreshAsync(Token, CancellationToken.None));

        _sessions.DidNotReceive().Add(Arg.Any<RefreshSessionEntity>());
    }

    [Fact]
    public async Task RefreshAsync_RotatedTokenReplayedInsideGraceWindow_ThrowsWithoutRevokingTheFamily()
    {
        _session.MarkRotated(Now.AddSeconds(-_options.RotationReuseGraceSeconds + 1));

        await Assert.ThrowsAsync<InvalidRefreshTokenException>(() => _sut.RefreshAsync(Token, CancellationToken.None));

        _sessions.DidNotReceive().Revoke(Arg.Any<RefreshSessionEntity>());
        await _sessions.DidNotReceive().FindLiveByFamilyAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RefreshAsync_RotatedTokenReplayedAfterGraceWindow_RevokesTheWholeFamilyAndThrows()
    {
        _session.MarkRotated(Now.AddSeconds(-_options.RotationReuseGraceSeconds));
        var newest = SessionOf(_user, "refresh-2", _session.FamilyId);
        _sessions.FindLiveByFamilyAsync(_session.FamilyId, Arg.Any<CancellationToken>()).Returns([_session, newest]);

        await Assert.ThrowsAsync<InvalidRefreshTokenException>(() => _sut.RefreshAsync(Token, CancellationToken.None));

        _sessions.Received(1).Revoke(_session);
        _sessions.Received(1).Revoke(newest);
        _sessions.DidNotReceive().Add(Arg.Any<RefreshSessionEntity>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RefreshAsync_AccountDeleted_ThrowsWithoutRotating()
    {
        _users.FindByIdAsync(_user.Id, Arg.Any<CancellationToken>()).Returns((UserEntity?)null);

        await Assert.ThrowsAsync<InvalidRefreshTokenException>(() => _sut.RefreshAsync(Token, CancellationToken.None));

        Assert.False(_session.IsRotated);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RefreshAsync_ConcurrentRotationWinsTheRace_ThrowsWithoutRevoking()
    {
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new ConcurrencyConflictException(new Exception())));

        await Assert.ThrowsAsync<InvalidRefreshTokenException>(() => _sut.RefreshAsync(Token, CancellationToken.None));

        _sessions.DidNotReceive().Revoke(Arg.Any<RefreshSessionEntity>());
    }
}
