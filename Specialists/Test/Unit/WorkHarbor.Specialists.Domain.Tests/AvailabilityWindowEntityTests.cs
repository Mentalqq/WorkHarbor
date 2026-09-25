using WorkHarbor.Specialists.Domain.Entities;
using WorkHarbor.Specialists.Domain.Enums;
using WorkHarbor.Specialists.Domain.Exceptions;

namespace WorkHarbor.Specialists.Domain.Tests;

public class AvailabilityWindowEntityTests
{
    private static readonly Guid ProfileId = Guid.CreateVersion7();

    [Fact]
    public void Create_DaytimeWindow_SetsFieldsAndIsNotOvernight()
    {
        var window = AvailabilityWindowEntity.Create(ProfileId, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(18, 0));

        Assert.Equal(DayOfWeek.Monday, window.DayOfWeek);
        Assert.Equal(new TimeOnly(9, 0), window.StartTime);
        Assert.Equal(new TimeOnly(18, 0), window.EndTime);
        Assert.False(window.IsOvernight);
    }

    [Fact]
    public void Create_EndEarlierThanStart_IsOvernight()
    {
        var window = AvailabilityWindowEntity.Create(ProfileId, DayOfWeek.Monday, new TimeOnly(22, 0), new TimeOnly(6, 0));

        Assert.True(window.IsOvernight);
    }

    [Fact]
    public void Create_EndEqualToStart_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => AvailabilityWindowEntity.Create(ProfileId, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(9, 0)));
    }

    [Theory]
    [InlineData(0, 0, 30, 0, 18, 0, 0)]
    [InlineData(9, 0, 0, 500, 18, 0, 0)]
    [InlineData(9, 0, 5, 0, 18, 0, 0)]
    public void Create_TimeWithSecondsOrMilliseconds_Throws(int startH, int startM, int startS, int startMs, int endH, int endM, int endS)
    {
        Assert.Throws<DomainRuleViolationException>(() => AvailabilityWindowEntity.Create(
            ProfileId,
            DayOfWeek.Monday,
            new TimeOnly(startH, startM, startS, startMs),
            new TimeOnly(endH, endM, endS)));
    }

    [Fact]
    public void Create_EmptyProfileId_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => AvailabilityWindowEntity.Create(Guid.Empty, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(18, 0)));
    }

    [Fact]
    public void Create_UndefinedDay_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => AvailabilityWindowEntity.Create(ProfileId, (DayOfWeek)9, new TimeOnly(9, 0), new TimeOnly(18, 0)));
    }

    [Fact]
    public void PaymentMethodCreate_UndefinedMethod_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => SpecialistPaymentMethodEntity.Create(ProfileId, (PaymentMethod)9));
    }

    [Fact]
    public void PaymentMethodCreate_DefinedMethod_SetsFields()
    {
        var method = SpecialistPaymentMethodEntity.Create(ProfileId, PaymentMethod.DirectTransfer);

        Assert.Equal(ProfileId, method.SpecialistProfileId);
        Assert.Equal(PaymentMethod.DirectTransfer, method.Method);
    }
}
