namespace WorkHarbor.Identity.Application.Otp;

public sealed class TooManyRequestsException(TimeSpan retryAfter) : Exception("Too many requests. Try again later.")
{
    public TimeSpan RetryAfter { get; } = retryAfter;
}
