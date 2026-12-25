using Microsoft.Extensions.Options;
using WorkHarbor.Locations.Application.Geocoding;

namespace WorkHarbor.Locations.Infrastructure.Geocoding;

// Singleton: the gap must hold across every request in the process, not per HttpClient instance.
public sealed class GeocodingThrottle : IDisposable
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly TimeSpan _minInterval;
    private readonly TimeProvider _timeProvider;
    private readonly int _maxQueueLength;
    private int _waiting;
    private long? _lastRequestTimestamp;

    public GeocodingThrottle(IOptions<GeocodingOptions> options, TimeProvider timeProvider)
    {
        _minInterval = TimeSpan.FromMilliseconds(options.Value.MinIntervalMs);
        _maxQueueLength = options.Value.MaxQueueLength;
        _timeProvider = timeProvider;
    }

    public void Dispose() => _gate.Dispose();

    public async Task WaitTurnAsync(CancellationToken cancellationToken)
    {
        if (Interlocked.Increment(ref _waiting) > _maxQueueLength)
        {
            Interlocked.Decrement(ref _waiting);
            throw new GeocoderUnavailableException();
        }

        try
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
        finally
        {
            Interlocked.Decrement(ref _waiting);
        }
    }
}
