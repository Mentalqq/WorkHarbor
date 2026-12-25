using WorkHarbor.Files.Contracts;

namespace WorkHarbor.Files.Api;

public static class FilePurposeNames
{
    public const string ProfilePhoto = "profilePhoto";
    public const string WorkPhoto = "workPhoto";

    public static bool IsKnown(string? name) =>
        string.Equals(name, ProfilePhoto, StringComparison.OrdinalIgnoreCase)
        || string.Equals(name, WorkPhoto, StringComparison.OrdinalIgnoreCase);

    // Callers validate with IsKnown first; an unknown name here is a bug, not a client error.
    public static FilePurpose Parse(string name) =>
        string.Equals(name, ProfilePhoto, StringComparison.OrdinalIgnoreCase) ? FilePurpose.ProfilePhoto
        : string.Equals(name, WorkPhoto, StringComparison.OrdinalIgnoreCase) ? FilePurpose.WorkPhoto
        : throw new ArgumentOutOfRangeException(nameof(name), name, "Unknown file purpose.");
}
