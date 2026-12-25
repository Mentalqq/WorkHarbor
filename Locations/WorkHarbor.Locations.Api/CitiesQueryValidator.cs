using FluentValidation;

namespace WorkHarbor.Locations.Api;

public sealed class CitiesQueryValidator : AbstractValidator<CitiesQuery>
{
    public CitiesQueryValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.RegionId).NotEmpty();
        RuleFor(x => x.Q).MaximumLength(RegionsQueryValidator.MaxQueryLength);
    }
}
