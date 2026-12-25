using FluentValidation;
using WorkHarbor.Bookings.Application.Bookings;
using WorkHarbor.Bookings.Domain.Enums;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Bookings.Api;

public sealed class ListBookingsRequestValidator : AbstractValidator<ListBookingsRequest>
{
    public ListBookingsRequestValidator()
    {
        RuleFor(x => x.As).Must(value => EnumWireFormat.TryParse<BookingRole>(value, out _))
            .WithMessage("As must be \"client\" or \"specialist\".");
        RuleFor(x => x.Group).Must(value => EnumWireFormat.TryParse<BookingGroup>(value, out _))
            .WithMessage("Group must be \"requests\", \"upcoming\" or \"past\".");
        RuleFor(x => x.Page).InclusiveBetween(1, ListBookingsRequest.MaxPage);
        RuleFor(x => x.PageSize).InclusiveBetween(1, ListBookingsRequest.MaxPageSize);
    }
}
