using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace WorkHarbor.SharedKernel.Persistence;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddModuleDbContext<TContext>(
        this IServiceCollection services, IConfiguration configuration, string connectionStringName, string schema)
        where TContext : DbContext
    {
        services.AddDbContext<TContext>(options =>
        {
            var connectionString = configuration.GetConnectionString(connectionStringName)
                ?? throw new InvalidOperationException($"Missing connection string '{connectionStringName}'.");

            options.UseModuleNpgsql<TContext>(connectionString, schema);
        });
        services.AddHealthChecks().AddDbContextCheck<TContext>();

        return services;
    }
}
