using WorkHarbor.Locations.Application.Geocoding;
using WorkHarbor.Locations.Application.Resolve;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Locations.Api;

public sealed class LocationsExceptionHandler : ProblemExceptionHandler
{
    public LocationsExceptionHandler(IProblemDetailsService problemDetailsService)
        : base(problemDetailsService)
    {
    }

    protected override (int Status, string Title)? Map(Exception exception) => exception switch
    {
        AddressNotFoundException => (StatusCodes.Status404NotFound, "Address not found."),
        GeocoderUnavailableException => (StatusCodes.Status503ServiceUnavailable, "Address lookup unavailable."),
        _ => null,
    };
}
