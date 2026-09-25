using WorkHarbor.Specialists.Domain.Entities;
using WorkHarbor.Specialists.Domain.Exceptions;

namespace WorkHarbor.Specialists.Domain.Availability;

public static class WeeklyAvailability
{
    private const int MinutesPerDay = 24 * 60;
    private const int MinutesPerWeek = 7 * MinutesPerDay;

    public static void EnsureValid(IReadOnlyCollection<AvailabilityWindowEntity> windows)
    {
        if (windows.GroupBy(window => window.DayOfWeek).Any(day => day.Count() > AvailabilityWindowEntity.MaxWindowsPerDay))
            throw new DomainRuleViolationException(
                $"At most {AvailabilityWindowEntity.MaxWindowsPerDay} windows per day are allowed.");

        var intervals = windows.SelectMany(MinuteOfWeekIntervals).OrderBy(interval => interval.Start).ToList();
        for (var i = 1; i < intervals.Count; i++)
        {
            if (intervals[i].Start < intervals[i - 1].End)
                throw new DomainRuleViolationException("Availability windows must not overlap.");
        }
    }

    // Monday-first, and an interval running past Sunday midnight is split so it wraps into Monday.
    private static IEnumerable<(int Start, int End)> MinuteOfWeekIntervals(AvailabilityWindowEntity window)
    {
        var dayIndex = ((int)window.DayOfWeek + 6) % 7;
        var start = (dayIndex * MinutesPerDay) + MinuteOfDay(window.StartTime);
        var length = (MinuteOfDay(window.EndTime) - MinuteOfDay(window.StartTime) + MinutesPerDay) % MinutesPerDay;
        var end = start + length;

        if (end <= MinutesPerWeek)
        {
            yield return (start, end);
            yield break;
        }

        yield return (start, MinutesPerWeek);
        yield return (0, end - MinutesPerWeek);
    }

    private static int MinuteOfDay(TimeOnly time) => (time.Hour * 60) + time.Minute;
}
