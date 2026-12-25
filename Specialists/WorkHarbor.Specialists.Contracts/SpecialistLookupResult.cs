namespace WorkHarbor.Specialists.Contracts;

public sealed record SpecialistLookupResult(
    Guid SpecialistId, Guid UserId, bool IsBookable, string TimeZoneId, string CurrencyCode);
