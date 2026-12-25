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
        Assert.Equal(expected, BookingRules.EffectiveStatus(BookingStatus.Held, Now.AddTicks(ticksLeft), Now));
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
    public void Status_BlockingAndCancelled(BookingStatus status, bool blocking, bool cancelled)
    {
        Assert.Equal(blocking, BookingRules.IsBlocking(status));
        Assert.Equal(cancelled, BookingRules.IsCancelled(status));
    }

    // The stored numbers are written into SQL.
    [Fact]
    public void Status_NumbersNeverChange()
    {
        Assert.Equal([1, 2, 3, 4, 5, 6, 7, 8], Enum.GetValues<BookingStatus>().Select(status => (int)status));
    }
}
