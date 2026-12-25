using FluentValidation;
using WorkHarbor.SharedKernel.Geo;
using WorkHarbor.SharedKernel.Languages;

namespace WorkHarbor.SharedKernel.AspNetCore;

public static class RequestRuleExtensions
{
    public static IRuleBuilderOptions<T, string?> CountryCodeFormat<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Matches(@"^[A-Za-z]{2}\z").WithMessage("Country code must be two letters (ISO 3166-1 alpha-2).");

    public static IRuleBuilderOptions<T, string?> SupportedLanguage<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(SupportedLanguages.IsSupported)
            .WithMessage("Language must be one of: " + string.Join(", ", SupportedLanguages.All) + ".");

    public static IRuleBuilderOptions<T, double?> ValidLatitude<T>(this IRuleBuilder<T, double?> rule) =>
        rule.Must(value => GeoCoordinates.IsValidLatitude(value.GetValueOrDefault()))
            .WithMessage("Latitude must be between -90 and 90.");

    public static IRuleBuilderOptions<T, double?> ValidLongitude<T>(this IRuleBuilder<T, double?> rule) =>
        rule.Must(value => GeoCoordinates.IsValidLongitude(value.GetValueOrDefault()))
            .WithMessage("Longitude must be between -180 and 180.");
}
