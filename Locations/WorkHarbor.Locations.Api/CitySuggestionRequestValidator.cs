using FluentValidation;
using WorkHarbor.SharedKernel.AspNetCore;
using WorkHarbor.Locations.Domain.Entities;

namespace WorkHarbor.Locations.Api;

public sealed class CitySuggestionRequestValidator : AbstractValidator<CitySuggestionRequest>
{
    public CitySuggestionRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.CountryCode).NotEmpty().CountryCodeFormat();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(CitySuggestionEntity.MaxNameLength);
        RuleFor(x => x.Latitude).NotNull().ValidLatitude();
        RuleFor(x => x.Longitude).NotNull().ValidLongitude();
    }
}
