using WorkHarbor.Bookings.Application.Bookings;
using WorkHarbor.Bookings.Application.FreeTimes;
using WorkHarbor.Specialists.Contracts;

namespace WorkHarbor.Bookings.Application.Tests;

public class FreeTimeServiceTests
{
    private readonly BookingFixture _f = new();
    private static readonly DateOnly Tomorrow = new(2026, 6, 2);

    [Fact]
    public async Task GetAsync_Bookings_AreTakenOutOfEachDay()
    {
        var day = Tomorrow.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        _f.Blocking.Add(_f.Booking(day.AddHours(12)));

        var schedule = await _f.FreeTimes.GetAsync(_f.SpecialistId, Tomorrow, 2, CancellationToken.None);

        Assert.Equal(2, schedule.Days.Count);
        Assert.Equal(
            [(day.AddHours(9), day.AddHours(11).AddMinutes(1)), (day.AddHours(13), day.AddHours(17))],
            schedule.Days[0].Intervals.Select(range => (range.Start, range.End)));
        Assert.Single(schedule.Days[1].Intervals);
    }

    [Fact]
    public async Task GetAsync_DateBeforeTheSpecialistsToday_Throws()
    {
        // 08:00 UTC is 1 June 22:00 in Kiritimati (UTC+14).
        _f.Bookable(isBookable: true, "Pacific/Kiritimati");

        await Assert.ThrowsAsync<PastDateException>(
            () => _f.FreeTimes.GetAsync(_f.SpecialistId, new DateOnly(2026, 5, 31), 1, CancellationToken.None));
    }

    [Fact]
    public async Task GetAsync_TodayIsTheSpecialistsDate_NotTheUtcOne()
    {
        // 08:00 UTC on 1 June is 31 May 21:00 on Niue (UTC-11).
        _f.Bookable(isBookable: true, "Pacific/Niue");

        var schedule = await _f.FreeTimes.GetAsync(_f.SpecialistId, new DateOnly(2026, 5, 31), 1, CancellationToken.None);

        Assert.Single(schedule.Days);
    }

    [Fact]
    public async Task GetAsync_DaysPastTheHorizon_AreLeftOut()
    {
        var lastDate = DateOnly.FromDateTime(BookingFixture.Now.AddDays(60));

        var schedule = await _f.FreeTimes.GetAsync(_f.SpecialistId, lastDate.AddDays(-1), 14, CancellationToken.None);

        Assert.Equal([lastDate.AddDays(-1), lastDate], schedule.Days.Select(day => day.Date));
    }

    [Fact]
    public async Task GetAsync_FromAtTheEndOfTheCalendar_ReturnsNoDays()
    {
        var schedule = await _f.FreeTimes.GetAsync(_f.SpecialistId, DateOnly.MaxValue, 14, CancellationToken.None);

        Assert.Empty(schedule.Days);
    }

    [Fact]
    public async Task GetAsync_SpringForwardDay_KeepsTheShorterDaysIntervals()
    {
        // Cairo, 24 April 2026: local midnight is skipped, so the day runs 22:00Z-21:00Z (23 hours).
        _f.Bookable(isBookable: true, "Africa/Cairo");
        var start = new DateTime(2026, 4, 23, 22, 0, 0, DateTimeKind.Utc);
        _f.Clock.UtcNow.Returns(start.AddDays(-3));
        _f.Specialists.GetWorkingIntervalsAsync(_f.SpecialistId, new DateOnly(2026, 4, 24), Arg.Any<CancellationToken>())
            .Returns([new WorkingInterval(start, start.AddHours(23))]);

        var schedule = await _f.FreeTimes.GetAsync(_f.SpecialistId, new DateOnly(2026, 4, 24), 1, CancellationToken.None);

        var range = Assert.Single(schedule.Days[0].Intervals);
        Assert.Equal(TimeSpan.FromHours(23), range.End - range.Start);
    }

    [Fact]
    public async Task GetAsync_UnbookableSpecialist_Throws()
    {
        _f.Bookable(isBookable: false);

        await Assert.ThrowsAsync<SpecialistNotBookableException>(
            () => _f.FreeTimes.GetAsync(_f.SpecialistId, Tomorrow, 1, CancellationToken.None));
    }

    [Fact]
    public async Task GetAsync_UnknownSpecialist_Throws()
    {
        await Assert.ThrowsAsync<SpecialistNotFoundException>(
            () => _f.FreeTimes.GetAsync(Guid.CreateVersion7(), Tomorrow, 1, CancellationToken.None));
    }
}
