using Microsoft.EntityFrameworkCore;
using WorkHarbor.Files.Application.Photos;
using WorkHarbor.Files.Contracts;
using WorkHarbor.Files.Domain.Entities;

namespace WorkHarbor.Files.Infrastructure.Persistence.Repositories;

public sealed class PublicPhotoRepository : IPublicPhotoRepository
{
    private readonly FilesModuleDbContext _db;

    public PublicPhotoRepository(FilesModuleDbContext db)
    {
        _db = db;
    }

    public void Add(PublicPhotoEntity photo) => _db.PublicPhotos.Add(photo);

    // ExecuteUpdate skips SaveChanges stamping, so UpdatedAt stays unset; the xmin token still moves.
    public async Task<bool> TryMarkAttachedAsync(
        Guid id, Guid ownerUserId, FilePurpose purpose, CancellationToken cancellationToken) =>
        await _db.PublicPhotos
            .Where(p => p.Id == id && p.OwnerUserId == ownerUserId && p.Purpose == purpose && !p.IsAttached)
            .ExecuteUpdateAsync(setters => setters.SetProperty(p => p.IsAttached, true), cancellationToken) > 0;

    public Task<PhotoState?> FindStateAsync(Guid id, CancellationToken cancellationToken) =>
        _db.PublicPhotos.AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PhotoState(p.OwnerUserId, p.Purpose, p.IsAttached))
            .SingleOrDefaultAsync(cancellationToken);

    // Two branches, not a ternary inside the projection: only the requested blob column may be read.
    public Task<PhotoBlob?> FindBlobAsync(Guid id, FileVariant variant, CancellationToken cancellationToken)
    {
        var photos = _db.PublicPhotos.AsNoTracking().Where(p => p.Id == id);

        return variant == FileVariant.Thumbnail
            ? photos.Select(p => new PhotoBlob(p.Thumbnail, p.ContentType)).SingleOrDefaultAsync(cancellationToken)
            : photos.Select(p => new PhotoBlob(p.Content, p.ContentType)).SingleOrDefaultAsync(cancellationToken);
    }

    // Hard delete on purpose: reclaiming the blob space is the point. Set-based, because SaveChanges stamping turns Remove into a soft delete.
    public Task HardDeleteAsync(Guid id, CancellationToken cancellationToken) =>
        _db.PublicPhotos.Where(p => p.Id == id).ExecuteDeleteAsync(cancellationToken);

    public Task<int> HardDeleteUnattachedAsync(Guid id, CancellationToken cancellationToken) =>
        _db.PublicPhotos.Where(p => p.Id == id && !p.IsAttached).ExecuteDeleteAsync(cancellationToken);

    public Task<int> HardDeleteUnattachedCreatedBeforeAsync(DateTime cutoff, CancellationToken cancellationToken) =>
        _db.PublicPhotos.Where(p => !p.IsAttached && p.CreatedAt < cutoff).ExecuteDeleteAsync(cancellationToken);
}
