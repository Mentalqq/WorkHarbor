namespace WorkHarbor.Bookings.Application.FreeTimes;

public sealed class PastDateException() : Exception("The first date is before the specialist's today.");
