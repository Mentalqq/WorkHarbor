using Microsoft.EntityFrameworkCore;
using WorkHarbor.Specialists.Application.Photos;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Repositories;

public sealed class SpecialistPhotoRepository : ISpecialistPhotoRepository
{
    private readonly SpecialistsModuleDbContext _db;

    public SpecialistPhotoRepository(SpecialistsModuleDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<SpecialistPhotoEntity>> ListByProfileAsync(
        Guid specialistProfileId, CancellationToken cancellationToken) =>
        await _db.SpecialistPhotos.AsNoTracking()
            .Where(p => p.SpecialistProfileId == specialistProfileId)
            .OrderBy(p => p.Position)
            .ToListAsync(cancellationToken);

    public Task<SpecialistPhotoEntity?> FindByFileForUpdateAsync(
        Guid specialistProfileId, Guid fileId, CancellationToken cancellationToken) =>
        _db.SpecialistPhotos.SingleOrDefaultAsync(
            p => p.SpecialistProfileId == specialistProfileId && p.FileId == fileId, cancellationToken);

    public void Add(SpecialistPhotoEntity photo) => _db.SpecialistPhotos.Add(photo);

    public void Remove(SpecialistPhotoEntity photo) => _db.SpecialistPhotos.Remove(photo);
}
