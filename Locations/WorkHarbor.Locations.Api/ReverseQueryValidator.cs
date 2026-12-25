using FluentValidation;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Locations.Api;

public sealed class ReverseQueryValidator : AbstractValidator<ReverseQuery>
{
    public ReverseQueryValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Latitude).NotNull().ValidLatitude();
        RuleFor(x => x.Longitude).NotNull().ValidLongitude();
        RuleFor(x => x.Language).SupportedLanguage()
            .When(x => x.Language is not null);
    }
}
