using Microsoft.EntityFrameworkCore;

namespace WorkHarbor.SharedKernel.Persistence;

public static class ModuleDbContextOptionsExtensions
{
    private const string HistoryTable = "__ef_migrations_history";

    // Design-time (dotnet ef via the host) resolves the context through the same registration, so migrations get the same names.
    public static DbContextOptionsBuilder UseModuleNpgsql<TContext>(
        this DbContextOptionsBuilder options, string connectionString, string schema)
        where TContext : DbContext =>
        options
            .UseNpgsql(connectionString, npgsql => npgsql
                .MigrationsAssembly(typeof(TContext).Assembly.FullName)
                .MigrationsHistoryTable(HistoryTable, schema))
            .UseSnakeCaseNamingConvention();
}
