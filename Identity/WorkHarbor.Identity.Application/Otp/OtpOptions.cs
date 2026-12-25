namespace WorkHarbor.Identity.Application.Otp;

public sealed class OtpOptions
{
    public const string SectionName = "Otp";

    // required: the options binder skips the constructor, so ValidateOnStart is what proves it was configured.
    public required string HashKey { get; set; }
}
