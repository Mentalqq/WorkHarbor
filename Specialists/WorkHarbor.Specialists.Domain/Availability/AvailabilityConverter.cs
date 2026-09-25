using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Domain.Availability;

// Working hours are stored as local wall-clock time; UTC instants exist only here, per concrete date (dev-02 T1).
public static class AvailabilityConverter
{
    // A window starting on the date is returned whole (it may end next morning); the previous day's overnight windows contribute their spill-over from midnight.
    public static IReadOnlyList<UtcInterval> ToUtcIntervals(
        DateOnly date, string timeZoneId, IEnumerable<AvailabilityWindowEntity> windows)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        var previousDay = date.AddDays(-1).DayOfWeek;
        var intervals = new List<UtcInterval>();

        foreach (var window in windows)
        {
            if (window.DayOfWeek == date.DayOfWeek)
            {
                var end = window.IsOvernight ? date.AddDays(1) : date;
                intervals.Add(Interval(zone, date.ToDateTime(window.StartTime), end.ToDateTime(window.EndTime)));
            }
            else if (window.DayOfWeek == previousDay && window.IsOvernight)
            {
                var spillEnd = date.ToDateTime(window.EndTime);
                if (spillEnd > date.ToDateTime(TimeOnly.MinValue))
                    intervals.Add(Interval(zone, date.ToDateTime(TimeOnly.MinValue), spillEnd));
            }
        }

        return intervals.OrderBy(interval => interval.StartUtc).ToList();
    }

    private static UtcInterval Interval(TimeZoneInfo zone, DateTime localStart, DateTime localEnd) =>
        new(ToUtc(zone, localStart), ToUtc(zone, localEnd));

    // A skipped spring-forward time does not exist locally: shift it one hour. An ambiguous time resolves to standard time by default.
    private static DateTime ToUtc(TimeZoneInfo zone, DateTime local)
    {
        var unspecified = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
        if (zone.IsInvalidTime(unspecified))
            unspecified = unspecified.AddHours(1);

        return TimeZoneInfo.ConvertTimeToUtc(unspecified, zone);
    }
}
