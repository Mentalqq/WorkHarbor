using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Files.Application.Photos;

public sealed class OrphanSweeper
{
    private readonly IPublicPhotoRepository _photos;
    private readonly IClock _clock;
    private readonly FilesOptions _options;

    public OrphanSweeper(IPublicPhotoRepository photos, IClock clock, FilesOptions options)
    {
        _photos = photos;
        _clock = clock;
        _options = options;
    }

    public Task<int> SweepAsync(CancellationToken cancellationToken) =>
        _photos.HardDeleteUnattachedCreatedBeforeAsync(_clock.UtcNow - _options.OrphanMaxAge, cancellationToken);
}
