namespace WorkHarbor.Bookings.Api;

public sealed record FreeTimesRequest(Guid? SpecialistId, DateOnly? From, int? Days)
{
    public const int MaxDays = 14;
}
