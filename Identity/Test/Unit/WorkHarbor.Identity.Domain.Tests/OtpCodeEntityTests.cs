using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Domain.Exceptions;

namespace WorkHarbor.Identity.Domain.Tests;

public class OtpCodeEntityTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
    private const string Phone = "+380501234567";
    private const string Code = "123456";

    private static OtpCodeEntity NewCode() => OtpCodeEntity.Issue(Phone, Code, Now);

    [Fact]
    public void Issue_ValidInput_ExpiresFiveMinutesLaterAndStoresTheCode()
    {
        var code = NewCode();

        Assert.Equal(Now.AddMinutes(5), code.ExpiresAt);
        Assert.Equal(0, code.Attempts);
        Assert.Null(code.ConsumedAt);
        Assert.Equal(Code, code.Code);
    }

    [Fact]
    public void Issue_InvalidPhone_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => OtpCodeEntity.Issue("12345", Code, Now));
    }

    [Fact]
    public void Matches_RightCode_IsTrue()
    {
        Assert.True(NewCode().Matches(Code));
    }

    [Fact]
    public void Matches_WrongCode_IsFalse()
    {
        Assert.False(NewCode().Matches("654321"));
    }

    [Fact]
    public void IsUsable_FreshCode_IsTrue()
    {
        Assert.True(NewCode().IsUsable(Now.AddMinutes(1)));
    }

    [Fact]
    public void IsUsable_AtExpiry_IsFalse()
    {
        var code = NewCode();

        Assert.False(code.IsUsable(code.ExpiresAt));
    }

    [Fact]
    public void IsUsable_FourFailedAttempts_IsStillTrue()
    {
        var code = NewCode();

        for (var i = 0; i < OtpCodeEntity.MaxFailedAttempts - 1; i++)
            code.RegisterFailedAttempt();

        Assert.True(code.IsUsable(Now));
    }

    [Fact]
    public void IsUsable_FiveFailedAttempts_IsFalse()
    {
        var code = NewCode();

        for (var i = 0; i < OtpCodeEntity.MaxFailedAttempts; i++)
            code.RegisterFailedAttempt();

        Assert.False(code.IsUsable(Now));
    }

    [Fact]
    public void Consume_UsableCode_MarksItConsumed()
    {
        var code = NewCode();

        code.Consume(Now.AddMinutes(1));

        Assert.Equal(Now.AddMinutes(1), code.ConsumedAt);
        Assert.False(code.IsUsable(Now.AddMinutes(1)));
    }

    [Fact]
    public void Consume_Twice_Throws()
    {
        var code = NewCode();
        code.Consume(Now);

        Assert.Throws<DomainRuleViolationException>(() => code.Consume(Now));
    }

    [Fact]
    public void Consume_Expired_Throws()
    {
        var code = NewCode();

        Assert.Throws<DomainRuleViolationException>(() => code.Consume(Now.AddMinutes(6)));
    }

    [Fact]
    public void Invalidate_UnconsumedCode_MakesItUnusable()
    {
        var code = NewCode();

        code.Invalidate(Now);

        Assert.False(code.IsUsable(Now));
    }

    [Fact]
    public void Invalidate_AlreadyConsumed_KeepsTheOriginalTimestamp()
    {
        var code = NewCode();
        code.Consume(Now);

        code.Invalidate(Now.AddMinutes(1));

        Assert.Equal(Now, code.ConsumedAt);
    }
}
