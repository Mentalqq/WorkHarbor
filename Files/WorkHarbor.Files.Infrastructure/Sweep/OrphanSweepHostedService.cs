using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WorkHarbor.Files.Application.Photos;
using WorkHarbor.SharedKernel.Persistence;

namespace WorkHarbor.Files.Infrastructure.Sweep;

public sealed partial class OrphanSweepHostedService : PeriodicSweepHostedService
{
    private readonly FilesOptions _options;
    private readonly ILogger<OrphanSweepHostedService> _logger;

    public OrphanSweepHostedService(
        IServiceScopeFactory scopeFactory, FilesOptions options, ILogger<OrphanSweepHostedService> logger)
        : base(scopeFactory, logger)
    {
        _options = options;
        _logger = logger;
    }

    protected override TimeSpan Interval => _options.SweepInterval;

    protected override async Task SweepAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        var removed = await services.GetRequiredService<OrphanSweeper>().SweepAsync(cancellationToken);
        if (removed > 0)
            LogSwept(_logger, removed);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Swept {Count} unattached photos")]
    private static partial void LogSwept(ILogger logger, int count);
}
