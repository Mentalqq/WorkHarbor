using WorkHarbor.Files.Application.Photos;

namespace WorkHarbor.Files.Application.Tests;

public class ImageSignatureTests
{
    public static TheoryData<string, byte[], bool> Cases => new()
    {
        { "jpeg", [0xFF, 0xD8, 0xFF, 0xE1, 0x00], true },
        { "png", [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00], true },
        { "webp", "RIFF\0\0\0\0WEBPVP8 "u8.ToArray(), true },
        { "wav (riff but not webp)", "RIFF\0\0\0\0WAVEfmt "u8.ToArray(), false },
        { "gif", "GIF89a"u8.ToArray(), false },
        { "pdf", "%PDF-1.7"u8.ToArray(), false },
        { "truncated riff", "RIFF\0\0\0\0WE"u8.ToArray(), false },
        { "truncated png", [0x89, 0x50, 0x4E], false },
        { "empty", [], false },
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void IsSupported_LeadingBytes_MatchesOnlyJpegPngAndWebp(string name, byte[] bytes, bool expected)
    {
        Assert.True(ImageSignature.IsSupported(bytes) == expected, name);
    }
}
