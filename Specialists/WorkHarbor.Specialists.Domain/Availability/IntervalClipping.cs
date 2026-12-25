namespace WorkHarbor.Specialists.Domain.Availability;

public static class IntervalClipping
{
    // Also merges touching or overlapping intervals and drops empty ones.
    public static IReadOnlyList<UtcInterval> Clip(IEnumerable<UtcInterval> intervals, UtcInterval bounds)
    {
        var clipped = intervals
            .Select(interval => new UtcInterval(
                interval.StartUtc > bounds.StartUtc ? interval.StartUtc : bounds.StartUtc,
                interval.EndUtc < bounds.EndUtc ? interval.EndUtc : bounds.EndUtc))
            .Where(interval => interval.StartUtc < interval.EndUtc)
            .OrderBy(interval => interval.StartUtc);

        var merged = new List<UtcInterval>();
        foreach (var interval in clipped)
        {
            if (merged.Count == 0 || interval.StartUtc > merged[^1].EndUtc)
                merged.Add(interval);
            else if (interval.EndUtc > merged[^1].EndUtc)
                merged[^1] = merged[^1] with { EndUtc = interval.EndUtc };
        }

        return merged;
    }
}
