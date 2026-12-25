using Microsoft.Extensions.Options;
using WorkHarbor.Locations.Application.Geocoding;
using WorkHarbor.Locations.Infrastructure.Geocoding;

namespace WorkHarbor.Locations.Infrastructure.Tests.Geocoding;

public class GeocodingThrottleTests
{
    private const int MaxQueueLength = 2;

    private readonly ManualTimeProvider _time = new();

    // The first call of a fresh throttle passes at once; every later one has to wait for the gap.
    private async Task<GeocodingThrottle> CreateBusyThrottleAsync()
    {
        var options = Options.Create(new GeocodingOptions
        {
            BaseUrl = "https://nominatim.test",
            UserAgent = "WorkHarbor/test",
            MinIntervalMs = 1000,
            MaxQueueLength = MaxQueueLength,
        });
        var throttle = new GeocodingThrottle(options, _time);
        await throttle.WaitTurnAsync(CancellationToken.None);

        return throttle;
    }

    [Fact]
    public async Task WaitTurnAsync_QueueFull_FailsAtOnce()
    {
        var throttle = await CreateBusyThrottleAsync();
        _ = throttle.WaitTurnAsync(CancellationToken.None);
        _ = throttle.WaitTurnAsync(CancellationToken.None);

        var rejected = throttle.WaitTurnAsync(CancellationToken.None);

        Assert.True(rejected.IsCompleted);
        await Assert.ThrowsAsync<GeocoderUnavailableException>(() => rejected);
    }

    [Fact]
    public async Task WaitTurnAsync_ConcurrentCallers_AdmitsExactlyTheBound()
    {
        var throttle = await CreateBusyThrottleAsync();
        using var cts = new CancellationTokenSource();
        var calls = new Task[50];

        Parallel.For(0, calls.Length, i => calls[i] = throttle.WaitTurnAsync(cts.Token));

        Assert.Equal(calls.Length - MaxQueueLength, calls.Count(call => call.IsFaulted));
        Assert.Equal(MaxQueueLength, calls.Count(call => !call.IsCompleted));
        await cts.CancelAsync();
    }

    [Fact]
    public async Task WaitTurnAsync_QueuedCallerCancelled_FreesItsPlace()
    {
        var throttle = await CreateBusyThrottleAsync();
        using var cts = new CancellationTokenSource();
        _ = throttle.WaitTurnAsync(CancellationToken.None);
        var cancelled = throttle.WaitTurnAsync(cts.Token);

        await cts.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => cancelled);
        var admitted = throttle.WaitTurnAsync(CancellationToken.None);
        var rejected = throttle.WaitTurnAsync(CancellationToken.None);

        Assert.False(admitted.IsCompleted);
        await Assert.ThrowsAsync<GeocoderUnavailableException>(() => rejected);
    }

    [Fact]
    public async Task WaitTurnAsync_DelayingCallerCancelled_FreesItsPlace()
    {
        var throttle = await CreateBusyThrottleAsync();
        using var cts = new CancellationTokenSource();
        var cancelled = throttle.WaitTurnAsync(cts.Token);
        _ = throttle.WaitTurnAsync(CancellationToken.None);

        await cts.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => cancelled);
        var admitted = throttle.WaitTurnAsync(CancellationToken.None);

        Assert.False(admitted.IsCompleted);
    }

    [Fact]
    public async Task WaitTurnAsync_CallersWithinTheBound_AllGoThroughInTurn()
    {
        var throttle = await CreateBusyThrottleAsync();
        var first = throttle.WaitTurnAsync(CancellationToken.None);
        var second = throttle.WaitTurnAsync(CancellationToken.None);

        await _time.ElapseNextDelayAsync();
        await first;
        Assert.False(second.IsCompleted);
        await _time.ElapseNextDelayAsync();
        await second;
        var later = throttle.WaitTurnAsync(CancellationToken.None);
        await _time.ElapseNextDelayAsync();

        await later;
    }
}
