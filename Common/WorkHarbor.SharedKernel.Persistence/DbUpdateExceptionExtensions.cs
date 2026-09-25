using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace WorkHarbor.SharedKernel.Persistence;

public static class DbUpdateExceptionExtensions
{
    // Postgres reports the violated unique index by name in ConstraintName.
    public static bool IsUniqueViolationOn(this DbUpdateException exception, string indexName) =>
        exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } postgres
        && postgres.ConstraintName == indexName;
}
