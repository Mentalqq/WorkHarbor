using WorkHarbor.Specialists.Domain.Availability;
using WorkHarbor.Specialists.Domain.Entities;
using WorkHarbor.Specialists.Domain.Exceptions;

namespace WorkHarbor.Specialists.Domain.Tests;

public class WeeklyAvailabilityTests
{
    private static readonly Guid ProfileId = Guid.CreateVersion7();

    private static AvailabilityWindowEntity Window(DayOfWeek day, int startHour, int endHour) =>
        AvailabilityWindowEntity.Create(ProfileId, day, new TimeOnly(startHour, 0), new TimeOnly(endHour, 0));

    [Fact]
    public void EnsureValid_EmptyWeek_IsValid()
    {
        WeeklyAvailability.EnsureValid([]);
    }

    [Fact]
    public void EnsureValid_SeparateWindowsAcrossTheWeek_IsValid()
    {
        WeeklyAvailability.EnsureValid(
        [
            Window(DayOfWeek.Monday, 9, 12),
            Window(DayOfWeek.Monday, 14, 18),
            Window(DayOfWeek.Tuesday, 9, 18),
        ]);
    }

    [Fact]
    public void EnsureValid_TouchingWindows_IsValid()
    {
        WeeklyAvailability.EnsureValid([Window(DayOfWeek.Monday, 9, 12), Window(DayOfWeek.Monday, 12, 18)]);
    }

    [Fact]
    public void EnsureValid_OverlappingWindowsOnOneDay_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => WeeklyAvailability.EnsureValid([Window(DayOfWeek.Monday, 9, 13), Window(DayOfWeek.Monday, 12, 18)]));
    }

    [Fact]
    public void EnsureValid_IdenticalWindows_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => WeeklyAvailability.EnsureValid([Window(DayOfWeek.Monday, 9, 13), Window(DayOfWeek.Monday, 9, 13)]));
    }

    [Fact]
    public void EnsureValid_NightWindowSpillingIntoAnEarlyWindowTheNextDay_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => WeeklyAvailability.EnsureValid([Window(DayOfWeek.Monday, 22, 6), Window(DayOfWeek.Tuesday, 5, 9)]));
    }

    [Fact]
    public void EnsureValid_NightWindowFollowedByALaterWindowTheNextDay_IsValid()
    {
        WeeklyAvailability.EnsureValid([Window(DayOfWeek.Monday, 22, 6), Window(DayOfWeek.Tuesday, 6, 9)]);
    }

    [Fact]
    public void EnsureValid_SundayNightWindowSpillingIntoMonday_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => WeeklyAvailability.EnsureValid([Window(DayOfWeek.Sunday, 22, 6), Window(DayOfWeek.Monday, 5, 9)]));
    }

    [Fact]
    public void EnsureValid_SundayNightWindowBeforeAMondayWindowThatStartsLater_IsValid()
    {
        WeeklyAvailability.EnsureValid([Window(DayOfWeek.Sunday, 22, 6), Window(DayOfWeek.Monday, 7, 9)]);
    }

    [Fact]
    public void EnsureValid_TwoNightWindowsOnAdjacentDays_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => WeeklyAvailability.EnsureValid([Window(DayOfWeek.Monday, 22, 6), Window(DayOfWeek.Tuesday, 3, 7)]));
    }

    [Fact]
    public void EnsureValid_FiveWindowsOnADay_IsValid()
    {
        WeeklyAvailability.EnsureValid(Enumerable.Range(0, 5).Select(i => Window(DayOfWeek.Monday, 6 + (i * 3), 8 + (i * 3))).ToList());
    }

    [Fact]
    public void EnsureValid_SixthWindowOnADay_Throws()
    {
        var windows = Enumerable.Range(0, AvailabilityWindowEntity.MaxWindowsPerDay + 1)
            .Select(i => Window(DayOfWeek.Monday, 1 + (i * 3), 2 + (i * 3)))
            .ToList();

        Assert.Throws<DomainRuleViolationException>(() => WeeklyAvailability.EnsureValid(windows));
    }
}
