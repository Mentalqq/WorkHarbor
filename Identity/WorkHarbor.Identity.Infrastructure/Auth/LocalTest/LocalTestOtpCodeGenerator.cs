using Microsoft.Extensions.Configuration;
using WorkHarbor.Identity.Application.Otp;

namespace WorkHarbor.Identity.Infrastructure.Auth.LocalTest;

// Development only.
public sealed class LocalTestOtpCodeGenerator : IOtpCodeGenerator
{
    public const string ConfigKey = "Otp:FixedCode";

    private readonly IConfiguration _configuration;
    private readonly IOtpCodeGenerator _fallback;

    public LocalTestOtpCodeGenerator(IConfiguration configuration, IOtpCodeGenerator fallback)
    {
        _configuration = configuration;
        _fallback = fallback;
    }

    public string Generate() =>
        _configuration[ConfigKey] is { Length: > 0 } fixedCode ? fixedCode : _fallback.Generate();
}
