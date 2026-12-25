namespace WorkHarbor.Locations.Application.Geocoding;

public sealed class GeocoderUnavailableException : Exception
{
    private const string DefaultMessage = "Address lookup is temporarily unavailable.";

    public GeocoderUnavailableException()
        : base(DefaultMessage)
    {
    }

    public GeocoderUnavailableException(Exception innerException)
        : base(DefaultMessage, innerException)
    {
    }
}
