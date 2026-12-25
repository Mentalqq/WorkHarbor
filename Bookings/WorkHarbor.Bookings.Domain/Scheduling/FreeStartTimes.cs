using WorkHarbor.Bookings.Domain.Rules;

namespace WorkHarbor.Bookings.Domain.Scheduling;

// Listing free times and accepting a new booking both go through here, so they can not dissagree.
public static class FreeStartTimes
{
    public static IReadOnlyList<TimeRange> Calculate(
        IEnumerable<TimeRange> working, IEnumerable<TimeRange> blocked, DateTime now)
    {
        var earliest = FloorToMinute(now).AddMinutes(1);
        var latestExclusive = FloorToMinute(now.AddDays(BookingRules.MaxDaysAhead)).AddMinutes(1);

        // A hold ending exactly as a booking begins is free, so the first blocked whole-minute start is HoldMinutes - 1 before it.
        var excluded = blocked
            .Select(block => new TimeRange(block.Start.AddMinutes(1 - BookingRules.HoldMinutes), block.End))
            .OrderBy(range => range.Start)
            .ToList();

        var free = new List<TimeRange>();
        foreach (var interval in working.OrderBy(range => range.Start))
        {
            var cursor = interval.Start > earliest ? interval.Start : earliest;
            var end = interval.End < latestExclusive ? interval.End : latestExclusive;

            foreach (var range in excluded.Where(range => range.End > cursor && range.Start < end))
            {
                if (range.Start > cursor)
                    free.Add(new TimeRange(cursor, range.Start));
                if (range.End > cursor)
                    cursor = range.End;
            }

            if (cursor < end)
                free.Add(new TimeRange(cursor, end));
        }

        return free;
    }

    public static bool Allows(IEnumerable<TimeRange> free, DateTime start) =>
        free.Any(range => start >= range.Start && start < range.End);

    private static DateTime FloorToMinute(DateTime value) => value.AddTicks(-(value.Ticks % TimeSpan.TicksPerMinute));
}
