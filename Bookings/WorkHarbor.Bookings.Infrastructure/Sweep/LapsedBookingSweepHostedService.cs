using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WorkHarbor.Bookings.Application.Bookings;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Bookings.Infrastructure.Sweep;

// Only stores the statuses: every read already applies BookingRules.EffectiveStatus.
public sealed partial class LapsedBookingSweepHostedService : PeriodicSweepHostedService
{
    private readonly IClock _clock;
    private readonly ILogger<LapsedBookingSweepHostedService> _logger;

    public LapsedBookingSweepHostedService(
        IServiceScopeFactory scopeFactory, IClock clock, ILogger<LapsedBookingSweepHostedService> logger)
        : base(scopeFactory, logger)
    {
        _clock = clock;
        _logger = logger;
    }

    protected override TimeSpan Interval => TimeSpan.FromMinutes(2);

    protected override async Task SweepAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        var bookings = services.GetRequiredService<IBookingRepository>();
        var now = _clock.UtcNow;

        var expired = await bookings.ExpireAllOverdueHoldsAsync(now, cancellationToken);
        var notStarted = await bookings.MarkAllNotStartedAsync(now, cancellationToken);
        if (expired + notStarted > 0)
            LogSwept(_logger, expired, notStarted);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Expired {Expired} overdue holds, marked {NotStarted} bookings not started")]
    private static partial void LogSwept(ILogger logger, int expired, int notStarted);
}
