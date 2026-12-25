using WorkHarbor.Bookings.Domain.Scheduling;

namespace WorkHarbor.Bookings.Domain.Tests;

public class FreeStartTimesTests
{
    private static readonly DateTime Now = Bookings.Now;

    private static DateTime At(int hour, int minute = 0, int day = 2) => new(2026, 6, day, hour, minute, 0, DateTimeKind.Utc);

    private static TimeRange Range(DateTime start, DateTime end) => new(start, end);

    private static readonly TimeRange[] Working = [new(At(9), At(17))];

    [Fact]
    public void Calculate_NothingBooked_ReturnsTheWorkingHours()
    {
        var free = FreeStartTimes.Calculate(Working, [], Now);

        Assert.Equal(Working, free);
    }

    [Fact]
    public void Calculate_Booking_RemovesItAndTheHourBeforeIt()
    {
        var free = FreeStartTimes.Calculate(Working, [Range(At(12), At(13, 30))], Now);

        Assert.Equal([Range(At(9), At(11, 1)), Range(At(13, 30), At(17))], free);
    }

    [Fact]
    public void Calculate_AStartRightAfterABooking_IsAllowed()
    {
        var free = FreeStartTimes.Calculate(Working, [Range(At(12), At(13))], Now);

        Assert.True(FreeStartTimes.Allows(free, At(13)));
        Assert.False(FreeStartTimes.Allows(free, At(12, 59)));
        Assert.True(FreeStartTimes.Allows(free, At(11)));
        Assert.False(FreeStartTimes.Allows(free, At(11, 1)));
    }

    [Fact]
    public void Calculate_BackToBackBookingsOnTheHour_LeaveTheHoursAroundThemBookable()
    {
        var free = FreeStartTimes.Calculate(Working, [Range(At(10), At(11)), Range(At(12), At(13))], Now);

        Assert.True(FreeStartTimes.Allows(free, At(9)));
        Assert.True(FreeStartTimes.Allows(free, At(11)));
        Assert.True(FreeStartTimes.Allows(free, At(13)));
        Assert.False(FreeStartTimes.Allows(free, At(9, 1)));
        Assert.False(FreeStartTimes.Allows(free, At(11, 1)));
    }

    [Fact]
    public void Calculate_AdjacentAndOverlappingBookings_LeaveNoSliver()
    {
        var free = FreeStartTimes.Calculate(
            Working, [Range(At(13), At(14)), Range(At(12), At(13)), Range(At(12, 30), At(13, 15))], Now);

        Assert.Equal([Range(At(9), At(11, 1)), Range(At(14), At(17))], free);
    }

    [Fact]
    public void Calculate_BookingJustAfterWorkingHours_StillBlocksTheLastStarts()
    {
        var free = FreeStartTimes.Calculate(Working, [Range(At(17, 30), At(18))], Now);

        Assert.Equal([Range(At(9), At(16, 31))], free);
    }

    [Fact]
    public void Calculate_BookingCoveringTheDay_LeavesNothing()
    {
        Assert.Empty(FreeStartTimes.Calculate(Working, [Range(At(8), At(20))], Now));
    }

    [Fact]
    public void Calculate_Past_IsCutToTheNextWholeMinute()
    {
        var free = FreeStartTimes.Calculate(Working, [], At(10, 15).AddSeconds(20));

        Assert.Equal([Range(At(10, 16), At(17))], free);
    }

    [Fact]
    public void Calculate_NowOnAWholeMinute_IsNotOffered()
    {
        var free = FreeStartTimes.Calculate(Working, [], At(10));

        Assert.False(FreeStartTimes.Allows(free, At(10)));
        Assert.True(FreeStartTimes.Allows(free, At(10, 1)));
    }

    [Fact]
    public void Calculate_Horizon_EndsSixtyDaysAhead()
    {
        var last = Now.AddDays(60);
        var working = new[] { Range(last.AddHours(-1), last.AddHours(1)) };

        var free = FreeStartTimes.Calculate(working, [], Now);

        Assert.True(FreeStartTimes.Allows(free, last));
        Assert.False(FreeStartTimes.Allows(free, last.AddMinutes(1)));
    }

    // 2026-04-24 is Cairo's spring-forward day: the local day is 23 hours, and ranges are plain instants.
    [Fact]
    public void Calculate_ShortDaylightSavingDay_KeepsInstantArithmetic()
    {
        var start = new DateTime(2026, 4, 23, 22, 0, 0, DateTimeKind.Utc);
        var day = Range(start, start.AddHours(23));

        var free = FreeStartTimes.Calculate(
            [day], [Range(start.AddHours(2), start.AddHours(3))], start.AddDays(-1));

        Assert.Equal([Range(start, start.AddHours(1).AddMinutes(1)), Range(start.AddHours(3), start.AddHours(23))], free);
    }
}
