namespace WorkHarbor.Bookings.Domain.Rules;

public sealed class BookingStartTooEarlyException()
    : Exception($"A job can be started at most {BookingRules.StartLeadHours} hours before its time.");
