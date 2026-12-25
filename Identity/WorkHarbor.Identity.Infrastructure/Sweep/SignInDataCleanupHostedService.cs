using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.SharedKernel.Persistence;

namespace WorkHarbor.Identity.Infrastructure.Sweep;

public sealed partial class SignInDataCleanupHostedService : PeriodicSweepHostedService
{
    private readonly ILogger<SignInDataCleanupHostedService> _logger;

    public SignInDataCleanupHostedService(
        IServiceScopeFactory scopeFactory, ILogger<SignInDataCleanupHostedService> logger)
        : base(scopeFactory, logger)
    {
        _logger = logger;
    }

    protected override TimeSpan Interval => TimeSpan.FromHours(1);

    protected override async Task SweepAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        var removed = await services.GetRequiredService<ExpiredSignInDataCleaner>().CleanAsync(cancellationToken);
        if (removed > 0)
            LogRemoved(_logger, removed);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Removed {Count} old codes and expired sessions")]
    private static partial void LogRemoved(ILogger logger, int count);
}
