using WorkHarbor.Messages.Application;
using WorkHarbor.Messages.Infrastructure.Persistence.Configurations;
using WorkHarbor.SharedKernel.Exceptions;
using WorkHarbor.SharedKernel.Persistence;

namespace WorkHarbor.Messages.Infrastructure.Persistence;

public sealed class MessagesUnitOfWork : IMessagesUnitOfWork
{
    private readonly MessagesModuleDbContext _db;

    public MessagesUnitOfWork(MessagesModuleDbContext db)
    {
        _db = db;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        _db.SaveChangesTranslatingConflictsAsync(
            cancellationToken,
            (MessageEntityConfiguration.UniqueSequenceIndexName, ex => new ConcurrencyConflictException(ex)),
            (MessageEntityConfiguration.UniqueClientMessageIndexName, ex => new ConcurrencyConflictException(ex)));

    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> work, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        await work(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
