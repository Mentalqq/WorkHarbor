using FluentValidation;
using WorkHarbor.SharedKernel.Geo;
using WorkHarbor.SharedKernel.Languages;

namespace WorkHarbor.Locations.Api;

public sealed class ReverseQueryValidator : AbstractValidator<ReverseQuery>
{
    public ReverseQueryValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Latitude).NotNull()
            .Must(value => GeoCoordinates.IsValidLatitude(value.GetValueOrDefault()))
            .WithMessage("Latitude must be between -90 and 90.");
        RuleFor(x => x.Longitude).NotNull()
            .Must(value => GeoCoordinates.IsValidLongitude(value.GetValueOrDefault()))
            .WithMessage("Longitude must be between -180 and 180.");
        RuleFor(x => x.Language).Must(SupportedLanguages.IsSupported)
            .When(x => x.Language is not null)
            .WithMessage("Language must be one of: " + string.Join(", ", SupportedLanguages.All) + ".");
    }
}
