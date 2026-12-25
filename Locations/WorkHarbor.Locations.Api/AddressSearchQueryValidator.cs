using FluentValidation;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Locations.Api;

public sealed class AddressSearchQueryValidator : AbstractValidator<AddressSearchQuery>
{
    public const int MinQueryLength = 3;
    public const int MaxQueryLength = 200;

    public AddressSearchQueryValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Q).NotEmpty()
            .Must(value => value.Trim().Length is >= MinQueryLength and <= MaxQueryLength)
            .WithMessage($"Search text must be {MinQueryLength}-{MaxQueryLength} characters.");
        RuleFor(x => x.Language).SupportedLanguage()
            .When(x => x.Language is not null);
        RuleFor(x => x.CountryCode).CountryCodeFormat()
            .When(x => x.CountryCode is not null);
    }
}
