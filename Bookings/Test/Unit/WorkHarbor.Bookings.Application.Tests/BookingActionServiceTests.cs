using WorkHarbor.Bookings.Application.Bookings;
using WorkHarbor.Bookings.Domain.Enums;
using WorkHarbor.Bookings.Domain.Rules;

namespace WorkHarbor.Bookings.Application.Tests;

public class BookingActionServiceTests
{
    private readonly BookingFixture _f = new();
    private static readonly DateTime Start = new(2026, 6, 3, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task AcceptAsync_FreeRange_ConfirmsAndShowsTheAddress()
    {
        var booking = _f.Booking(Start);
        _f.Blocking.Add(booking);

        var view = await _f.Actions.AcceptAsync(_f.SpecialistUserId, booking.Id, 120, 300m, CancellationToken.None);

        Assert.Equal(BookingStatus.Confirmed, view.Status);
        Assert.Equal("1 Nile Street", view.Address);
        Assert.Equal(Start.AddHours(2), view.EndsAt);
        Assert.Equal(_f.ClientId, view.OtherParty.UserId);
        await _f.UnitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AcceptAsync_DurationRunsIntoAnotherBooking_IsRefused()
    {
        var booking = _f.Booking(Start);
        _f.Blocking.Add(_f.Booking(Start.AddHours(1)));

        await Assert.ThrowsAsync<BookingOverlapException>(
            () => _f.Actions.AcceptAsync(_f.SpecialistUserId, booking.Id, 120, 300m, CancellationToken.None));
        await _f.UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AcceptAsync_OverdueHold_IsRefused()
    {
        var booking = _f.Booking(Start);
        _f.Clock.UtcNow.Returns(BookingFixture.Now.AddHours(24));

        await Assert.ThrowsAsync<BookingActionNotAllowedException>(
            () => _f.Actions.AcceptAsync(_f.SpecialistUserId, booking.Id, 60, 300m, CancellationToken.None));
    }

    [Fact]
    public async Task AnyAction_ByAStranger_LooksLikeAMissingBooking()
    {
        var booking = _f.Booking(Start);
        var stranger = Guid.CreateVersion7();

        await Assert.ThrowsAsync<BookingNotFoundException>(
            () => _f.Actions.AcceptAsync(stranger, booking.Id, 60, 1m, CancellationToken.None));
        await Assert.ThrowsAsync<BookingNotFoundException>(
            () => _f.Actions.CancelAsync(stranger, booking.Id, CancellationToken.None));
        await Assert.ThrowsAsync<BookingNotFoundException>(
            () => _f.Queries.GetAsync(stranger, booking.Id, CancellationToken.None));
        await _f.UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeclineStartCompleteCancel_SaveTheNewStatus()
    {
        var declined = _f.Booking(Start);
        var cancelled = _f.Booking(Start.AddDays(1));
        var job = _f.Booking(Start.AddDays(2));
        job.Accept(_f.SpecialistUserId, 60, 100m, BookingFixture.Now);

        Assert.Equal(
            BookingStatus.Declined,
            (await _f.Actions.DeclineAsync(_f.SpecialistUserId, declined.Id, CancellationToken.None)).Status);
        Assert.Equal(
            BookingStatus.CancelledByClient,
            (await _f.Actions.CancelAsync(_f.ClientId, cancelled.Id, CancellationToken.None)).Status);
        _f.Clock.UtcNow.Returns(job.StartsAt);
        Assert.Equal(
            BookingStatus.InProgress,
            (await _f.Actions.StartAsync(_f.SpecialistUserId, job.Id, CancellationToken.None)).Status);
        Assert.Equal(
            BookingStatus.Done,
            (await _f.Actions.CompleteAsync(_f.SpecialistUserId, job.Id, CancellationToken.None)).Status);
        await _f.UnitOfWork.Received(4).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task StartAsync_MoreThanTwoHoursEarly_IsRefused()
    {
        var booking = _f.Booking(Start);
        booking.Accept(_f.SpecialistUserId, 60, 100m, BookingFixture.Now);

        await Assert.ThrowsAsync<BookingStartTooEarlyException>(
            () => _f.Actions.StartAsync(_f.SpecialistUserId, booking.Id, CancellationToken.None));
        await _f.UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task GetAsync_StartableBooking_CanStartUnlessAJobIsRunning(bool jobInProgress, bool expected)
    {
        var booking = _f.Booking(Start);
        booking.Accept(_f.SpecialistUserId, 60, 100m, BookingFixture.Now);
        _f.Clock.UtcNow.Returns(Start.AddHours(-2));
        _f.Repository.HasJobInProgressAsync(_f.SpecialistUserId, Arg.Any<CancellationToken>()).Returns(jobInProgress);

        var forSpecialist = await _f.Queries.GetAsync(_f.SpecialistUserId, booking.Id, CancellationToken.None);
        var forClient = await _f.Queries.GetAsync(_f.ClientId, booking.Id, CancellationToken.None);

        Assert.Equal(expected, forSpecialist.CanStart);
        Assert.False(forClient.CanStart);
    }

    [Fact]
    public async Task GetAsync_NeverStartedBooking_ReportsNotStarted()
    {
        var booking = _f.Booking(Start);
        booking.Accept(_f.SpecialistUserId, 60, 100m, BookingFixture.Now);
        _f.Clock.UtcNow.Returns(booking.EndsAt.AddHours(24));

        var view = await _f.Queries.GetAsync(_f.SpecialistUserId, booking.Id, CancellationToken.None);

        Assert.Equal(BookingStatus.NotStarted, view.Status);
        Assert.False(view.CanMessage);
        Assert.False(view.CanStart);
        Assert.Null(view.Address);
    }

    [Fact]
    public async Task GetAsync_SpecialistOnAHold_SeesTheCityButNotTheAddress()
    {
        var booking = _f.Booking(Start);

        var view = await _f.Queries.GetAsync(_f.SpecialistUserId, booking.Id, CancellationToken.None);

        Assert.Equal("Cairo", view.City);
        Assert.Null(view.Address);
        Assert.True(view.CanMessage);
    }

    [Fact]
    public async Task GetAsync_OverdueHold_ReportsExpired()
    {
        var booking = _f.Booking(Start);
        _f.Clock.UtcNow.Returns(BookingFixture.Now.AddHours(24));

        var view = await _f.Queries.GetAsync(_f.ClientId, booking.Id, CancellationToken.None);

        Assert.Equal(BookingStatus.Expired, view.Status);
        Assert.False(view.CanMessage);
    }

    [Fact]
    public async Task ListAsync_Page_AsksForTheAccountsOnce()
    {
        // Built first: the fixture configures substitutes, which must not happen inside Returns().
        var items = new[] { _f.Booking(Start), _f.Booking(Start.AddDays(1)) };
        _f.Repository.ListAsync(
                _f.ClientId, BookingRole.Client, BookingGroup.Requests, 1, 20, BookingFixture.Now, Arg.Any<CancellationToken>())
            .Returns((items, 7));

        var page = await _f.Queries.ListAsync(
            _f.ClientId, BookingRole.Client, BookingGroup.Requests, 1, 20, CancellationToken.None);

        Assert.Equal((2, 7), (page.Items.Count, page.Total));
        await _f.Accounts.Received(1).FindManyAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>());
    }
}
