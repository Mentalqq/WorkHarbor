using WorkHarbor.Bookings.Application.FreeTimes;

namespace WorkHarbor.Bookings.Api;

public sealed record FreeTimesResponse(string TimeZoneId, IReadOnlyList<FreeDayResponse> Days)
{
    public static FreeTimesResponse From(FreeSchedule schedule) =>
        new(schedule.TimeZoneId, schedule.Days.Select(FreeDayResponse.From).ToList());
}
