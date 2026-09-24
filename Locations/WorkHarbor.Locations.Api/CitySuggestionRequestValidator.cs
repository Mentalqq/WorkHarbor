using FluentValidation;
using WorkHarbor.Locations.Domain.Entities;
using WorkHarbor.SharedKernel.Geo;

namespace WorkHarbor.Locations.Api;

public sealed class CitySuggestionRequestValidator : AbstractValidator<CitySuggestionRequest>
{
    public CitySuggestionRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.CountryCode).NotEmpty().Matches(@"^[A-Za-z]{2}\z")
            .WithMessage("Country code must be two letters (ISO 3166-1 alpha-2).");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(CitySuggestionEntity.MaxNameLength);
        RuleFor(x => x.Latitude).NotNull()
            .Must(value => GeoCoordinates.IsValidLatitude(value.GetValueOrDefault()))
            .WithMessage("Latitude must be between -90 and 90.");
        RuleFor(x => x.Longitude).NotNull()
            .Must(value => GeoCoordinates.IsValidLongitude(value.GetValueOrDefault()))
            .WithMessage("Longitude must be between -180 and 180.");
    }
}
