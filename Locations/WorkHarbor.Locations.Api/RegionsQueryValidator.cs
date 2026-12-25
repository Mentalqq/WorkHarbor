using FluentValidation;

namespace WorkHarbor.Locations.Api;

public sealed class RegionsQueryValidator : AbstractValidator<RegionsQuery>
{
    public const int MaxQueryLength = 100;

    public RegionsQueryValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.CountryCode).NotEmpty().Length(2).WithMessage("Country code must be two letters (ISO 3166-1 alpha-2).");
        RuleFor(x => x.Q).MaximumLength(MaxQueryLength);
    }
}
