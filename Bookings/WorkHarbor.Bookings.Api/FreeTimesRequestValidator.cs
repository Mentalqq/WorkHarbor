using FluentValidation;

namespace WorkHarbor.Bookings.Api;

public sealed class FreeTimesRequestValidator : AbstractValidator<FreeTimesRequest>
{
    public FreeTimesRequestValidator()
    {
        RuleFor(x => x.SpecialistId).NotEmpty();
        RuleFor(x => x.From).NotNull();
        RuleFor(x => x.Days).NotNull().InclusiveBetween(1, FreeTimesRequest.MaxDays);
    }
}
