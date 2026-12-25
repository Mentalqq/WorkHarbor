using WorkHarbor.Files.Contracts;
using WorkHarbor.Files.Domain.Entities;

namespace WorkHarbor.Files.Application.Photos;

public interface IPublicPhotoRepository
{
    void Add(PublicPhotoEntity photo);

    // One conditional update that never loads the blobs; false when no unattached photo of that owner and purpose matched.
    Task<bool> TryMarkAttachedAsync(Guid id, Guid ownerUserId, FilePurpose purpose, CancellationToken cancellationToken);

    // Metadata only: never reads the blob columns.
    Task<PhotoState?> FindStateAsync(Guid id, CancellationToken cancellationToken);

    Task<PhotoBlob?> FindBlobAsync(Guid id, FileVariant variant, CancellationToken cancellationToken);

    Task HardDeleteAsync(Guid id, CancellationToken cancellationToken);

    Task<int> HardDeleteUnattachedAsync(Guid id, CancellationToken cancellationToken);

    Task<int> HardDeleteUnattachedCreatedBeforeAsync(DateTime cutoff, CancellationToken cancellationToken);
}
