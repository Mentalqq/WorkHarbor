using FluentValidation;

namespace WorkHarbor.Identity.Api.Auth;

public sealed class ExternalSignInRequestValidator : AbstractValidator<ExternalSignInRequest>
{
    public ExternalSignInRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Provider).NotEmpty()
            .Must(value => WireFormat.TryParseExternalProvider(value, out _))
            .WithMessage("Provider must be \"google\" or \"apple\".");
        RuleFor(x => x.IdToken).NotEmpty();
    }
}
