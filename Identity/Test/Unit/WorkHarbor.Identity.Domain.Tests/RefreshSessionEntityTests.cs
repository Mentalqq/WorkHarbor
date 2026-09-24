using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Domain.Exceptions;

namespace WorkHarbor.Identity.Domain.Tests;

public class RefreshSessionEntityTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime ExpiresAt = Now.AddDays(365);
    private const string Token = "opaque-token";

    private static RefreshSessionEntity NewSession() =>
        RefreshSessionEntity.Issue(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), Token, ExpiresAt);

    [Fact]
    public void Issue_ValidInput_StoresOnlyTheHashOfTheToken()
    {
        var session = NewSession();

        Assert.Equal(RefreshSessionEntity.HashToken(Token), session.TokenHash);
        Assert.DoesNotContain(Token, session.TokenHash);
        Assert.Equal(64, session.TokenHash.Length);
        Assert.Equal(ExpiresAt, session.ExpiresAt);
        Assert.False(session.IsRotated);
        Assert.False(session.IsRevoked);
    }

    [Fact]
    public void HashToken_DifferentTokens_ProduceDifferentHashes()
    {
        Assert.NotEqual(RefreshSessionEntity.HashToken("a"), RefreshSessionEntity.HashToken("b"));
    }

    [Fact]
    public void Issue_EmptyIds_Throws()
    {
        var id = Guid.CreateVersion7();

        Assert.Throws<DomainRuleViolationException>(() => RefreshSessionEntity.Issue(Guid.Empty, id, id, Token, ExpiresAt));
        Assert.Throws<DomainRuleViolationException>(() => RefreshSessionEntity.Issue(id, Guid.Empty, id, Token, ExpiresAt));
        Assert.Throws<DomainRuleViolationException>(() => RefreshSessionEntity.Issue(id, id, Guid.Empty, Token, ExpiresAt));
    }

    [Fact]
    public void Issue_EmptyToken_Throws()
    {
        var id = Guid.CreateVersion7();

        Assert.Throws<DomainRuleViolationException>(() => RefreshSessionEntity.Issue(id, id, id, "", ExpiresAt));
    }

    [Fact]
    public void IsExpired_BeforeAndAtExpiry_ChangesAtTheExactInstant()
    {
        var session = NewSession();

        Assert.False(session.IsExpired(ExpiresAt.AddTicks(-1)));
        Assert.True(session.IsExpired(ExpiresAt));
    }

    [Fact]
    public void MarkRotated_FreshSession_RecordsTheTime()
    {
        var session = NewSession();

        session.MarkRotated(Now);

        Assert.True(session.IsRotated);
        Assert.Equal(Now, session.RotatedAt);
    }

    [Fact]
    public void MarkRotated_AlreadyRotated_Throws()
    {
        var session = NewSession();
        session.MarkRotated(Now);

        Assert.Throws<DomainRuleViolationException>(() => session.MarkRotated(Now.AddSeconds(1)));
    }

    [Fact]
    public void WasRotatedWithin_InsideAndOutsideTheWindow_ChangesAtTheBoundary()
    {
        var session = NewSession();
        session.MarkRotated(Now);
        var window = TimeSpan.FromSeconds(10);

        Assert.True(session.WasRotatedWithin(window, Now.AddSeconds(9)));
        Assert.False(session.WasRotatedWithin(window, Now.AddSeconds(10)));
    }

    [Fact]
    public void WasRotatedWithin_NeverRotated_IsFalse()
    {
        Assert.False(NewSession().WasRotatedWithin(TimeSpan.FromDays(1), Now));
    }
}
