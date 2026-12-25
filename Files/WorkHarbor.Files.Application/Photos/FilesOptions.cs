namespace WorkHarbor.Files.Application.Photos;

public sealed class FilesOptions
{
    public const string SectionName = "Files";

    public int MaxUploadBytes { get; set; } = 10 * 1024 * 1024;

    public int MaxSourceLongSide { get; set; } = 12000;

    public long MaxSourcePixels { get; set; } = 25_000_000;

    public TimeSpan SweepInterval { get; set; } = TimeSpan.FromMinutes(10);

    public TimeSpan OrphanMaxAge { get; set; } = TimeSpan.FromHours(24);
}
