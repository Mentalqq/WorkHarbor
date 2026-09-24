using FluentValidation;
using WorkHarbor.SharedKernel.Languages;

namespace WorkHarbor.Identity.Api.Users;

public sealed class UpdateLanguageRequestValidator : AbstractValidator<UpdateLanguageRequest>
{
    public UpdateLanguageRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Language).NotEmpty()
            .Must(SupportedLanguages.IsSupported)
            .WithMessage("Language must be one of: " + string.Join(", ", SupportedLanguages.All) + ".");
    }
}
