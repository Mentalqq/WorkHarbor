using Microsoft.Extensions.DependencyInjection;
using WorkHarbor.Messages.Application.Conversations;

namespace WorkHarbor.Messages.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMessagesApplication(this IServiceCollection services)
    {
        services.AddScoped<BookingAccess>();
        services.AddScoped<MessageSendingService>();
        services.AddScoped<ReadMarkService>();
        services.AddScoped<ConversationQueryService>();

        return services;
    }
}
