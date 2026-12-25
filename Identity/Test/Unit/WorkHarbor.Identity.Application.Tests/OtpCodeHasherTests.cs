using WorkHarbor.Identity.Application.Otp;

namespace WorkHarbor.Identity.Application.Tests;

public class OtpCodeHasherTests
{
    private const string Key = "test-only-otp-hash-key-0123456789-abcdef";
    private const string Phone = "+380501234567";
    private const string Code = "123456";

    private static OtpCodeHasher Create(string key = Key) => new(new OtpOptions { HashKey = key });

    [Fact]
    public void Hash_SameInput_GivesTheSameUppercaseHex()
    {
        var hash = Create().Hash(Phone, Code);

        Assert.Equal(hash, Create().Hash(Phone, Code));
        Assert.Matches("^[0-9A-F]{64}$", hash);
        Assert.DoesNotContain(Code, hash);
    }

    [Theory]
    [InlineData("+380501234568", Code, Key)]
    [InlineData(Phone, "123457", Key)]
    [InlineData(Phone, Code, "another-test-only-otp-hash-key-0123456789")]
    public void Hash_DifferentPhoneCodeOrKey_GivesADifferentHash(string phone, string code, string key)
    {
        Assert.NotEqual(Create().Hash(Phone, Code), Create(key).Hash(phone, code));
    }
}
