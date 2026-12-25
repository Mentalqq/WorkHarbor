using WorkHarbor.Bookings.Application.Bookings;
using WorkHarbor.Bookings.Domain.Rules;
using WorkHarbor.Bookings.Domain.Scheduling;
using WorkHarbor.SharedKernel.Time;
using WorkHarbor.Specialists.Contracts;

namespace WorkHarbor.Bookings.Application.FreeTimes;

public sealed class FreeTimeService
{
    private readonly IBookingRepository _bookings;
    private readonly ISpecialistLookup _specialists;
    private readonly IClock _clock;

    public FreeTimeService(IBookingRepository bookings, ISpecialistLookup specialists, IClock clock)
    {
        _bookings = bookings;
        _specialists = specialists;
        _clock = clock;
    }

    public async Task<FreeSchedule> GetAsync(
        Guid specialistId, DateOnly from, int days, CancellationToken cancellationToken)
    {
        var specialist = await _specialists.FindAsync(specialistId, cancellationToken)
            ?? throw new SpecialistNotFoundException();
        if (!specialist.IsBookable)
            throw new SpecialistNotBookableException();

        var now = _clock.UtcNow;
        if (from < LocalCalendar.DateOf(now, specialist.TimeZoneId))
            throw new PastDateException();

        var lastDate = LocalCalendar.DateOf(now.AddDays(BookingRules.MaxDaysAhead), specialist.TimeZoneId);
        // Cut off before adding days: a far-future `from` must not overflow DateOnly.
        var dates = from > lastDate
            ? []
            : Enumerable.Range(0, days).Select(from.AddDays).TakeWhile(date => date <= lastDate).ToList();

        return new FreeSchedule(
            specialist.TimeZoneId, await CalculateAsync(specialistId, dates, now, cancellationToken));
    }

    public async Task<IReadOnlyList<FreeDay>> CalculateAsync(
        Guid specialistId, IReadOnlyList<DateOnly> dates, DateTime now, CancellationToken cancellationToken)
    {
        var working = new List<(DateOnly Date, IReadOnlyList<TimeRange> Intervals)>();
        foreach (var date in dates)
        {
            var intervals = await _specialists.GetWorkingIntervalsAsync(specialistId, date, cancellationToken);
            working.Add((date, intervals.Select(interval => new TimeRange(interval.StartUtc, interval.EndUtc)).ToList()));
        }

        var all = working.SelectMany(day => day.Intervals).ToList();
        if (all.Count == 0)
            return working.Select(day => new FreeDay(day.Date, [])).ToList();

        // A booking starting up to HoldMinutes after the last working minute still blocks starts inside it.
        var blocked = (await _bookings.ListBlockingAsync(
                specialistId,
                all.Min(range => range.Start),
                all.Max(range => range.End).AddMinutes(BookingRules.HoldMinutes),
                now,
                cancellationToken))
            .Select(booking => new TimeRange(booking.StartsAt, booking.EndsAt))
            .ToList();

        return working.Select(day => new FreeDay(day.Date, FreeStartTimes.Calculate(day.Intervals, blocked, now))).ToList();
    }
}
