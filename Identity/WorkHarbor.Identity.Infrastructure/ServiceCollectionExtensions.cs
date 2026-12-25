using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.Identity.Application;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Application.Otp;
using WorkHarbor.Identity.Application.Users;
using WorkHarbor.Identity.Contracts;
using WorkHarbor.Identity.Infrastructure.Auth;
using WorkHarbor.Identity.Infrastructure.Auth.LocalTest;
using WorkHarbor.Identity.Infrastructure.Persistence;
using WorkHarbor.Identity.Infrastructure.Persistence.Repositories;
using WorkHarbor.Identity.Infrastructure.Startup;

namespace WorkHarbor.Identity.Infrastructure;

public static class ServiceCollectionExtensions
{
    public const string ConnectionStringName = "Identity";

    public static IServiceCollection AddIdentityInfrastructure(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddDbContext<IdentityModuleDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString(ConnectionStringName)
                ?? throw new InvalidOperationException($"Missing connection string '{ConnectionStringName}'.");

            options.UseModuleNpgsql<IdentityModuleDbContext>(connectionString, IdentityModuleDbContext.Schema);
        });
        services.AddHealthChecks().AddDbContextCheck<IdentityModuleDbContext>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAuthCredentialRepository, AuthCredentialRepository>();
        services.AddScoped<IRefreshSessionRepository, RefreshSessionRepository>();
        services.AddScoped<IOtpCodeRepository, OtpCodeRepository>();
        services.AddScoped<IIdentityUnitOfWork, IdentityUnitOfWork>();
        services.AddScoped<IAccountLookup, AccountLookupService>();
        services.AddSingleton<IAccessTokenIssuer, JwtAccessTokenIssuer>();

        services.AddSingleton<RandomOtpCodeGenerator>();
        if (environment.IsDevelopment())
        {
            services.AddSingleton<IOtpCodeGenerator>(sp => new LocalTestOtpCodeGenerator(
                sp.GetRequiredService<IConfiguration>(), sp.GetRequiredService<RandomOtpCodeGenerator>()));
            services.AddSingleton<IPhoneOtpSender, LocalTestPhoneOtpSender>();
            services.AddSingleton<IExternalIdentityValidator, LocalTestExternalIdentityValidator>();
        }
        else
        {
            services.AddSingleton<IOtpCodeGenerator>(sp => sp.GetRequiredService<RandomOtpCodeGenerator>());
        }

        // Hosted services start in registration order: guard first, then migration.
        services.AddHostedService<RealProvidersGuardHostedService>();
        services.AddHostedService<DatabaseMigrationHostedService>();

        return services;
    }
}
