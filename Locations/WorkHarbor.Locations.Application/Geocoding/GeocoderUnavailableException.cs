namespace WorkHarbor.Locations.Application.Geocoding;

public sealed class GeocoderUnavailableException(Exception innerException)
    : Exception("Address lookup is temporarily unavailable.", innerException);
