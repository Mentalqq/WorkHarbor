using FluentValidation;
using WorkHarbor.Bookings.Domain.Entities;

namespace WorkHarbor.Bookings.Api;

public sealed class CreateBookingRequestValidator : AbstractValidator<CreateBookingRequest>
{
    public CreateBookingRequestValidator()
    {
        RuleFor(x => x.SpecialistId).NotEmpty();
        RuleFor(x => x.ServiceId).NotEmpty();
        RuleFor(x => x.StartsAt).NotNull();
        RuleFor(x => x.Note).MaximumLength(BookingEntity.MaxNoteLength);
    }
}
