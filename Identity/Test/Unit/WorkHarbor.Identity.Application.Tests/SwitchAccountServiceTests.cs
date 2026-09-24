using WorkHarbor.Identity.Application.Accounts;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Application.Users;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.SharedKernel.Time;
using static WorkHarbor.Identity.Application.Tests.TestData;

namespace WorkHarbor.Identity.Application.Tests;

public class SwitchAccountServiceTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IAuthCredentialRepository _credentials = Substitute.For<IAuthCredentialRepository>();
    private readonly IRefreshSessionRepository _sessions = Substitute.For<IRefreshSessionRepository>();
    private readonly IAccessTokenIssuer _accessTokens = Substitute.For<IAccessTokenIssuer>();
    private readonly IIdentityUnitOfWork _unitOfWork = Substitute.For<IIdentityUnitOfWork>();
    private readonly IClock _clock = Substitute.For<IClock>();
    private readonly AuthCredentialEntity _credential = PhoneCredential();
    private readonly UserEntity _current;
    private readonly UserEntity _other;
    private readonly RefreshSessionEntity _currentSession;
    private readonly SwitchAccountService _sut;

    public SwitchAccountServiceTests()
    {
        _current = AccountOf(_credential, "Ann");
        _other = AccountOf(_credential, "Ann");
        _currentSession = SessionOf(_current, "current-token");

        _clock.UtcNow.Returns(Now);
        _accessTokens.Issue(Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<Guid>()).Returns("access");
        _credentials.FindByIdAsync(_credential.Id, Arg.Any<CancellationToken>()).Returns(_credential);
        _users.FindByIdAsync(_other.Id, Arg.Any<CancellationToken>()).Returns(_other);
        _sessions.FindByIdAsync(_currentSession.Id, Arg.Any<CancellationToken>()).Returns(_currentSession);
        _sessions.FindLiveByFamilyAsync(_currentSession.FamilyId, Arg.Any<CancellationToken>()).Returns([_currentSession]);

        var issuer = new SessionIssuer(_sessions, _accessTokens, new SessionOptions(), _clock);
        _sut = new SwitchAccountService(
            _users, _credentials, new LiveSessionGuard(_sessions, _clock), new SessionRevoker(_sessions), issuer, _unitOfWork);
    }

    [Fact]
    public async Task SwitchAsync_SiblingAccount_RevokesTheCurrentFamilyAndStartsANewFamilyForTheTarget()
    {
        var earlierRotation = SessionOf(_current, "earlier-token", _currentSession.FamilyId);
        _sessions.FindLiveByFamilyAsync(_currentSession.FamilyId, Arg.Any<CancellationToken>())
            .Returns([earlierRotation, _currentSession]);
        var issued = new List<RefreshSessionEntity>();
        _sessions.When(s => s.Add(Arg.Any<RefreshSessionEntity>())).Do(call => issued.AddRange(call.Args().OfType<RefreshSessionEntity>()));

        var result = await _sut.SwitchAsync(_currentSession.Id, _credential.Id, _other.Id, CancellationToken.None);

        _sessions.Received(1).Revoke(_currentSession);
        _sessions.Received(1).Revoke(earlierRotation);
        var session = Assert.Single(issued);
        Assert.Equal(_other.Id, session.UserId);
        Assert.NotEqual(_currentSession.FamilyId, session.FamilyId);
        Assert.Equal(_other.Id, result.User.Id);
        Assert.Equal("access", result.Tokens.AccessToken);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SwitchAsync_AccountOfAnotherCredential_ThrowsNotFoundAndChangesNothing()
    {
        var foreign = AccountOf(AuthCredentialEntity.CreateFromPhone("+380507654321"));
        _users.FindByIdAsync(foreign.Id, Arg.Any<CancellationToken>()).Returns(foreign);

        await Assert.ThrowsAsync<AccountNotFoundException>(
            () => _sut.SwitchAsync(_currentSession.Id, _credential.Id, foreign.Id, CancellationToken.None));

        _sessions.DidNotReceive().Revoke(Arg.Any<RefreshSessionEntity>());
        _sessions.DidNotReceive().Add(Arg.Any<RefreshSessionEntity>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SwitchAsync_UnknownAccount_ThrowsTheSameNotFound()
    {
        await Assert.ThrowsAsync<AccountNotFoundException>(
            () => _sut.SwitchAsync(_currentSession.Id, _credential.Id, Guid.CreateVersion7(), CancellationToken.None));

        _sessions.DidNotReceive().Revoke(Arg.Any<RefreshSessionEntity>());
    }

    [Fact]
    public async Task SwitchAsync_CurrentSessionDoesNotExist_IsRefusedAndIssuesNothing()
    {
        _sessions.FindByIdAsync(_currentSession.Id, Arg.Any<CancellationToken>()).Returns((RefreshSessionEntity?)null);

        await Assert.ThrowsAsync<SessionEndedException>(
            () => _sut.SwitchAsync(_currentSession.Id, _credential.Id, _other.Id, CancellationToken.None));

        _sessions.DidNotReceive().Add(Arg.Any<RefreshSessionEntity>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SwitchAsync_CurrentSessionRevoked_IsRefused()
    {
        MarkRevoked(_currentSession);

        await Assert.ThrowsAsync<SessionEndedException>(
            () => _sut.SwitchAsync(_currentSession.Id, _credential.Id, _other.Id, CancellationToken.None));

        _sessions.DidNotReceive().Add(Arg.Any<RefreshSessionEntity>());
    }

    [Fact]
    public async Task SwitchAsync_CurrentSessionExpired_IsRefused()
    {
        _clock.UtcNow.Returns(_currentSession.ExpiresAt);

        await Assert.ThrowsAsync<SessionEndedException>(
            () => _sut.SwitchAsync(_currentSession.Id, _credential.Id, _other.Id, CancellationToken.None));

        _sessions.DidNotReceive().Add(Arg.Any<RefreshSessionEntity>());
    }

    [Fact]
    public async Task SwitchAsync_CurrentSessionAlreadyRotated_StillWorksBecauseItsFamilyIsLive()
    {
        _currentSession.MarkRotated(Now.AddMinutes(-1));

        var result = await _sut.SwitchAsync(_currentSession.Id, _credential.Id, _other.Id, CancellationToken.None);

        Assert.Equal(_other.Id, result.User.Id);
    }
}
