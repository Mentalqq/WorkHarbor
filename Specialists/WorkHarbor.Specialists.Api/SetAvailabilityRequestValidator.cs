using FluentValidation;

namespace WorkHarbor.Specialists.Api;

public sealed class SetAvailabilityRequestValidator : AbstractValidator<SetAvailabilityRequest>
{
    public SetAvailabilityRequestValidator()
    {
        RuleFor(x => x.Windows).NotNull();
        RuleForEach(x => x.Windows).NotNull().SetValidator(new AvailabilityWindowRequestValidator());
    }
}
