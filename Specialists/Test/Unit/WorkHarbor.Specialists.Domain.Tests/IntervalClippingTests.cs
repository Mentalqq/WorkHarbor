using WorkHarbor.Specialists.Domain.Availability;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Domain.Tests;

public class IntervalClippingTests
{
    private const string Kyiv = "Europe/Kyiv";

    private static readonly Guid ProfileId = Guid.CreateVersion7();

    private static AvailabilityWindowEntity Window(DayOfWeek day, int startHour, int endHour) =>
        AvailabilityWindowEntity.Create(ProfileId, day, new TimeOnly(startHour, 0), new TimeOnly(endHour, 0));

    private static DateTime Utc(int month, int day, int hour) => new(2026, month, day, hour, 0, 0, DateTimeKind.Utc);

    private static IReadOnlyList<UtcInterval> ClippedDay(DateOnly date, params AvailabilityWindowEntity[] windows) =>
        IntervalClipping.Clip(
            AvailabilityConverter.ToUtcIntervals(date, Kyiv, windows), AvailabilityConverter.LocalDay(date, Kyiv));

    [Fact]
    public void Clip_NormalDayWindow_IsKeptWhole()
    {
        var intervals = ClippedDay(new DateOnly(2026, 1, 7), Window(DayOfWeek.Wednesday, 9, 17));

        Assert.Equal([new UtcInterval(Utc(1, 7, 7), Utc(1, 7, 15))], intervals);
    }

    [Fact]
    public void Clip_OvernightWindowsOnBothSides_AreCutAtBothMidnights()
    {
        var intervals = ClippedDay(
            new DateOnly(2026, 1, 6), Window(DayOfWeek.Monday, 22, 6), Window(DayOfWeek.Tuesday, 22, 6));

        Assert.Equal(
            [new UtcInterval(Utc(1, 5, 22), Utc(1, 6, 4)), new UtcInterval(Utc(1, 6, 20), Utc(1, 6, 22))],
            intervals);
    }

    [Theory]
    [InlineData(3, 29, 23)]
    [InlineData(10, 25, 25)]
    public void LocalDay_DstChange_IsNotTwentyFourHoursLong(int month, int day, int hours)
    {
        var bounds = AvailabilityConverter.LocalDay(new DateOnly(2026, month, day), Kyiv);

        Assert.Equal(TimeSpan.FromHours(hours), bounds.EndUtc - bounds.StartUtc);
    }

    [Fact]
    public void Clip_OvernightWindowStartingOnTheSpringForwardDay_EndsAtTheShiftedMidnight()
    {
        var intervals = ClippedDay(new DateOnly(2026, 3, 29), Window(DayOfWeek.Sunday, 20, 2));

        Assert.Equal([new UtcInterval(Utc(3, 29, 17), Utc(3, 29, 21))], intervals);
    }

    [Fact]
    public void Clip_SpillOverTouchingTheDaysFirstWindow_MergesThem()
    {
        var intervals = ClippedDay(
            new DateOnly(2026, 1, 6), Window(DayOfWeek.Monday, 22, 6), Window(DayOfWeek.Tuesday, 6, 10));

        Assert.Equal([new UtcInterval(Utc(1, 5, 22), Utc(1, 6, 8))], intervals);
    }

    [Fact]
    public void Clip_OverlappingNestedAndOutsideIntervals_MergesAndDropsThem()
    {
        var bounds = new UtcInterval(Utc(1, 1, 0), Utc(1, 2, 0));
        UtcInterval[] intervals =
        [
            new(Utc(1, 1, 12), Utc(1, 1, 14)),
            new(Utc(1, 1, 8), Utc(1, 1, 13)),
            new(Utc(1, 1, 9), Utc(1, 1, 10)),
            new(Utc(1, 2, 0), Utc(1, 2, 3)),
            new(Utc(1, 1, 20), Utc(1, 1, 20)),
        ];

        Assert.Equal([new UtcInterval(Utc(1, 1, 8), Utc(1, 1, 14))], IntervalClipping.Clip(intervals, bounds));
    }
}
