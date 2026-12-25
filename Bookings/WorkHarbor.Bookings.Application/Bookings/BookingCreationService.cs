using WorkHarbor.Bookings.Application.FreeTimes;
using WorkHarbor.Bookings.Domain.Entities;
using WorkHarbor.Bookings.Domain.Rules;
using WorkHarbor.Bookings.Domain.Scheduling;
using WorkHarbor.Identity.Contracts;
using WorkHarbor.SharedKernel.Time;
using WorkHarbor.Specialists.Contracts;

namespace WorkHarbor.Bookings.Application.Bookings;

public sealed class BookingCreationService
{
    private readonly IBookingRepository _bookings;
    private readonly IBookingsUnitOfWork _unitOfWork;
    private readonly ISpecialistLookup _specialists;
    private readonly IAccountLookup _accounts;
    private readonly FreeTimeService _freeTimes;
    private readonly BookingViewBuilder _views;
    private readonly IClock _clock;

    public BookingCreationService(
        IBookingRepository bookings,
        IBookingsUnitOfWork unitOfWork,
        ISpecialistLookup specialists,
        IAccountLookup accounts,
        FreeTimeService freeTimes,
        BookingViewBuilder views,
        IClock clock)
    {
        _bookings = bookings;
        _unitOfWork = unitOfWork;
        _specialists = specialists;
        _accounts = accounts;
        _freeTimes = freeTimes;
        _views = views;
        _clock = clock;
    }

    public async Task<BookingView> CreateAsync(
        Guid clientUserId, CreateBookingCommand command, CancellationToken cancellationToken)
    {
        var specialist = await _specialists.FindAsync(command.SpecialistId, cancellationToken)
            ?? throw new SpecialistNotFoundException();
        if (!specialist.IsBookable)
            throw new SpecialistNotBookableException();

        var service = await _specialists.FindServiceAsync(command.SpecialistId, command.ServiceId, cancellationToken)
            ?? throw new ServiceNotFoundException();
        var place = await _accounts.FindAddressAsync(clientUserId, cancellationToken)
            ?? throw new ClientAddressMissingException();

        var draft = new NewBooking(
            clientUserId,
            specialist.SpecialistId,
            specialist.UserId,
            service.CatalogServiceId,
            service.Key,
            service.Name,
            service.Price,
            specialist.CurrencyCode,
            command.StartsAt,
            specialist.TimeZoneId,
            place.City,
            place.Address,
            command.Note);

        var now = _clock.UtcNow;
        var booking = BookingEntity.Create(draft, now);

        await _unitOfWork.ExecuteForClientAndSpecialistAsync(clientUserId, specialist.SpecialistId, async token =>
        {
            await _bookings.ExpireOverdueHoldsAsync(specialist.SpecialistId, now, token);

            if (await _bookings.CountOpenHoldsAsync(clientUserId, now, token) >= BookingRules.MaxOpenHoldsPerClient)
                throw new TooManyOpenHoldsException();

            var date = LocalCalendar.DateOf(booking.StartsAt, specialist.TimeZoneId);
            var free = await _freeTimes.CalculateAsync(specialist.SpecialistId, [date], now, token);
            if (!FreeStartTimes.Allows(free[0].Intervals, booking.StartsAt))
                throw new StartTimeUnavailableException();

            _bookings.Add(booking);
            await _unitOfWork.SaveChangesAsync(token);
        }, cancellationToken);

        return await _views.BuildAsync(booking, clientUserId, now, cancellationToken);
    }
}
