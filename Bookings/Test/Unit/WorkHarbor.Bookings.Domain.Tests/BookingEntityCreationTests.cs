using WorkHarbor.Bookings.Domain.Entities;
using WorkHarbor.Bookings.Domain.Enums;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.Bookings.Domain.Tests;

public class BookingEntityCreationTests
{
    private static readonly DateTime Now = Bookings.Now;

    [Fact]
    public void Create_FarStart_HoldsSixtyMinutesAndExpiresAfterADay()
    {
        var startsAt = Now.AddDays(3);

        var booking = Bookings.Held(startsAt);

        Assert.Equal(BookingStatus.Held, booking.Status);
        Assert.Equal(startsAt.AddMinutes(60), booking.EndsAt);
        Assert.Equal(Now.AddHours(24), booking.ExpiresAt);
    }

    [Fact]
    public void Create_StartWithinADay_ExpiresAtTheStart()
    {
        var booking = Bookings.Held(Now.AddHours(5));

        Assert.Equal(Now.AddHours(5), booking.ExpiresAt);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_StartNotInTheFuture_Throws(int minutes)
    {
        Assert.Throws<DomainRuleViolationException>(() => Bookings.Held(Now.AddMinutes(minutes)));
    }

    [Fact]
    public void Create_StartExactlySixtyDaysAhead_IsAccepted()
    {
        Assert.Equal(Now.AddDays(60), Bookings.Held(Now.AddDays(60)).StartsAt);
    }

    [Fact]
    public void Create_StartBeyondSixtyDays_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => Bookings.Held(Now.AddDays(60).AddMinutes(1)));
    }

    [Fact]
    public void Create_StartWithSeconds_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => Bookings.Held(Now.AddDays(1).AddSeconds(30)));
    }

    [Fact]
    public void Create_BookingYourself_Throws()
    {
        var draft = Bookings.Draft() with { SpecialistUserId = Bookings.Client };

        Assert.Throws<DomainRuleViolationException>(() => BookingEntity.Create(draft, Now));
    }

    [Theory]
    [InlineData("  call first ", "call first")]
    [InlineData("   ", null)]
    [InlineData(null, null)]
    public void Create_Note_IsTrimmedOrAbsent(string? note, string? expected)
    {
        Assert.Equal(expected, BookingEntity.Create(Bookings.Draft(note: note), Now).Note);
    }

    [Fact]
    public void Create_NoteTooLong_Throws()
    {
        var draft = Bookings.Draft(note: new string('a', 501));

        Assert.Throws<DomainRuleViolationException>(() => BookingEntity.Create(draft, Now));
    }
}
