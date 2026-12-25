using WorkHarbor.Bookings.Application.FreeTimes;

namespace WorkHarbor.Bookings.Api;

public sealed record FreeDayResponse(DateOnly Date, IReadOnlyList<FreeIntervalResponse> Intervals)
{
    public static FreeDayResponse From(FreeDay day) =>
        new(day.Date, day.Intervals.Select(range => new FreeIntervalResponse(range.Start, range.End)).ToList());
}
