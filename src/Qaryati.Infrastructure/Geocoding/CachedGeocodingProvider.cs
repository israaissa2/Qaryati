using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Qaryati.Application.DTOs;
using Qaryati.Application.Interfaces;

namespace Qaryati.Infrastructure.Geocoding;

public sealed class CachedGeocodingProvider
    : IGeocodingProvider
{
    private readonly IGeocodingProvider _inner;
    private readonly IDistributedCache _cache;
    private readonly ILogger<CachedGeocodingProvider> _logger;

    public CachedGeocodingProvider(
        IGeocodingProvider inner,
        IDistributedCache cache,
        ILogger<CachedGeocodingProvider> logger)
    {
        _inner = inner;
        _cache = cache;
        _logger = logger;
    }

    public async Task<IReadOnlyList<GeocodingResultDto>> SearchAsync(
        string query,
        CancellationToken cancellationToken = default)
    {
        var normalized = query.Trim();

        var hash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(
                    normalized.ToUpperInvariant())));

        var key = $"geocoding:openmeteo:v1:{hash}";

        try
        {
            var cached = await _cache.GetStringAsync(
                    key, cancellationToken)
                .WaitAsync(
                    TimeSpan.FromSeconds(1),
                    cancellationToken);

            if (cached is not null)
            {
                var results = JsonSerializer.Deserialize<
                    List<GeocodingResultDto>>(cached);

                if (results is not null)
                {
                    _logger.LogDebug("Geocoding cache hit.");

                    return results;
                }
            }
        }
        catch (Exception exception)
            when (exception is not OperationCanceledException)
        {
            _logger.LogWarning(
                "Geocoding cache read unavailable: {ErrorType}",
                exception.GetType().Name);
        }

        _logger.LogDebug("Geocoding cache miss.");

        var locations = await _inner.SearchAsync(
            normalized, cancellationToken);

        try
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow =
                    locations.Count == 0
                        ? TimeSpan.FromMinutes(5)
                        : TimeSpan.FromHours(24)
            };

            await _cache.SetStringAsync(
                    key,
                    JsonSerializer.Serialize(locations),
                    options,
                    cancellationToken)
                .WaitAsync(
                    TimeSpan.FromSeconds(1),
                    cancellationToken);
        }
        catch (Exception exception)
            when (exception is not OperationCanceledException)
        {
            _logger.LogWarning(
                "Geocoding cache write unavailable: {ErrorType}",
                exception.GetType().Name);
        }

        return locations;
    }
}
