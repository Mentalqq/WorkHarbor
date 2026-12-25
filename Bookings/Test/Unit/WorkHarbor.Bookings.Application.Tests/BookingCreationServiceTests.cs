using WorkHarbor.Bookings.Application.Bookings;
using WorkHarbor.Bookings.Domain.Entities;
using WorkHarbor.Bookings.Domain.Enums;
using WorkHarbor.Bookings.Domain.Scheduling;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.Bookings.Application.Tests;

public class BookingCreationServiceTests
{
    private readonly BookingFixture _f = new();
    private static readonly DateTime Start = new(2026, 6, 2, 10, 0, 0, DateTimeKind.Utc);

    private Task<BookingView> Create(DateTime startsAt) =>
        _f.Creation.CreateAsync(_f.ClientId, _f.Command(startsAt), CancellationToken.None);

    private async Task AssertRefused<TException>(DateTime startsAt)
        where TException : Exception
    {
        await Assert.ThrowsAsync<TException>(() => Create(startsAt));
        _f.Repository.DidNotReceive().Add(Arg.Any<BookingEntity>());
    }

    [Fact]
    public async Task CreateAsync_FreeTime_StoresAHoldWithSnapshots()
    {
        var view = await Create(Start);

        Assert.Equal(BookingStatus.Held, view.Status);
        Assert.Equal(BookingRole.Client, view.MyRole);
        Assert.Equal(_f.SpecialistUserId, view.OtherParty.UserId);
        Assert.Equal("Sink installation", view.Service.Name);
        Assert.Equal((100m, "EGP", "Cairo", "1 Nile Street"), (view.Price, view.CurrencyCode, view.City, view.Address));
        _f.Repository.Received(1).Add(Arg.Any<BookingEntity>());
        await _f.UnitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_ExpiresOverdueHoldsBeforeLookingAtTheCalendar()
    {
        await Create(Start);

        Received.InOrder(async () =>
        {
            await _f.Repository.ExpireOverdueHoldsAsync(_f.SpecialistId, BookingFixture.Now, Arg.Any<CancellationToken>());
            await _f.Repository.ListBlockingAsync(
                _f.SpecialistId, Arg.Any<DateTime>(), Arg.Any<DateTime>(), BookingFixture.Now, Arg.Any<CancellationToken>());
        });
    }

    [Fact]
    public async Task CreateAsync_OverlappingBooking_IsRefused()
    {
        _f.Blocking.Add(_f.Booking(Start.AddMinutes(30)));

        await AssertRefused<StartTimeUnavailableException>(Start);
    }

    [Fact]
    public Task CreateAsync_OutsideWorkingHours_IsRefused() =>
        AssertRefused<StartTimeUnavailableException>(Start.AddHours(8));

    [Fact]
    public Task CreateAsync_PastStart_IsRefused() =>
        AssertRefused<DomainRuleViolationException>(BookingFixture.Now.AddHours(-1));

    [Fact]
    public async Task CreateAsync_FiveOpenHolds_IsRefused()
    {
        _f.Repository.CountOpenHoldsAsync(_f.ClientId, BookingFixture.Now, Arg.Any<CancellationToken>()).Returns(5);

        await AssertRefused<TooManyOpenHoldsException>(Start);
    }

    [Fact]
    public async Task CreateAsync_ClientWithoutAddress_IsRefused()
    {
        _f.Accounts.FindAddressAsync(_f.ClientId, Arg.Any<CancellationToken>()).Returns((WorkHarbor.Identity.Contracts.AccountAddress?)null);

        await AssertRefused<ClientAddressMissingException>(Start);
    }

    [Fact]
    public async Task CreateAsync_UnbookableSpecialist_IsRefused()
    {
        _f.Bookable(isBookable: false);

        await AssertRefused<SpecialistNotBookableException>(Start);
    }

    [Fact]
    public async Task CreateAsync_UnknownService_IsRefused()
    {
        var command = _f.Command(Start) with { ServiceId = Guid.CreateVersion7() };

        await Assert.ThrowsAsync<ServiceNotFoundException>(
            () => _f.Creation.CreateAsync(_f.ClientId, command, CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_Yourself_IsRefused()
    {
        _f.Accounts.FindAddressAsync(_f.SpecialistUserId, Arg.Any<CancellationToken>())
            .Returns(new WorkHarbor.Identity.Contracts.AccountAddress("Cairo", "2 Nile Street"));

        await Assert.ThrowsAsync<DomainRuleViolationException>(
            () => _f.Creation.CreateAsync(_f.SpecialistUserId, _f.Command(Start), CancellationToken.None));
    }

    // The booking below runs 12:00-13:00; a new hold lasts an hour.
    [Theory]
    [InlineData(11, 0, true)]
    [InlineData(11, 1, false)]
    [InlineData(12, 59, false)]
    [InlineData(13, 0, true)]
    public async Task CreateAsync_NextToABooking_AgreesWithFreeTimes(int hour, int minute, bool free)
    {
        _f.Blocking.Add(_f.Booking(Start.AddHours(2)));
        var startsAt = Start.Date.AddHours(hour).AddMinutes(minute);

        var schedule = await _f.FreeTimes.GetAsync(
            _f.SpecialistId, DateOnly.FromDateTime(Start), 1, CancellationToken.None);
        var error = await Record.ExceptionAsync(() => Create(startsAt));

        Assert.Equal(free, FreeStartTimes.Allows(schedule.Days[0].Intervals, startsAt));
        Assert.Equal(free ? null : typeof(StartTimeUnavailableException), error?.GetType());
    }

    [Fact]
    public async Task CreateAsync_StartWithSeconds_IsRefused() =>
        await AssertRefused<DomainRuleViolationException>(Start.AddSeconds(30));

    [Fact]
    public async Task CreateAsync_LocksTheClientAndTheSpecialist()
    {
        await Create(Start);

        await _f.UnitOfWork.Received(1).ExecuteForClientAndSpecialistAsync(
            _f.ClientId, _f.SpecialistId, Arg.Any<Func<CancellationToken, Task>>(), Arg.Any<CancellationToken>());
    }
}
