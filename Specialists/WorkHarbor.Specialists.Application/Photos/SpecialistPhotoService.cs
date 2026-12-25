using Microsoft.Extensions.Logging;
using WorkHarbor.Files.Contracts;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Photos;

public sealed partial class SpecialistPhotoService
{
    private readonly ISpecialistProfileRepository _profiles;
    private readonly ISpecialistPhotoRepository _photos;
    private readonly ISpecialistsUnitOfWork _unitOfWork;
    private readonly IFileStorage _files;
    private readonly SpecialistProfileReader _reader;
    private readonly ILogger<SpecialistPhotoService> _logger;

    public SpecialistPhotoService(
        ISpecialistProfileRepository profiles,
        ISpecialistPhotoRepository photos,
        ISpecialistsUnitOfWork unitOfWork,
        IFileStorage files,
        SpecialistProfileReader reader,
        ILogger<SpecialistPhotoService> logger)
    {
        _profiles = profiles;
        _photos = photos;
        _unitOfWork = unitOfWork;
        _files = files;
        _reader = reader;
        _logger = logger;
    }

    // Attach before saving: a cross-module call cannot be atomic, and a leaked attached file is harmless where a row pointing at a swept file is not.
    public async Task<SpecialistProfile> AddAsync(Guid userId, Guid fileId, CancellationToken cancellationToken)
    {
        var profile = await _profiles.FindByUserIdForGuardedChangeAsync(userId, cancellationToken)
            ?? throw new SpecialistProfileNotFoundException();

        var existing = await _photos.ListByProfileAsync(profile.Id, cancellationToken);
        if (existing.Any(photo => photo.FileId == fileId))
            throw new PhotoAlreadyAttachedException();
        if (existing.Count >= SpecialistPhotoEntity.MaxWorkPhotos)
            throw new PhotoLimitReachedException();

        await _files.MarkAttachedAsync(FilePurpose.WorkPhoto, fileId, userId, cancellationToken);

        var position = existing.Count == 0 ? 0 : existing.Max(photo => photo.Position) + 1;
        _photos.Add(SpecialistPhotoEntity.Create(profile.Id, fileId, position));
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _reader.GetAsync(userId, cancellationToken);
    }

    public async Task RemoveAsync(Guid userId, Guid fileId, CancellationToken cancellationToken)
    {
        var profile = await _profiles.FindByUserIdAsync(userId, cancellationToken)
            ?? throw new SpecialistProfileNotFoundException();

        var photo = await _photos.FindByFileForUpdateAsync(profile.Id, fileId, cancellationToken)
            ?? throw new SpecialistPhotoNotFoundException();

        _photos.Remove(photo);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await DeleteFileQuietlyAsync(fileId, userId, cancellationToken);
    }

    // The row is already gone; a failed delete leaves an attached file no sweep reclaims, so it is logged.
    private async Task DeleteFileQuietlyAsync(Guid fileId, Guid ownerUserId, CancellationToken cancellationToken)
    {
        try
        {
            await _files.DeleteAsync(fileId, ownerUserId, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogPhotoDeleteFailed(_logger, ex, fileId);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Could not delete removed work photo {FileId}")]
    private static partial void LogPhotoDeleteFailed(ILogger logger, Exception exception, Guid fileId);
}
