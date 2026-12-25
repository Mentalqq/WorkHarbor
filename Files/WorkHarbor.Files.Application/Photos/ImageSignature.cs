namespace WorkHarbor.Files.Application.Photos;

// Never trust the extension or the client content type: only the leading bytes decide.
public static class ImageSignature
{
    private const int WebpTagOffset = 8;

    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF];
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly byte[] RiffTag = [0x52, 0x49, 0x46, 0x46];
    private static readonly byte[] WebpTag = [0x57, 0x45, 0x42, 0x50];

    public static bool IsSupported(ReadOnlySpan<byte> bytes) =>
        bytes.StartsWith(Jpeg)
        || bytes.StartsWith(Png)
        || (bytes.StartsWith(RiffTag)
            && bytes.Length >= WebpTagOffset + WebpTag.Length
            && bytes.Slice(WebpTagOffset, WebpTag.Length).SequenceEqual(WebpTag));
}
