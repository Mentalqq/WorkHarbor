using FluentValidation;
using WorkHarbor.SharedKernel.AspNetCore;
using WorkHarbor.Identity.Domain.ValueObjects;

namespace WorkHarbor.Identity.Api.Users;

public sealed class UpdateLocationRequestValidator : AbstractValidator<UpdateLocationRequest>
{
    public UpdateLocationRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.CountryCode).NotEmpty().CountryCodeFormat();
        RuleFor(x => x.City).NotEmpty().MaximumLength(Location.MaxCityLength);
        RuleFor(x => x.Region).MaximumLength(Location.MaxRegionLength);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(Location.MaxAddressLength);
        RuleFor(x => x.Latitude).NotNull().ValidLatitude();
        RuleFor(x => x.Longitude).NotNull().ValidLongitude();
        RuleFor(x => x.PostalCode).MaximumLength(Location.MaxPostalCodeLength);
    }
}
