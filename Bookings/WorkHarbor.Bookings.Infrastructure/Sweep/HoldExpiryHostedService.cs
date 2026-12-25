using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WorkHarbor.Bookings.Application.Bookings;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Bookings.Infrastructure.Sweep;

// Only stores the status: every read already treats an overdue hold as expired.
public sealed class HoldExpiryHostedService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(2);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IClock _clock;
    private readonly ILogger<HoldExpiryHostedService> _logger;

    public HoldExpiryHostedService(
        IServiceScopeFactory scopeFactory, IClock clock, ILogger<HoldExpiryHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _clock = clock;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
                await SweepOnceAsync(stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }

    // An unhandled exception in a BackgroundService stops the host, so a failed sweep is only logged.
    private async Task SweepOnceAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var bookings = scope.ServiceProvider.GetRequiredService<IBookingRepository>();

            var expired = await bookings.ExpireAllOverdueHoldsAsync(_clock.UtcNow, cancellationToken);
            if (expired > 0)
                _logger.LogInformation("Expired {Count} overdue holds", expired);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Expiring overdue holds failed; retrying next interval");
        }
    }
}
