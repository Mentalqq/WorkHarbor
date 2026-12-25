using FluentValidation;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Identity.Api.Users;

public sealed class UpdateLanguageRequestValidator : AbstractValidator<UpdateLanguageRequest>
{
    public UpdateLanguageRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Language).NotEmpty().SupportedLanguage();
    }
}
