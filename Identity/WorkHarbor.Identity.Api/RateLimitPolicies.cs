namespace WorkHarbor.Identity.Api;

public static class RateLimitPolicies
{
    public const string OtpRequest = "otp-request";

    public const string OtpVerify = "otp-verify";

    public const string ExternalSignIn = "external-sign-in";

    public const string Refresh = "session-refresh";
}
