namespace WorkHarbor.Files.Application.Photos;

public sealed class UnattachedPhotoDeleter
{
    private readonly IPublicPhotoRepository _photos;

    public UnattachedPhotoDeleter(IPublicPhotoRepository photos)
    {
        _photos = photos;
    }

    public async Task DeleteAsync(Guid fileId, Guid ownerUserId, CancellationToken cancellationToken)
    {
        var state = await _photos.FindStateAsync(fileId, cancellationToken);
        if (state is null)
            return;
        if (state.OwnerUserId != ownerUserId)
            throw new PhotoNotFoundException();
        if (state.IsAttached)
            throw new PhotoInUseException();

        if (await _photos.HardDeleteUnattachedAsync(fileId, cancellationToken) > 0)
            return;

        // Nothing deleted: it was attached in the meantime, or another request already removed it.
        if (await _photos.FindStateAsync(fileId, cancellationToken) is not null)
            throw new PhotoInUseException();
    }
}
