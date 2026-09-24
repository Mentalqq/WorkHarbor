using Microsoft.Extensions.Options;

namespace WorkHarbor.Locations.Infrastructure.Geocoding;

// Singleton: the gap must hold across every request in the process, not per HttpClient instance.
public sealed class GeocodingThrottle
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly TimeSpan _minInterval;
    private readonly TimeProvider _timeProvider;
    private long? _lastRequestTimestamp;

    public GeocodingThrottle(IOptions<GeocodingOptions> options, TimeProvider timeProvider)
    {
        _minInterval = TimeSpan.FromMilliseconds(options.Value.MinIntervalMs);
        _timeProvider = timeProvider;
    }

    public async Task WaitTurnAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (_lastRequestTimestamp is { } last)
            {
                var remaining = _minInterval - _timeProvider.GetElapsedTime(last);
                if (remaining > TimeSpan.Zero)
                    await Task.Delay(remaining, _timeProvider, cancellationToken);
            }

            _lastRequestTimestamp = _timeProvider.GetTimestamp();
        }
        finally
        {
            _gate.Release();
        }
    }
}
