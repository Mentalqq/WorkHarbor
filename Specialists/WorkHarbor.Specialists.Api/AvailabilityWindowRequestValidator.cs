using FluentValidation;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Specialists.Api;

public sealed class AvailabilityWindowRequestValidator : AbstractValidator<AvailabilityWindowRequest>
{
    public AvailabilityWindowRequestValidator()
    {
        RuleFor(x => x.DayOfWeek).NotEmpty()
            .Must(value => EnumWireFormat.TryParse<DayOfWeek>(value, out _))
            .WithMessage("Day of week must be a weekday name such as \"monday\".");
        RuleFor(x => x.Start).NotNull();
        RuleFor(x => x.End).NotNull();
    }
}
