using WorkHarbor.Files.Application;
using WorkHarbor.SharedKernel.Persistence;

namespace WorkHarbor.Files.Infrastructure.Persistence;

public sealed class FilesUnitOfWork : IFilesUnitOfWork
{
    private readonly FilesModuleDbContext _db;

    public FilesUnitOfWork(FilesModuleDbContext db)
    {
        _db = db;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        _db.SaveChangesTranslatingConflictsAsync(cancellationToken);
}
