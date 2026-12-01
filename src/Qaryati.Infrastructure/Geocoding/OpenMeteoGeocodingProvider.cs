using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Qaryati.Application.DTOs;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Interfaces;

namespace Qaryati.Infrastructure.Geocoding;

public sealed class OpenMeteoGeocodingProvider
    : IGeocodingProvider
{
    private readonly HttpClient _client;
    private readonly GeocodingRequestGate _gate;

    public OpenMeteoGeocodingProvider(
        HttpClient client,
        GeocodingRequestGate gate)
    {
        _client = client;
        _gate = gate;
    }

    public async Task<IReadOnlyList<GeocodingResultDto>> SearchAsync(
        string query,
        CancellationToken cancellationToken = default)
    {
        using var budget =
            CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken);

        budget.CancelAfter(TimeSpan.FromSeconds(12));

        try
        {
            for (var attempt = 0; attempt < 2; attempt++)
            {
                try
                {
                    return await _gate.ExecuteAsync(
                        () => FetchAsync(query, budget.Token),
                        budget.Token);
                }
                catch (HttpRequestException exception)
                    when (attempt == 0 &&
                          (exception.StatusCode is null ||
                           (int)exception.StatusCode.Value >= 500))
                {
                    await Task.Delay(
                        TimeSpan.FromMilliseconds(500),
                        budget.Token);
                }
                catch (OperationCanceledException)
                    when (attempt == 0 &&
                          !budget.IsCancellationRequested)
                {
                    await Task.Delay(
                        TimeSpan.FromMilliseconds(500),
                        budget.Token);
                }
            }
        }
        catch (HttpRequestException)
        {
            throw new GeocodingUnavailableException();
        }
        catch (JsonException)
        {
            throw new GeocodingUnavailableException();
        }
        catch (OperationCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            throw new GeocodingUnavailableException();
        }

        throw new GeocodingUnavailableException();
    }

    private async Task<IReadOnlyList<GeocodingResultDto>> FetchAsync(
        string query,
        CancellationToken cancellationToken)
    {
        var url =
            "v1/search?name=" +
            Uri.EscapeDataString(query) +
            "&count=10&language=en&format=json";

        using var response = await _client.GetAsync(
            url, cancellationToken);

        // Do not retry provider rate-limit responses.
        if (response.StatusCode == HttpStatusCode.TooManyRequests)
        {
            throw new GeocodingUnavailableException();
        }

        response.EnsureSuccessStatusCode();

        var payload = await response.Content
            .ReadFromJsonAsync<GeocodingPayload>(
                cancellationToken: cancellationToken);

        if (payload is null)
        {
            throw new GeocodingUnavailableException();
        }

        return (payload.Results ?? new List<ExternalLocation>())
            .Where(x =>
                !string.IsNullOrWhiteSpace(x.Name) &&
                x.Latitude is >= -90 and <= 90 &&
                x.Longitude is >= -180 and <= 180)
            .Select(x => new GeocodingResultDto(
                x.Name!,
                x.Latitude!.Value,
                x.Longitude!.Value,
                x.Country,
                x.Admin1,
                "Open-Meteo",
                "Open-Meteo / GeoNames - https://open-meteo.com/"))
            .ToList();
    }

    private sealed class GeocodingPayload
    {
        public GeocodingPayload() { }

        [JsonPropertyName("results")]
        public List<ExternalLocation>? Results { get; set; }
    }

    private sealed class ExternalLocation
    {
        public ExternalLocation() { }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("latitude")]
        public decimal? Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public decimal? Longitude { get; set; }

        [JsonPropertyName("country")]
        public string? Country { get; set; }

        [JsonPropertyName("admin1")]
        public string? Admin1 { get; set; }
    }
}
