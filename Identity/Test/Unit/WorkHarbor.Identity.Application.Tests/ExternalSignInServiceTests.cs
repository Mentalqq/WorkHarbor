using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Application.Users;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Domain.Enums;
using WorkHarbor.Identity.Domain.Exceptions;
using WorkHarbor.SharedKernel.Time;
using static WorkHarbor.Identity.Application.Tests.TestData;

namespace WorkHarbor.Identity.Application.Tests;

public class ExternalSignInServiceTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IAuthCredentialRepository _credentials = Substitute.For<IAuthCredentialRepository>();
    private readonly IRefreshSessionRepository _sessions = Substitute.For<IRefreshSessionRepository>();
    private readonly IAccessTokenIssuer _accessTokens = Substitute.For<IAccessTokenIssuer>();
    private readonly IExternalIdentityValidator _validator = Substitute.For<IExternalIdentityValidator>();
    private readonly IIdentityUnitOfWork _unitOfWork = Substitute.For<IIdentityUnitOfWork>();
    private readonly IClock _clock = Substitute.For<IClock>();
    private readonly ExternalSignInService _sut;

    public ExternalSignInServiceTests()
    {
        _clock.UtcNow.Returns(Now);
        _accessTokens.Issue(Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<Guid>()).Returns("access");

        var issuer = new SessionIssuer(_sessions, _accessTokens, new SessionOptions(), _clock);
        _sut = new ExternalSignInService(_validator, new SignInCompletionService(_credentials, _users, issuer, _unitOfWork));
    }

    [Fact]
    public async Task SignInAsync_FirstSightOfIdentity_CreatesCredentialAndAccountWithProviderDetails()
    {
        _validator.ValidateAsync(AuthProvider.Google, "token", Arg.Any<CancellationToken>())
            .Returns(new ExternalIdentity("sub-1", "ann@example.com", "Ann Lee", null));
        _credentials.FindByIdentityAsync(AuthProvider.Google, "sub-1", Arg.Any<CancellationToken>()).Returns((AuthCredentialEntity?)null);
        AuthCredentialEntity? credential = null;
        UserEntity? account = null;
        _credentials.When(c => c.Add(Arg.Any<AuthCredentialEntity>())).Do(call => credential = call.Arg<AuthCredentialEntity>());
        _users.When(u => u.Add(Arg.Any<UserEntity>())).Do(call => account = call.Arg<UserEntity>());

        var session = await _sut.SignInAsync(AuthProvider.Google, "token", CancellationToken.None);

        Assert.NotNull(credential);
        Assert.NotNull(account);
        Assert.Equal(AuthProvider.Google, credential.Provider);
        Assert.Equal("sub-1", credential.ExternalSubject);
        Assert.Equal(credential.Id, account.AuthCredentialId);
        Assert.Equal("Ann Lee", session.User.FullName);
        Assert.Equal("ann@example.com", session.User.Email);
        Assert.Null(session.User.Phone);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SignInAsync_KnownCredential_ReusesCredentialAndAccountAndStartsAFreshSession()
    {
        var credential = AuthCredentialEntity.CreateFromExternal(AuthProvider.Apple, "sub-2", null);
        var oldest = AccountOf(credential);
        _validator.ValidateAsync(AuthProvider.Apple, "token", Arg.Any<CancellationToken>())
            .Returns(new ExternalIdentity("sub-2", null, "Ignored For Known Credential", null));
        _credentials.FindByIdentityAsync(AuthProvider.Apple, "sub-2", Arg.Any<CancellationToken>()).Returns(credential);
        _users.FindOldestByAuthCredentialForUpdateAsync(credential.Id, Arg.Any<CancellationToken>()).Returns(oldest);
        var issued = new List<RefreshSessionEntity>();
        _sessions.When(s => s.Add(Arg.Any<RefreshSessionEntity>())).Do(call => issued.AddRange(call.Args().OfType<RefreshSessionEntity>()));

        var session = await _sut.SignInAsync(AuthProvider.Apple, "token", CancellationToken.None);

        Assert.Equal(oldest.Id, session.User.Id);
        Assert.Null(session.User.FullName);
        _credentials.DidNotReceive().Add(Arg.Any<AuthCredentialEntity>());
        _users.DidNotReceive().Add(Arg.Any<UserEntity>());
        Assert.Equal(oldest.Id, Assert.Single(issued).UserId);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SignInAsync_KnownCredentialWithNewPicture_RefreshesTheAccountsExternalPhotoUrl()
    {
        var credential = AuthCredentialEntity.CreateFromExternal(AuthProvider.Google, "sub-4", null);
        var account = AccountOf(credential);
        account.SetExternalPhotoUrl("https://example.com/old.jpg");
        _validator.ValidateAsync(AuthProvider.Google, "token", Arg.Any<CancellationToken>())
            .Returns(new ExternalIdentity("sub-4", null, null, "https://example.com/new.jpg"));
        _credentials.FindByIdentityAsync(AuthProvider.Google, "sub-4", Arg.Any<CancellationToken>()).Returns(credential);
        _users.FindOldestByAuthCredentialForUpdateAsync(credential.Id, Arg.Any<CancellationToken>()).Returns(account);

        var session = await _sut.SignInAsync(AuthProvider.Google, "token", CancellationToken.None);

        Assert.Equal("https://example.com/new.jpg", account.ExternalPhotoUrl);
        Assert.Equal("https://example.com/new.jpg", session.User.ExternalPhotoUrl);
    }

    [Fact]
    public async Task SignInAsync_KnownCredentialWithNoPicture_ClearsTheAccountsExternalPhotoUrl()
    {
        var credential = AuthCredentialEntity.CreateFromExternal(AuthProvider.Google, "sub-5", null);
        var account = AccountOf(credential);
        account.SetExternalPhotoUrl("https://example.com/old.jpg");
        _validator.ValidateAsync(AuthProvider.Google, "token", Arg.Any<CancellationToken>())
            .Returns(new ExternalIdentity("sub-5", null, null, null));
        _credentials.FindByIdentityAsync(AuthProvider.Google, "sub-5", Arg.Any<CancellationToken>()).Returns(credential);
        _users.FindOldestByAuthCredentialForUpdateAsync(credential.Id, Arg.Any<CancellationToken>()).Returns(account);

        await _sut.SignInAsync(AuthProvider.Google, "token", CancellationToken.None);

        Assert.Null(account.ExternalPhotoUrl);
    }

    [Fact]
    public async Task SignInAsync_FirstSightWithPicture_StoresItOnTheNewAccount()
    {
        _validator.ValidateAsync(AuthProvider.Google, "token", Arg.Any<CancellationToken>())
            .Returns(new ExternalIdentity("sub-6", null, "Ann", "https://example.com/a.jpg"));
        _credentials.FindByIdentityAsync(AuthProvider.Google, "sub-6", Arg.Any<CancellationToken>()).Returns((AuthCredentialEntity?)null);

        var session = await _sut.SignInAsync(AuthProvider.Google, "token", CancellationToken.None);

        Assert.Equal("https://example.com/a.jpg", session.User.ExternalPhotoUrl);
    }

    [Fact]
    public async Task SignInAsync_RejectedToken_ThrowsAndCreatesNothing()
    {
        _validator.ValidateAsync(AuthProvider.Google, "bad", Arg.Any<CancellationToken>())
            .Returns<ExternalIdentity>(_ => throw new InvalidExternalTokenException());

        await Assert.ThrowsAsync<InvalidExternalTokenException>(
            () => _sut.SignInAsync(AuthProvider.Google, "bad", CancellationToken.None));

        _credentials.DidNotReceive().Add(Arg.Any<AuthCredentialEntity>());
    }

    [Fact]
    public async Task SignInAsync_PhoneProvider_ThrowsBeforeAnyLookup()
    {
        await Assert.ThrowsAsync<DomainRuleViolationException>(
            () => _sut.SignInAsync(AuthProvider.Phone, "token", CancellationToken.None));

        await _credentials.DidNotReceive().FindByIdentityAsync(
            Arg.Any<AuthProvider>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SignInAsync_LosesFirstSignInRace_AdoptsTheWinnersCredential()
    {
        var winner = AuthCredentialEntity.CreateFromExternal(AuthProvider.Google, "sub-3", null);
        var winnersAccount = AccountOf(winner);
        _validator.ValidateAsync(AuthProvider.Google, "token", Arg.Any<CancellationToken>())
            .Returns(new ExternalIdentity("sub-3", null, null, null));
        _credentials.FindByIdentityAsync(AuthProvider.Google, "sub-3", Arg.Any<CancellationToken>())
            .Returns((AuthCredentialEntity?)null, winner);
        _users.FindOldestByAuthCredentialForUpdateAsync(winner.Id, Arg.Any<CancellationToken>()).Returns(winnersAccount);
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new DuplicateAuthCredentialException(new Exception())), Task.CompletedTask);

        var session = await _sut.SignInAsync(AuthProvider.Google, "token", CancellationToken.None);

        Assert.Equal(winnersAccount.Id, session.User.Id);
        Assert.Equal(winner.Id, session.User.AuthCredentialId);
    }
}
