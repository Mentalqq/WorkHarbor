using FluentValidation;
using WorkHarbor.Identity.Domain.ValueObjects;
using WorkHarbor.SharedKernel.Geo;

namespace WorkHarbor.Identity.Api.Users;

public sealed class UpdateLocationRequestValidator : AbstractValidator<UpdateLocationRequest>
{
    public UpdateLocationRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.CountryCode).NotEmpty().Matches(@"^[A-Za-z]{2}\z")
            .WithMessage("Country code must be two letters (ISO 3166-1 alpha-2).");
        RuleFor(x => x.City).NotEmpty().MaximumLength(Location.MaxCityLength);
        RuleFor(x => x.Region).MaximumLength(Location.MaxRegionLength);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(Location.MaxAddressLength);
        RuleFor(x => x.Latitude).NotNull()
            .Must(value => GeoCoordinates.IsValidLatitude(value.GetValueOrDefault()))
            .WithMessage("Latitude must be between -90 and 90.");
        RuleFor(x => x.Longitude).NotNull()
            .Must(value => GeoCoordinates.IsValidLongitude(value.GetValueOrDefault()))
            .WithMessage("Longitude must be between -180 and 180.");
        RuleFor(x => x.PostalCode).MaximumLength(Location.MaxPostalCodeLength);
    }
}
