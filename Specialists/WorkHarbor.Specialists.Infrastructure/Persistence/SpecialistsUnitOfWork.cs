using WorkHarbor.Specialists.Application;
using WorkHarbor.Specialists.Application.Photos;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Saved;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Infrastructure.Persistence.Configurations;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.Specialists.Infrastructure.Persistence;

public sealed class SpecialistsUnitOfWork : ISpecialistsUnitOfWork
{
    private readonly SpecialistsModuleDbContext _db;

    public SpecialistsUnitOfWork(SpecialistsModuleDbContext db)
    {
        _db = db;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        _db.SaveChangesTranslatingConflictsAsync(
            cancellationToken,
            (SpecialistProfileEntityConfiguration.UniqueUserIndexName, ex => new ProfileAlreadyExistsException(ex)),
            (SpecialistPhotoEntityConfiguration.UniqueFileIndexName, ex => new PhotoAlreadyAttachedException(ex)),
            (SpecialistServiceEntityConfiguration.UniqueServiceIndexName, ex => new ServiceAlreadyAddedException(ex)),
            (SpecialistTradeEntityConfiguration.UniqueTradeIndexName, ex => new ConcurrencyConflictException(ex)),
            (SpecialistPaymentMethodEntityConfiguration.UniqueMethodIndexName, ex => new ConcurrencyConflictException(ex)),
            (SavedSpecialistEntityConfiguration.UniquePairIndexName, ex => new SpecialistAlreadySavedException(ex)));
}
