using System.Security.Cryptography;
using System.Text;

namespace WorkHarbor.Identity.Application.Otp;

// Keyed: six digits are few enough to reverse an unkeyed hash from a leaked table.
public sealed class OtpCodeHasher
{
    private readonly byte[] _key;

    public OtpCodeHasher(OtpOptions options) => _key = Encoding.UTF8.GetBytes(options.HashKey);

    public string Hash(string phone, string code) =>
        Convert.ToHexString(HMACSHA256.HashData(_key, Encoding.UTF8.GetBytes($"{phone}:{code}")));
}
