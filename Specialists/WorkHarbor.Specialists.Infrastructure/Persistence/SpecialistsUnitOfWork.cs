using Microsoft.EntityFrameworkCore;
using WorkHarbor.Specialists.Application;
using WorkHarbor.Specialists.Application.Photos;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Infrastructure.Persistence.Configurations;
using WorkHarbor.SharedKernel.Persistence;

namespace WorkHarbor.Specialists.Infrastructure.Persistence;

public sealed class SpecialistsUnitOfWork : ISpecialistsUnitOfWork
{
    private readonly SpecialistsModuleDbContext _db;

    public SpecialistsUnitOfWork(SpecialistsModuleDbContext db)
    {
        _db = db;
    }

    // The tracker is cleared on failure: a rejected Added entity would make any later save in this scope throw again.
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _db.ChangeTracker.Clear();
            throw new ConcurrencyConflictException(ex);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolationOn(SpecialistProfileEntityConfiguration.UniqueUserIndexName))
        {
            _db.ChangeTracker.Clear();
            throw new ProfileAlreadyExistsException(ex);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolationOn(SpecialistPhotoEntityConfiguration.UniqueFileIndexName))
        {
            _db.ChangeTracker.Clear();
            throw new PhotoAlreadyAttachedException(ex);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolationOn(SpecialistServiceEntityConfiguration.UniqueServiceIndexName))
        {
            _db.ChangeTracker.Clear();
            throw new ServiceAlreadyAddedException(ex);
        }
        catch (DbUpdateException ex) when (
            ex.IsUniqueViolationOn(SpecialistTradeEntityConfiguration.UniqueTradeIndexName)
            || ex.IsUniqueViolationOn(SpecialistPaymentMethodEntityConfiguration.UniqueMethodIndexName))
        {
            _db.ChangeTracker.Clear();
            throw new ConcurrencyConflictException(ex);
        }
    }
}
