using FluentValidation;

namespace WorkHarbor.Specialists.Api;

public sealed class SetVisibilityRequestValidator : AbstractValidator<SetVisibilityRequest>
{
    public SetVisibilityRequestValidator()
    {
        RuleFor(x => x.IsHidden).NotNull();
    }
}
