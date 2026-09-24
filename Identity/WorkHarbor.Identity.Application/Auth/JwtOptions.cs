namespace WorkHarbor.Identity.Application.Auth;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    // required: the options binder skips the constructor, so ValidateOnStart is what proves these were configured.
    public required string SigningKey { get; set; }

    public required string Issuer { get; set; }

    public required string Audience { get; set; }

    public int AccessTokenMinutes { get; set; } = 15;
}
