using WorkHarbor.Bookings.Application.Bookings;
using WorkHarbor.Bookings.Application.FreeTimes;
using WorkHarbor.Bookings.Domain.Entities;
using WorkHarbor.Identity.Contracts;
using WorkHarbor.SharedKernel.Time;
using WorkHarbor.Specialists.Contracts;

namespace WorkHarbor.Bookings.Application.Tests;

internal sealed class BookingFixture
{
    public static readonly DateTime Now = new(2026, 6, 1, 8, 0, 0, DateTimeKind.Utc);

    public readonly Guid ClientId = Guid.CreateVersion7();
    public readonly Guid SpecialistUserId = Guid.CreateVersion7();
    public readonly Guid SpecialistId = Guid.CreateVersion7();
    public readonly Guid ServiceId = Guid.CreateVersion7();

    public readonly IBookingRepository Repository = Substitute.For<IBookingRepository>();
    public readonly IBookingsUnitOfWork UnitOfWork = Substitute.For<IBookingsUnitOfWork>();
    public readonly ISpecialistLookup Specialists = Substitute.For<ISpecialistLookup>();
    public readonly IAccountLookup Accounts = Substitute.For<IAccountLookup>();
    public readonly IClock Clock = Substitute.For<IClock>();
    public readonly List<BookingEntity> Blocking = [];

    public BookingFixture()
    {
        Clock.UtcNow.Returns(Now);
        UnitOfWork.ExecuteForSpecialistAsync(Arg.Any<Guid>(), Arg.Any<Func<CancellationToken, Task>>(), Arg.Any<CancellationToken>())
            .Returns(call => call.Args().OfType<Func<CancellationToken, Task>>().Single()(CancellationToken.None));
        UnitOfWork.ExecuteForClientAndSpecialistAsync(
                Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<Func<CancellationToken, Task>>(), Arg.Any<CancellationToken>())
            .Returns(call => call.Args().OfType<Func<CancellationToken, Task>>().Single()(CancellationToken.None));
        Repository.ListBlockingAsync(
                SpecialistId, Arg.Any<DateTime>(), Arg.Any<DateTime>(), Arg.Any<DateTime>(), Arg.Any<CancellationToken>())
            .Returns(Blocking);
        Bookable(isBookable: true);
        Specialists.FindServiceAsync(SpecialistId, ServiceId, Arg.Any<CancellationToken>())
            .Returns(new SpecialistServiceLookupResult(ServiceId, Guid.CreateVersion7(), "sink", "Sink installation", 100m));
        WorksEveryDay(9, 17);
        Accounts.FindAddressAsync(ClientId, Arg.Any<CancellationToken>()).Returns(new AccountAddress("Cairo", "1 Nile Street"));
        Accounts.FindManyAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(call => call.Args().OfType<IReadOnlyCollection<Guid>>().Single()
                .ToDictionary(id => id, id => new AccountCard(id, "Name", null, null)));

        Views = new BookingViewBuilder(Accounts, Repository);
        FreeTimes = new FreeTimeService(Repository, Specialists, Clock);
        Creation = new BookingCreationService(Repository, UnitOfWork, Specialists, Accounts, FreeTimes, Views, Clock);
        Actions = new BookingActionService(Repository, UnitOfWork, Views, Clock);
        Queries = new BookingQueryService(Repository, Views, Clock);
    }

    public BookingViewBuilder Views { get; }

    public FreeTimeService FreeTimes { get; }

    public BookingCreationService Creation { get; }

    public BookingActionService Actions { get; }

    public BookingQueryService Queries { get; }

    public void Bookable(bool isBookable, string timeZoneId = "Etc/UTC") =>
        Specialists.FindAsync(SpecialistId, Arg.Any<CancellationToken>())
            .Returns(new SpecialistLookupResult(SpecialistId, SpecialistUserId, isBookable, timeZoneId, "EGP"));

    public void WorksEveryDay(int fromHour, int toHour) =>
        Specialists.GetWorkingIntervalsAsync(SpecialistId, Arg.Any<DateOnly>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                var midnight = call.Args().OfType<DateOnly>().Single().ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
                return [new WorkingInterval(midnight.AddHours(fromHour), midnight.AddHours(toHour))];
            });

    public CreateBookingCommand Command(DateTime startsAt) => new(SpecialistId, ServiceId, startsAt, null);

    public BookingEntity Booking(DateTime startsAt)
    {
        var booking = BookingEntity.Create(
            new NewBooking(ClientId, SpecialistId, SpecialistUserId, Guid.CreateVersion7(), "sink", "Sink installation", 100m,
                "EGP", startsAt, "Etc/UTC", "Cairo", "1 Nile Street", null),
            Now);
        Repository.FindAsync(booking.Id, Arg.Any<CancellationToken>()).Returns(booking);
        Repository.FindForUpdateAsync(booking.Id, Arg.Any<CancellationToken>()).Returns(booking);

        return booking;
    }
}
