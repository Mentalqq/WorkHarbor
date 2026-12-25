using Microsoft.EntityFrameworkCore;
using Npgsql;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.SharedKernel.Persistence.Tests;

public class DbContextSaveExtensionsTests
{
    private const string Index = "ux_things_name";

    [Fact]
    public async Task SaveChangesTranslatingConflicts_ConcurrencyFailure_ThrowsConcurrencyConflict()
    {
        var failure = new DbUpdateConcurrencyException();
        await using var db = new FailingDbContext(failure);

        var thrown = await Assert.ThrowsAsync<ConcurrencyConflictException>(
            () => db.SaveChangesTranslatingConflictsAsync(CancellationToken.None));

        Assert.Same(failure, thrown.InnerException);
    }

    [Fact]
    public async Task SaveChangesTranslatingConflicts_MappedUniqueIndex_ThrowsTheMappedException()
    {
        await using var db = new FailingDbContext(UniqueViolation(Index));
        var expected = new InvalidOperationException();

        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(
            () => db.SaveChangesTranslatingConflictsAsync(CancellationToken.None, (Index, _ => expected)));

        Assert.Same(expected, thrown);
    }

    [Fact]
    public async Task SaveChangesTranslatingConflicts_UnmappedUniqueIndex_RethrowsTheOriginal()
    {
        var failure = UniqueViolation("ux_other");
        await using var db = new FailingDbContext(failure);

        var thrown = await Assert.ThrowsAsync<DbUpdateException>(
            () => db.SaveChangesTranslatingConflictsAsync(
                CancellationToken.None, (Index, _ => new InvalidOperationException())));

        Assert.Same(failure, thrown);
    }

    private static DbUpdateException UniqueViolation(string indexName) =>
        new("save failed", new PostgresException(
            "duplicate key", "ERROR", "ERROR", PostgresErrorCodes.UniqueViolation, constraintName: indexName));

    // The provider is configured only so the change tracker can be built; nothing connects.
    private sealed class FailingDbContext(Exception failure)
        : DbContext(new DbContextOptionsBuilder().UseNpgsql("Host=unused").Options)
    {
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            Task.FromException<int>(failure);
    }
}
