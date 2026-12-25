namespace WorkHarbor.Identity.Contracts;

public sealed record AccountLookupResult(Guid UserId, string? FullName, bool IsSpecialist, bool HasPhoto);
