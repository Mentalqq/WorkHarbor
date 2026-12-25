using FluentValidation;
using WorkHarbor.Bookings.Domain.Entities;
using WorkHarbor.Bookings.Domain.Rules;

namespace WorkHarbor.Bookings.Api;

public sealed class AcceptBookingRequestValidator : AbstractValidator<AcceptBookingRequest>
{
    public AcceptBookingRequestValidator()
    {
        RuleFor(x => x.DurationMinutes).NotNull()
            .InclusiveBetween(BookingRules.MinDurationMinutes, BookingRules.MaxDurationMinutes);
        RuleFor(x => x.Price).NotNull().GreaterThan(0).LessThanOrEqualTo(BookingEntity.MaxPrice);
    }
}
