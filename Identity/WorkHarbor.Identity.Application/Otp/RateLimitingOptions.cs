namespace WorkHarbor.Identity.Application.Otp;

// The IP limits are enforced by the Api rate limiter, the per-phone limits by PhoneSignInService.
public sealed class RateLimitingOptions
{
    public const string SectionName = "RateLimiting";

    public int OtpRequestPerIpLimit { get; set; } = 10;

    public int OtpVerifyPerIpLimit { get; set; } = 20;

    public int ExternalSignInPerIpLimit { get; set; } = 30;

    // High on purpose: mobile carriers put many users behind one IP.
    public int RefreshPerIpLimit { get; set; } = 300;

    public int IpWindowMinutes { get; set; } = 10;

    public int OtpRequestPerPhoneIntervalSeconds { get; set; } = 30;

    public int OtpRequestPerPhonePerHour { get; set; } = 5;

    // Independent from the per-hour count above: a hard, non-rolling block once this many sends land inside the window.
    public int OtpRequestMaxSendsPerPhone { get; set; } = 3;

    public int OtpRequestBlockWindowHours { get; set; } = 24;
}
