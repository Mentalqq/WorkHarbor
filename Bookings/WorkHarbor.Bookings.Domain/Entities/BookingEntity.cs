using WorkHarbor.Bookings.Domain.Enums;
using WorkHarbor.Bookings.Domain.Rules;
using WorkHarbor.SharedKernel;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.Bookings.Domain.Entities;

public sealed class BookingEntity : BaseEntity
{
    public const int MaxNoteLength = 500;
    public const decimal MaxPrice = 9_999_999.99m;
    public const int PriceDecimals = 2;

    public Guid ClientUserId { get; private set; }

    public Guid SpecialistId { get; private set; }

    public Guid SpecialistUserId { get; private set; }

    public Guid CatalogServiceId { get; private set; }

    public string ServiceKey { get; private set; }

    public string ServiceName { get; private set; }

    public decimal Price { get; private set; }

    public string CurrencyCode { get; private set; }

    public BookingStatus Status { get; private set; }

    public DateTime StartsAt { get; private set; }

    public DateTime EndsAt { get; private set; }

    public DateTime? ExpiresAt { get; private set; }

    public string TimeZoneId { get; private set; }

    public string City { get; private set; }

    public string Address { get; private set; }

    public string? Note { get; private set; }

    private BookingEntity(
        Guid clientUserId,
        Guid specialistId,
        Guid specialistUserId,
        Guid catalogServiceId,
        string serviceKey,
        string serviceName,
        decimal price,
        string currencyCode,
        BookingStatus status,
        DateTime startsAt,
        DateTime endsAt,
        DateTime? expiresAt,
        string timeZoneId,
        string city,
        string address,
        string? note)
    {
        ClientUserId = clientUserId;
        SpecialistId = specialistId;
        SpecialistUserId = specialistUserId;
        CatalogServiceId = catalogServiceId;
        ServiceKey = serviceKey;
        ServiceName = serviceName;
        Price = price;
        CurrencyCode = currencyCode;
        Status = status;
        StartsAt = startsAt;
        EndsAt = endsAt;
        ExpiresAt = expiresAt;
        TimeZoneId = timeZoneId;
        City = city;
        Address = address;
        Note = note;
    }

    public static BookingEntity Create(NewBooking booking, DateTime now)
    {
        if (booking.ClientUserId == Guid.Empty || booking.SpecialistId == Guid.Empty || booking.SpecialistUserId == Guid.Empty)
            throw new DomainRuleViolationException("A booking has a client and a specialist.");
        if (booking.ClientUserId == booking.SpecialistUserId)
            throw new DomainRuleViolationException("You cannot book yourself.");
        if (booking.StartsAt <= now)
            throw new DomainRuleViolationException("The start time must be in the future.");
        if (booking.StartsAt > now.AddDays(BookingRules.MaxDaysAhead))
            throw new DomainRuleViolationException($"A booking starts at most {BookingRules.MaxDaysAhead} days ahead.");
        if (booking.StartsAt.Ticks % TimeSpan.TicksPerMinute != 0)
            throw new DomainRuleViolationException("The start time is a whole minute.");

        var note = string.IsNullOrWhiteSpace(booking.Note) ? null : booking.Note.Trim();
        if (note?.Length > MaxNoteLength)
            throw new DomainRuleViolationException($"A note has at most {MaxNoteLength} characters.");

        var dayLater = now.AddHours(BookingRules.HoldLifetimeHours);

        return new BookingEntity(
            booking.ClientUserId,
            booking.SpecialistId,
            booking.SpecialistUserId,
            booking.CatalogServiceId,
            booking.ServiceKey,
            booking.ServiceName,
            ValidPrice(booking.Price),
            booking.CurrencyCode,
            BookingStatus.Held,
            booking.StartsAt,
            booking.StartsAt.AddMinutes(BookingRules.HoldMinutes),
            booking.StartsAt < dayLater ? booking.StartsAt : dayLater,
            booking.TimeZoneId,
            booking.City,
            booking.Address,
            note);
    }

    public BookingStatus EffectiveStatus(DateTime now) => BookingRules.EffectiveStatus(Status, ExpiresAt, EndsAt, now);

    public bool CanSendMessages(DateTime now) => BookingRules.CanSendMessages(EffectiveStatus(now));

    public bool CanStart(Guid userId, DateTime now) =>
        RoleOf(userId) == BookingRole.Specialist && BookingRules.CanStart(EffectiveStatus(now), StartsAt, now);

    public BookingRole? RoleOf(Guid userId)
    {
        if (userId == ClientUserId)
            return BookingRole.Client;

        return userId == SpecialistUserId ? BookingRole.Specialist : null;
    }

    public string? AddressFor(Guid userId, DateTime now) => RoleOf(userId) switch
    {
        BookingRole.Client => Address,
        BookingRole.Specialist when BookingRules.ShowsAddressToSpecialist(EffectiveStatus(now)) => Address,
        _ => null,
    };

    public void Accept(Guid actorUserId, int durationMinutes, decimal price, DateTime now)
    {
        EnsureSpecialist(actorUserId);
        EnsureStatus(now, BookingStatus.Held);
        if (durationMinutes is < BookingRules.MinDurationMinutes or > BookingRules.MaxDurationMinutes)
            throw new DomainRuleViolationException(
                $"The duration is {BookingRules.MinDurationMinutes} to {BookingRules.MaxDurationMinutes} minutes.");

        Price = ValidPrice(price);
        EndsAt = StartsAt.AddMinutes(durationMinutes);
        Leave(BookingStatus.Confirmed);
    }

    public void Decline(Guid actorUserId, DateTime now)
    {
        EnsureSpecialist(actorUserId);
        EnsureStatus(now, BookingStatus.Held);

        Leave(BookingStatus.Declined);
    }

    public void Cancel(Guid actorUserId, DateTime now)
    {
        switch (RoleOf(actorUserId))
        {
            case BookingRole.Client:
                EnsureStatus(now, BookingStatus.Held, BookingStatus.Confirmed);
                Leave(BookingStatus.CancelledByClient);
                break;

            case BookingRole.Specialist:
                EnsureStatus(now, BookingStatus.Confirmed);
                Leave(BookingStatus.CancelledBySpecialist);
                break;

            default:
                throw new BookingActorNotAllowedException();
        }
    }

    public void Start(Guid actorUserId, DateTime now)
    {
        EnsureSpecialist(actorUserId);
        EnsureStatus(now, BookingStatus.Confirmed);
        if (BookingRules.IsTooEarlyToStart(StartsAt, now))
            throw new BookingStartTooEarlyException();

        Leave(BookingStatus.InProgress);
    }

    public void Complete(Guid actorUserId, DateTime now)
    {
        EnsureSpecialist(actorUserId);
        EnsureStatus(now, BookingStatus.InProgress);

        Leave(BookingStatus.Done);
    }

    private void Leave(BookingStatus next)
    {
        Status = next;
        ExpiresAt = null;
    }

    private void EnsureSpecialist(Guid actorUserId)
    {
        if (RoleOf(actorUserId) != BookingRole.Specialist)
            throw new BookingActorNotAllowedException();
    }

    private void EnsureStatus(DateTime now, params BookingStatus[] allowed)
    {
        var status = EffectiveStatus(now);
        if (!allowed.Contains(status))
            throw new BookingActionNotAllowedException(status);
    }

    private static decimal ValidPrice(decimal price)
    {
        var rounded = Math.Round(price, PriceDecimals, MidpointRounding.AwayFromZero);
        if (rounded <= 0 || rounded > MaxPrice)
            throw new DomainRuleViolationException($"Price must be greater than 0 and at most {MaxPrice}.");

        return rounded;
    }
}
