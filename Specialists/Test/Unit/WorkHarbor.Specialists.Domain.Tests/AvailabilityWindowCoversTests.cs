using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Domain.Tests;

public class AvailabilityWindowCoversTests
{
    [Theory]
    [InlineData(DayOfWeek.Monday, 8, 59, false)]
    [InlineData(DayOfWeek.Monday, 9, 0, true)]
    [InlineData(DayOfWeek.Monday, 17, 59, true)]
    [InlineData(DayOfWeek.Monday, 18, 0, false)]
    [InlineData(DayOfWeek.Tuesday, 10, 0, false)]
    public void Covers_DayWindow_IncludesStartAndExcludesEnd(DayOfWeek day, int hour, int minute, bool expected)
    {
        var window = Window(DayOfWeek.Monday, 9, 18);

        Assert.Equal(expected, window.Covers(day, new TimeOnly(hour, minute)));
    }

    [Theory]
    [InlineData(DayOfWeek.Sunday, 21, 59, false)]
    [InlineData(DayOfWeek.Sunday, 22, 0, true)]
    [InlineData(DayOfWeek.Sunday, 23, 59, true)]
    [InlineData(DayOfWeek.Monday, 0, 0, true)]
    [InlineData(DayOfWeek.Monday, 5, 59, true)]
    [InlineData(DayOfWeek.Monday, 6, 0, false)]
    [InlineData(DayOfWeek.Monday, 23, 0, false)]
    [InlineData(DayOfWeek.Sunday, 3, 0, false)]
    public void Covers_OvernightWindow_RunsIntoTheNextDayAcrossTheWeekEnd(DayOfWeek day, int hour, int minute, bool expected)
    {
        var window = Window(DayOfWeek.Sunday, 22, 6);

        Assert.Equal(expected, window.Covers(day, new TimeOnly(hour, minute)));
    }

    [Theory]
    [InlineData(DayOfWeek.Friday, 23, 59, true)]
    [InlineData(DayOfWeek.Saturday, 0, 0, false)]
    public void Covers_WindowEndingAtMidnight_StopsAtTheDayChange(DayOfWeek day, int hour, int minute, bool expected)
    {
        var window = Window(DayOfWeek.Friday, 20, 0);

        Assert.Equal(expected, window.Covers(day, new TimeOnly(hour, minute)));
    }

    private static AvailabilityWindowEntity Window(DayOfWeek day, int startHour, int endHour) =>
        AvailabilityWindowEntity.Create(Guid.CreateVersion7(), day, new TimeOnly(startHour, 0), new TimeOnly(endHour, 0));
}
