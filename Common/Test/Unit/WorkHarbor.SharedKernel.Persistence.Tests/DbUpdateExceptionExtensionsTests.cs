using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace WorkHarbor.SharedKernel.Persistence.Tests;

public class DbUpdateExceptionExtensionsTests
{
    private const string Index = "ux_things_name";

    [Fact]
    public void IsUniqueViolationOn_UniqueViolationOnThatIndex_ReturnsTrue() =>
        Assert.True(Wrap(Postgres(PostgresErrorCodes.UniqueViolation, Index)).IsUniqueViolationOn(Index));

    [Fact]
    public void IsUniqueViolationOn_UniqueViolationOnAnotherIndex_ReturnsFalse() =>
        Assert.False(Wrap(Postgres(PostgresErrorCodes.UniqueViolation, "ux_other")).IsUniqueViolationOn(Index));

    [Fact]
    public void IsUniqueViolationOn_OtherErrorOnThatConstraint_ReturnsFalse() =>
        Assert.False(Wrap(Postgres(PostgresErrorCodes.ForeignKeyViolation, Index)).IsUniqueViolationOn(Index));

    [Fact]
    public void IsUniqueViolationOn_NonPostgresInnerException_ReturnsFalse() =>
        Assert.False(Wrap(new InvalidOperationException()).IsUniqueViolationOn(Index));

    private static PostgresException Postgres(string sqlState, string constraintName) =>
        new("failure", "ERROR", "ERROR", sqlState, constraintName: constraintName);

    private static DbUpdateException Wrap(Exception inner) => new("save failed", inner);
}
