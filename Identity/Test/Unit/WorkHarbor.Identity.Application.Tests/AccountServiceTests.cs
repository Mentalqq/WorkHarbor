using WorkHarbor.Identity.Application.Accounts;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Application.Users;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Domain.Enums;
using WorkHarbor.SharedKernel.Time;
using static WorkHarbor.Identity.Application.Tests.TestData;

namespace WorkHarbor.Identity.Application.Tests;

public class AccountServiceTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IAuthCredentialRepository _credentials = Substitute.For<IAuthCredentialRepository>();
    private readonly IRefreshSessionRepository _sessions = Substitute.For<IRefreshSessionRepository>();
    private readonly IAccessTokenIssuer _accessTokens = Substitute.For<IAccessTokenIssuer>();
    private readonly IIdentityUnitOfWork _unitOfWork = Substitute.For<IIdentityUnitOfWork>();
    private readonly IClock _clock = Substitute.For<IClock>();
    private readonly SessionOptions _options = new() { MaxAccountsPerAuthCredential = 3 };
    private readonly AuthCredentialEntity _credential = PhoneCredential();
    private readonly UserEntity _current;
    private readonly RefreshSessionEntity _currentSession;
    private readonly AccountService _sut;

    public AccountServiceTests()
    {
        _current = AccountOf(_credential, "Ann");
        _currentSession = SessionOf(_current, "current-token");

        _clock.UtcNow.Returns(Now);
        _accessTokens.Issue(Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<Guid>()).Returns("access");
        _credentials.FindByIdAsync(_credential.Id, Arg.Any<CancellationToken>()).Returns(_credential);
        _users.FindByIdAsync(_current.Id, Arg.Any<CancellationToken>()).Returns(_current);
        _users.CountByAuthCredentialAsync(_credential.Id, Arg.Any<CancellationToken>()).Returns(1);
        _sessions.FindByIdAsync(_currentSession.Id, Arg.Any<CancellationToken>()).Returns(_currentSession);

        var issuer = new SessionIssuer(_sessions, _accessTokens, _options, _clock);
        _sut = new AccountService(_users, _credentials, new LiveSessionGuard(_sessions, _clock), issuer, _unitOfWork, _options);
    }

    [Fact]
    public async Task ListAsync_CredentialWithTwoAccounts_ReturnsSummariesInTheRepositoryOrder()
    {
        var first = AccountOf(_credential, "Ann");
        first.SetRole(Role.Client);
        var second = AccountOf(_credential, "Ann");
        _users.ListByAuthCredentialAsync(_credential.Id, Arg.Any<CancellationToken>()).Returns([first, second]);

        var accounts = await _sut.ListAsync(_credential.Id, CancellationToken.None);

        Assert.Equal([first.Id, second.Id], accounts.Select(a => a.Id));
        Assert.Equal(Role.Client, accounts[0].Role);
        Assert.Null(accounts[1].Role);
        Assert.All(accounts, a => Assert.False(a.IsRegistrationComplete));
    }

    [Fact]
    public async Task AddAsync_CurrentAccount_CopiesTheFullNameStartsANewFamilyAndKeepsTheCurrentSession()
    {
        _current.SetRole(Role.Specialist);
        var added = new List<UserEntity>();
        var issued = new List<RefreshSessionEntity>();
        _users.When(u => u.Add(Arg.Any<UserEntity>())).Do(call => added.AddRange(call.Args().OfType<UserEntity>()));
        _sessions.When(s => s.Add(Arg.Any<RefreshSessionEntity>())).Do(call => issued.AddRange(call.Args().OfType<RefreshSessionEntity>()));

        var result = await _sut.AddAsync(_current.Id, _currentSession.Id, CancellationToken.None);

        var account = Assert.Single(added);
        var session = Assert.Single(issued);
        Assert.NotEqual(_current.Id, account.Id);
        Assert.Equal(_credential.Id, account.AuthCredentialId);
        Assert.Equal("Ann", account.FullName);
        Assert.Null(account.Role);
        Assert.Null(account.Location);
        Assert.Equal(account.Id, session.UserId);
        Assert.NotEqual(_currentSession.FamilyId, session.FamilyId);
        Assert.Equal(account.Id, result.User.Id);
        Assert.Equal(_credential.Id, result.User.AuthCredentialId);
        _sessions.DidNotReceive().Revoke(Arg.Any<RefreshSessionEntity>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddAsync_CurrentSessionDoesNotExist_IsRefusedWithoutSaving()
    {
        _sessions.FindByIdAsync(_currentSession.Id, Arg.Any<CancellationToken>()).Returns((RefreshSessionEntity?)null);

        await Assert.ThrowsAsync<SessionEndedException>(
            () => _sut.AddAsync(_current.Id, _currentSession.Id, CancellationToken.None));

        _users.DidNotReceive().Add(Arg.Any<UserEntity>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddAsync_CurrentSessionRevoked_IsRefused()
    {
        MarkRevoked(_currentSession);

        await Assert.ThrowsAsync<SessionEndedException>(
            () => _sut.AddAsync(_current.Id, _currentSession.Id, CancellationToken.None));

        _users.DidNotReceive().Add(Arg.Any<UserEntity>());
    }

    [Fact]
    public async Task AddAsync_CurrentSessionExpired_IsRefused()
    {
        _clock.UtcNow.Returns(_currentSession.ExpiresAt);

        await Assert.ThrowsAsync<SessionEndedException>(
            () => _sut.AddAsync(_current.Id, _currentSession.Id, CancellationToken.None));

        _users.DidNotReceive().Add(Arg.Any<UserEntity>());
    }

    [Fact]
    public async Task AddAsync_CredentialAlreadyAtTheAccountLimit_Throws()
    {
        _users.CountByAuthCredentialAsync(_credential.Id, Arg.Any<CancellationToken>()).Returns(3);

        await Assert.ThrowsAsync<AccountLimitReachedException>(
            () => _sut.AddAsync(_current.Id, _currentSession.Id, CancellationToken.None));

        _users.DidNotReceive().Add(Arg.Any<UserEntity>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddAsync_OneBelowTheLimit_IsAllowed()
    {
        _users.CountByAuthCredentialAsync(_credential.Id, Arg.Any<CancellationToken>()).Returns(2);

        await _sut.AddAsync(_current.Id, _currentSession.Id, CancellationToken.None);

        _users.Received(1).Add(Arg.Any<UserEntity>());
    }

    [Fact]
    public async Task AddAsync_CurrentAccountNoLongerExists_ThrowsWithoutSaving()
    {
        _users.FindByIdAsync(_current.Id, Arg.Any<CancellationToken>()).Returns((UserEntity?)null);

        await Assert.ThrowsAsync<UserNotFoundException>(
            () => _sut.AddAsync(_current.Id, _currentSession.Id, CancellationToken.None));

        _users.DidNotReceive().Add(Arg.Any<UserEntity>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
