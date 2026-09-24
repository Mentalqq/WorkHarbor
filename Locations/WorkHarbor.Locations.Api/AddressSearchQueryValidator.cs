using FluentValidation;
using WorkHarbor.SharedKernel.Languages;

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
        RuleFor(x => x.Language).Must(SupportedLanguages.IsSupported)
            .When(x => x.Language is not null)
            .WithMessage("Language must be one of: " + string.Join(", ", SupportedLanguages.All) + ".");
        RuleFor(x => x.CountryCode).Matches(@"^[A-Za-z]{2}\z")
            .When(x => x.CountryCode is not null)
            .WithMessage("Country code must be two letters (ISO 3166-1 alpha-2).");
    }
}
