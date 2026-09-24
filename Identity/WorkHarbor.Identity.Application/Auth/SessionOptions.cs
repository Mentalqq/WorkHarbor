namespace WorkHarbor.Identity.Application.Auth;

public sealed class SessionOptions
{
    public const string SectionName = "Session";

    public int RefreshTokenDays { get; set; } = 365;

    public int RotationReuseGraceSeconds { get; set; } = 10;

    public int MaxAccountsPerAuthCredential { get; set; } = 10;
}
