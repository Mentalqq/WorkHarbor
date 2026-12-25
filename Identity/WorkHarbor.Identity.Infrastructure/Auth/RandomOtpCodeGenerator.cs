using System.Globalization;
using System.Security.Cryptography;
using WorkHarbor.Identity.Application.Otp;

namespace WorkHarbor.Identity.Infrastructure.Auth;

public sealed class RandomOtpCodeGenerator : IOtpCodeGenerator
{
    public string Generate() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
}
