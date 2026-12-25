namespace WorkHarbor.Files.Contracts;

public sealed record FileContent(byte[] Bytes, string ContentType, string ETag);
