using WorkHarbor.Bookings.Domain.Scheduling;

namespace WorkHarbor.Bookings.Domain.Tests;

public class LocalCalendarTests
{
    // Kyiv is UTC+3 in summer and UTC+2 in winter, so the same UTC clock time can fall on different local dates.
    [Theory]
    [InlineData(2026, 6, 1, 21, 30, 2026, 6, 2)]
    [InlineData(2026, 12, 1, 21, 30, 2026, 12, 1)]
    [InlineData(2026, 12, 1, 22, 0, 2026, 12, 2)]
    public void DateOf_UsesTheZonesOffsetForThatDate(
        int year, int month, int day, int hour, int minute, int localYear, int localMonth, int localDay)
    {
        var date = LocalCalendar.DateOf(new DateTime(year, month, day, hour, minute, 0, DateTimeKind.Utc), "Europe/Kyiv");

        Assert.Equal(new DateOnly(localYear, localMonth, localDay), date);
    }
}
