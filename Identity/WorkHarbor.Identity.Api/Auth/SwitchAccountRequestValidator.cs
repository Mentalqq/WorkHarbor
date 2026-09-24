using FluentValidation;

namespace WorkHarbor.Identity.Api.Auth;

public sealed class SwitchAccountRequestValidator : AbstractValidator<SwitchAccountRequest>
{
    public SwitchAccountRequestValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
