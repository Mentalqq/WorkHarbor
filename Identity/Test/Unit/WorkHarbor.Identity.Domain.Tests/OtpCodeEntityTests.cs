using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.Identity.Domain.Tests;

public class OtpCodeEntityTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
    private const string Phone = "+380501234567";
    private const string CodeHash = "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92";

    private static OtpCodeEntity NewCode() => OtpCodeEntity.Issue(Phone, CodeHash, Now);

    [Fact]
    public void Issue_ValidInput_ExpiresFiveMinutesLaterAndStoresTheHash()
    {
        var code = NewCode();

        Assert.Equal(Now.AddMinutes(5), code.ExpiresAt);
        Assert.Equal(0, code.Attempts);
        Assert.Null(code.ConsumedAt);
        Assert.Equal(CodeHash, code.CodeHash);
    }

    [Fact]
    public void Issue_InvalidPhone_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => OtpCodeEntity.Issue("12345", CodeHash, Now));
    }

    [Fact]
    public void Matches_SameHash_IsTrue()
    {
        Assert.True(NewCode().Matches(CodeHash));
    }

    [Fact]
    public void Matches_OtherHash_IsFalse()
    {
        Assert.False(NewCode().Matches(new string('0', 64)));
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
    public void Redeem_UsableCode_MarksItConsumedAndRedeemed()
    {
        var code = NewCode();

        code.Redeem(Now.AddMinutes(1));

        Assert.Equal(Now.AddMinutes(1), code.ConsumedAt);
        Assert.Equal(Now.AddMinutes(1), code.RedeemedAt);
        Assert.False(code.IsUsable(Now.AddMinutes(1)));
    }

    [Fact]
    public void Redeem_Twice_Throws()
    {
        var code = NewCode();
        code.Redeem(Now);

        Assert.Throws<DomainRuleViolationException>(() => code.Redeem(Now));
    }

    [Fact]
    public void Redeem_Expired_Throws()
    {
        var code = NewCode();

        Assert.Throws<DomainRuleViolationException>(() => code.Redeem(Now.AddMinutes(6)));
    }

    [Fact]
    public void Invalidate_UnconsumedCode_MakesItUnusable()
    {
        var code = NewCode();

        code.Invalidate(Now);

        Assert.False(code.IsUsable(Now));
        Assert.Null(code.RedeemedAt);
    }

    [Fact]
    public void Invalidate_AlreadyConsumed_KeepsTheOriginalTimestamp()
    {
        var code = NewCode();
        code.Redeem(Now);

        code.Invalidate(Now.AddMinutes(1));

        Assert.Equal(Now, code.ConsumedAt);
    }
}
