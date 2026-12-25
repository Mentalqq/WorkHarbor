using WorkHarbor.Bookings.Domain.Enums;
using WorkHarbor.Bookings.Domain.Rules;

namespace WorkHarbor.Bookings.Domain.Tests;

public class BookingRulesTests
{
    private static readonly DateTime Now = Bookings.Now;

    [Theory]
    [InlineData(-1, BookingStatus.Expired)]
    [InlineData(0, BookingStatus.Expired)]
    [InlineData(1, BookingStatus.Held)]
    public void EffectiveStatus_Hold_ExpiresAtItsInstant(int ticksLeft, BookingStatus expected)
    {
        Assert.Equal(expected, BookingRules.EffectiveStatus(BookingStatus.Held, Now.AddTicks(ticksLeft), Now.AddDays(1), Now));
    }

    [Theory]
    [InlineData(-1, BookingStatus.NotStarted)]
    [InlineData(0, BookingStatus.NotStarted)]
    [InlineData(1, BookingStatus.Confirmed)]
    public void EffectiveStatus_Confirmed_BecomesNotStartedADayAfterItsEnd(int ticksLeft, BookingStatus expected)
    {
        var endsAt = Now.AddHours(-24).AddTicks(ticksLeft);

        Assert.Equal(expected, BookingRules.EffectiveStatus(BookingStatus.Confirmed, null, endsAt, Now));
    }

    [Theory]
    [InlineData(BookingStatus.InProgress)]
    [InlineData(BookingStatus.Done)]
    [InlineData(BookingStatus.CancelledByClient)]
    public void EffectiveStatus_LongPastAndNotConfirmed_IsUnchanged(BookingStatus status)
    {
        Assert.Equal(status, BookingRules.EffectiveStatus(status, null, Now.AddDays(-30), Now));
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(1, true)]
    public void CanStart_Confirmed_FromTwoHoursBeforeTheStart(int ticksPast, bool expected)
    {
        var startsAt = Now.AddHours(2).AddTicks(-ticksPast);

        Assert.Equal(expected, BookingRules.CanStart(BookingStatus.Confirmed, startsAt, Now));
    }

    [Theory]
    [InlineData(BookingStatus.Held, true, false)]
    [InlineData(BookingStatus.Confirmed, true, false)]
    [InlineData(BookingStatus.InProgress, true, false)]
    [InlineData(BookingStatus.Done, false, false)]
    [InlineData(BookingStatus.Declined, false, false)]
    [InlineData(BookingStatus.CancelledByClient, false, true)]
    [InlineData(BookingStatus.CancelledBySpecialist, false, true)]
    [InlineData(BookingStatus.Expired, false, false)]
    [InlineData(BookingStatus.NotStarted, false, false)]
    public void Status_BlockingAndCancelled(BookingStatus status, bool blocking, bool cancelled)
    {
        Assert.Equal(blocking, BookingRules.IsBlocking(status));
        Assert.Equal(cancelled, BookingRules.IsCancelled(status));
    }

    // The stored numbers are written into SQL.
    [Fact]
    public void Status_NumbersNeverChange()
    {
        Assert.Equal([1, 2, 3, 4, 5, 6, 7, 8, 9], Enum.GetValues<BookingStatus>().Select(status => (int)status));
    }
}
