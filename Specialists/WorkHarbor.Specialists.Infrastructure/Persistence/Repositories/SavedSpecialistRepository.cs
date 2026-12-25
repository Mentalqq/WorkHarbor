using Microsoft.EntityFrameworkCore;
using WorkHarbor.Specialists.Application.Saved;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Repositories;

public sealed class SavedSpecialistRepository : ISavedSpecialistRepository
{
    private readonly SpecialistsModuleDbContext _db;

    public SavedSpecialistRepository(SpecialistsModuleDbContext db)
    {
        _db = db;
    }

    public Task<bool> ExistsAsync(Guid userId, Guid specialistProfileId, CancellationToken cancellationToken) =>
        _db.SavedSpecialists.AnyAsync(
            s => s.UserId == userId && s.SpecialistProfileId == specialistProfileId, cancellationToken);

    public Task<SavedSpecialistEntity?> FindForUpdateAsync(
        Guid userId, Guid specialistProfileId, CancellationToken cancellationToken) =>
        _db.SavedSpecialists.SingleOrDefaultAsync(
            s => s.UserId == userId && s.SpecialistProfileId == specialistProfileId, cancellationToken);

    public void Add(SavedSpecialistEntity saved) => _db.SavedSpecialists.Add(saved);

    public void Remove(SavedSpecialistEntity saved) => _db.SavedSpecialists.Remove(saved);
}
