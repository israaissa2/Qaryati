using System.Diagnostics;

namespace Qaryati.Infrastructure.Geocoding;

public sealed class GeocodingRequestGate
{
    private readonly SemaphoreSlim _gate = new(1, 1);

    private long? _lastRequest;

    public async Task<T> ExecuteAsync<T>(
        Func<Task<T>> action,
        CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            if (_lastRequest.HasValue)
            {
                var elapsed = Stopwatch.GetElapsedTime(
                    _lastRequest.Value);

                var delay = TimeSpan.FromSeconds(1) - elapsed;

                if (delay > TimeSpan.Zero)
                {
                    await Task.Delay(
                        delay, cancellationToken);
                }
            }

            _lastRequest = Stopwatch.GetTimestamp();

            return await action();
        }
        finally
        {
            _gate.Release();
        }
    }
}
