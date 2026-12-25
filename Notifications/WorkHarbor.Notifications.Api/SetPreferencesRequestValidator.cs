using FluentValidation;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Notifications.Api;

public sealed class SetPreferencesRequestValidator : AbstractValidator<SetPreferencesRequest>
{
    public SetPreferencesRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Categories).NotNull();
        RuleForEach(x => x.Categories).NotNull().SetValidator(new CategoryPreferenceRequestValidator());
        RuleFor(x => x.Categories)
            .Must(categories => categories is null
                || categories.Select(item => item?.Category?.ToLowerInvariant()).Distinct().Count() == categories.Count)
            .WithMessage("Categories must not repeat.");
    }
}
