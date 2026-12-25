namespace WorkHarbor.Files.Api;

public static class FileRateLimitPolicies
{
    public const string Upload = "file-upload";

    // Each upload holds the whole source image and its decoded bitmap in memory, so concurrency is capped globally, not per user.
    public const int MaxConcurrentUploads = 4;
}
