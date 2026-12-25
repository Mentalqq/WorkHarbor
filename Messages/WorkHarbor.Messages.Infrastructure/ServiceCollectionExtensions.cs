using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WorkHarbor.Messages.Application;
using WorkHarbor.Messages.Application.Conversations;
using WorkHarbor.Messages.Infrastructure.Persistence;
using WorkHarbor.Messages.Infrastructure.Persistence.Repositories;
using WorkHarbor.SharedKernel.Persistence;

namespace WorkHarbor.Messages.Infrastructure;

public static class ServiceCollectionExtensions
{
    public const string ConnectionStringName = "Messages";

    // The environment parameter mirrors the other modules' signature; the migration service reads it from the host itself.
    public static IServiceCollection AddMessagesInfrastructure(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddModuleDbContext<MessagesModuleDbContext>(
            configuration, ConnectionStringName, MessagesModuleDbContext.Schema);

        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IMessagesUnitOfWork, MessagesUnitOfWork>();

        services.AddHostedService<ModuleDatabaseMigrationHostedService<MessagesModuleDbContext>>();

        return services;
    }
}
