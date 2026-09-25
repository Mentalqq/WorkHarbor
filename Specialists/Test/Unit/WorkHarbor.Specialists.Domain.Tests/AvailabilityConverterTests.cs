using WorkHarbor.Specialists.Domain.Availability;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Domain.Tests;

public class AvailabilityConverterTests
{
    private const string Kyiv = "Europe/Kyiv";

    private static readonly Guid ProfileId = Guid.CreateVersion7();

    private static AvailabilityWindowEntity Window(DayOfWeek day, TimeOnly start, TimeOnly end) =>
        AvailabilityWindowEntity.Create(ProfileId, day, start, end);

    private static DateTime Utc(int year, int month, int day, int hour, int minute = 0) =>
        new(year, month, day, hour, minute, 0, DateTimeKind.Utc);

    [Fact]
    public void ToUtcIntervals_WinterDaytimeWindow_AppliesTheStandardOffset()
    {
        var wednesday = new DateOnly(2026, 1, 7);
        var windows = new[] { Window(DayOfWeek.Wednesday, new TimeOnly(9, 0), new TimeOnly(17, 0)) };

        var intervals = AvailabilityConverter.ToUtcIntervals(wednesday, Kyiv, windows);

        var interval = Assert.Single(intervals);
        Assert.Equal(Utc(2026, 1, 7, 7), interval.StartUtc);
        Assert.Equal(Utc(2026, 1, 7, 15), interval.EndUtc);
    }

    [Fact]
    public void ToUtcIntervals_SameLocalWindowInSummer_ShiftsTheUtcHoursByTheDstOffset()
    {
        var wednesday = new DateOnly(2026, 7, 8);
        var windows = new[] { Window(DayOfWeek.Wednesday, new TimeOnly(9, 0), new TimeOnly(17, 0)) };

        var interval = Assert.Single(AvailabilityConverter.ToUtcIntervals(wednesday, Kyiv, windows));

        Assert.Equal(Utc(2026, 7, 8, 6), interval.StartUtc);
        Assert.Equal(Utc(2026, 7, 8, 14), interval.EndUtc);
    }

    [Fact]
    public void ToUtcIntervals_NightWindowOnItsOwnDay_RunsIntoTheNextMorning()
    {
        var monday = new DateOnly(2026, 1, 5);
        var windows = new[] { Window(DayOfWeek.Monday, new TimeOnly(22, 0), new TimeOnly(6, 0)) };

        var interval = Assert.Single(AvailabilityConverter.ToUtcIntervals(monday, Kyiv, windows));

        Assert.Equal(Utc(2026, 1, 5, 20), interval.StartUtc);
        Assert.Equal(Utc(2026, 1, 6, 4), interval.EndUtc);
    }

    [Fact]
    public void ToUtcIntervals_DayAfterANightWindow_ContainsTheSpillFromMidnight()
    {
        var tuesday = new DateOnly(2026, 1, 6);
        var windows = new[] { Window(DayOfWeek.Monday, new TimeOnly(22, 0), new TimeOnly(6, 0)) };

        var interval = Assert.Single(AvailabilityConverter.ToUtcIntervals(tuesday, Kyiv, windows));

        Assert.Equal(Utc(2026, 1, 5, 22), interval.StartUtc);
        Assert.Equal(Utc(2026, 1, 6, 4), interval.EndUtc);
    }

    [Fact]
    public void ToUtcIntervals_DayAfterASundayNightWindow_WrapsIntoMonday()
    {
        var monday = new DateOnly(2026, 1, 5);
        var windows = new[] { Window(DayOfWeek.Sunday, new TimeOnly(22, 0), new TimeOnly(6, 0)) };

        var interval = Assert.Single(AvailabilityConverter.ToUtcIntervals(monday, Kyiv, windows));

        Assert.Equal(Utc(2026, 1, 4, 22), interval.StartUtc);
        Assert.Equal(Utc(2026, 1, 5, 4), interval.EndUtc);
    }

    [Fact]
    public void ToUtcIntervals_NightWindowEndingAtMidnight_HasNoSpillTheNextDay()
    {
        var tuesday = new DateOnly(2026, 1, 6);
        var windows = new[] { Window(DayOfWeek.Monday, new TimeOnly(18, 0), new TimeOnly(0, 0)) };

        Assert.Empty(AvailabilityConverter.ToUtcIntervals(tuesday, Kyiv, windows));
    }

    [Fact]
    public void ToUtcIntervals_WindowStartingInTheSkippedSpringHour_ShiftsItOneHourLater()
    {
        var sunday = new DateOnly(2026, 3, 29);
        var windows = new[] { Window(DayOfWeek.Sunday, new TimeOnly(3, 30), new TimeOnly(6, 0)) };

        var interval = Assert.Single(AvailabilityConverter.ToUtcIntervals(sunday, Kyiv, windows));

        Assert.Equal(Utc(2026, 3, 29, 1, 30), interval.StartUtc);
        Assert.Equal(Utc(2026, 3, 29, 3), interval.EndUtc);
    }

    [Fact]
    public void ToUtcIntervals_WindowStartingInTheRepeatedAutumnHour_UsesStandardTime()
    {
        var sunday = new DateOnly(2026, 10, 25);
        var windows = new[] { Window(DayOfWeek.Sunday, new TimeOnly(3, 30), new TimeOnly(8, 0)) };

        var interval = Assert.Single(AvailabilityConverter.ToUtcIntervals(sunday, Kyiv, windows));

        Assert.Equal(Utc(2026, 10, 25, 1, 30), interval.StartUtc);
        Assert.Equal(Utc(2026, 10, 25, 6), interval.EndUtc);
    }

    [Fact]
    public void ToUtcIntervals_SeveralWindows_AreReturnedInTimeOrder()
    {
        var wednesday = new DateOnly(2026, 1, 7);
        var windows = new[]
        {
            Window(DayOfWeek.Wednesday, new TimeOnly(14, 0), new TimeOnly(18, 0)),
            Window(DayOfWeek.Wednesday, new TimeOnly(8, 0), new TimeOnly(12, 0)),
            Window(DayOfWeek.Thursday, new TimeOnly(8, 0), new TimeOnly(12, 0)),
        };

        var intervals = AvailabilityConverter.ToUtcIntervals(wednesday, Kyiv, windows);

        Assert.Equal([Utc(2026, 1, 7, 6), Utc(2026, 1, 7, 12)], intervals.Select(i => i.StartUtc));
    }
}
