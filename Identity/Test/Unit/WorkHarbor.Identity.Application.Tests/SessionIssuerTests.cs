using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.SharedKernel.Time;
using static WorkHarbor.Identity.Application.Tests.TestData;

namespace WorkHarbor.Identity.Application.Tests;

public class SessionIssuerTests
{
    private readonly IRefreshSessionRepository _sessions = Substitute.For<IRefreshSessionRepository>();
    private readonly IAccessTokenIssuer _accessTokens = Substitute.For<IAccessTokenIssuer>();
    private readonly IClock _clock = Substitute.For<IClock>();
    private readonly SessionOptions _options = new() { RefreshTokenDays = 365 };
    private readonly SessionIssuer _sut;
    private readonly UserEntity _user = AccountOf(PhoneCredential());

    public SessionIssuerTests()
    {
        _clock.UtcNow.Returns(Now);
        _accessTokens.Issue(Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<Guid>()).Returns("access");
        _sut = new SessionIssuer(_sessions, _accessTokens, _options, _clock);
    }

    [Fact]
    public void IssueInNewFamily_StagesAHashedSessionWithSlidingExpiry()
    {
        RefreshSessionEntity? staged = null;
        _sessions.When(s => s.Add(Arg.Any<RefreshSessionEntity>())).Do(call => staged = call.Arg<RefreshSessionEntity>());

        var tokens = _sut.IssueInNewFamily(_user);

        Assert.NotNull(staged);
        Assert.Equal(RefreshSessionEntity.HashToken(tokens.RefreshToken), staged.TokenHash);
        Assert.Equal(Now.AddDays(365), staged.ExpiresAt);
        Assert.Equal(_user.Id, staged.UserId);
        Assert.Equal(_user.AuthCredentialId, staged.AuthCredentialId);
        _accessTokens.Received(1).Issue(_user.Id, _user.AuthCredentialId, staged.Id);
    }

    [Fact]
    public void IssueInNewFamily_RefreshToken_IsBase64UrlOf32RandomBytes()
    {
        var tokens = _sut.IssueInNewFamily(_user);

        Assert.Equal(43, tokens.RefreshToken.Length);
        Assert.All(tokens.RefreshToken, c => Assert.True(char.IsAsciiLetterOrDigit(c) || c is '-' or '_'));
    }

    [Fact]
    public void IssueInNewFamily_CalledTwice_ProducesDifferentTokensAndFamilies()
    {
        var staged = new List<RefreshSessionEntity>();
        _sessions.When(s => s.Add(Arg.Any<RefreshSessionEntity>())).Do(call => staged.AddRange(call.Args().OfType<RefreshSessionEntity>()));

        var first = _sut.IssueInNewFamily(_user);
        var second = _sut.IssueInNewFamily(_user);

        Assert.NotEqual(first.RefreshToken, second.RefreshToken);
        Assert.NotEqual(staged[0].FamilyId, staged[1].FamilyId);
    }

    [Fact]
    public void IssueInFamily_KeepsTheGivenFamily()
    {
        var familyId = Guid.CreateVersion7();
        var staged = new List<RefreshSessionEntity>();
        _sessions.When(s => s.Add(Arg.Any<RefreshSessionEntity>())).Do(call => staged.AddRange(call.Args().OfType<RefreshSessionEntity>()));

        _sut.IssueInFamily(_user, familyId);

        Assert.Equal(familyId, Assert.Single(staged).FamilyId);
    }
}
