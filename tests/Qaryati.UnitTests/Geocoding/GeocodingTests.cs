using Microsoft.Extensions.Caching.Memory;
using System.Net;
using System.Text;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Qaryati.Application.DTOs;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Interfaces;
using Qaryati.Infrastructure.Geocoding;
using Xunit;

namespace Qaryati.UnitTests.Geocoding;

public sealed class GeocodingTests
{
    private const string ValidResponse = """
    {
        "results": [
            {
                "name": "Nablus",
                "latitude": 32.221,
                "longitude": 35.254,
                "country": "Palestine",
                "admin1": "Nablus"
            }
        ]
    }
    """;

    [Fact]
    public async Task Provider_ValidResponse_MapsLocation()
    {
        var handler = new FakeHttpHandler(
            () => Response(
                HttpStatusCode.OK, ValidResponse));

        using var client = CreateClient(handler);

        var provider = new OpenMeteoGeocodingProvider(
            client,
            new GeocodingRequestGate());

        var results = await provider.SearchAsync("Nablus");

        var result = Assert.Single(results);

        Assert.Equal("Nablus", result.Name);
        Assert.Equal(32.221m, result.Latitude);
        Assert.Equal(35.254m, result.Longitude);
        Assert.Equal("Open-Meteo", result.Provider);
        Assert.Equal(1, handler.CallCount);
    }

    [Fact]
    public async Task Provider_EmptyResponse_ReturnsEmptyList()
    {
        var handler = new FakeHttpHandler(
            () => Response(HttpStatusCode.OK, "{}"));

        using var client = CreateClient(handler);

        var provider = new OpenMeteoGeocodingProvider(
            client,
            new GeocodingRequestGate());

        var results = await provider.SearchAsync(
            "Unknown village");

        Assert.Empty(results);
    }

    [Fact]
    public async Task Provider_TemporaryFailure_RetriesOnce()
    {
        var handler = new FakeHttpHandler(
            () => Response(
                HttpStatusCode.ServiceUnavailable, "{}"),

            () => Response(
                HttpStatusCode.OK, ValidResponse));

        using var client = CreateClient(handler);

        var provider = new OpenMeteoGeocodingProvider(
            client,
            new GeocodingRequestGate());

        var results = await provider.SearchAsync("Nablus");

        Assert.Single(results);
        Assert.Equal(2, handler.CallCount);
    }

    [Fact]
    public async Task Provider_PersistentFailure_ThrowsUnavailable()
    {
        var handler = new FakeHttpHandler(
            () => Response(
                HttpStatusCode.ServiceUnavailable, "{}"),

            () => Response(
                HttpStatusCode.ServiceUnavailable, "{}"));

        using var client = CreateClient(handler);

        var provider = new OpenMeteoGeocodingProvider(
            client,
            new GeocodingRequestGate());

        await Assert.ThrowsAsync<GeocodingUnavailableException>(
            () => provider.SearchAsync("Nablus"));

        Assert.Equal(2, handler.CallCount);
    }

    [Fact]
    public async Task Provider_RateLimited_DoesNotRetry()
    {
        var handler = new FakeHttpHandler(
            () => Response(
                HttpStatusCode.TooManyRequests, "{}"));

        using var client = CreateClient(handler);

        var provider = new OpenMeteoGeocodingProvider(
            client,
            new GeocodingRequestGate());

        await Assert.ThrowsAsync<GeocodingUnavailableException>(
            () => provider.SearchAsync("Nablus"));

        Assert.Equal(1, handler.CallCount);
    }

    [Fact]
    public async Task Provider_InvalidJson_ThrowsUnavailable()
    {
        var handler = new FakeHttpHandler(
            () => Response(
                HttpStatusCode.OK, "invalid json"));

        using var client = CreateClient(handler);

        var provider = new OpenMeteoGeocodingProvider(
            client,
            new GeocodingRequestGate());

        await Assert.ThrowsAsync<GeocodingUnavailableException>(
            () => provider.SearchAsync("Nablus"));
    }

    [Fact]
    public async Task Cache_RepeatedQuery_CallsProviderOnce()
    {
        var inner = new FakeProvider();

        var cache = new MemoryDistributedCache(
            Options.Create(
                new MemoryDistributedCacheOptions()));

        var provider = new CachedGeocodingProvider(
            inner,
            cache,
            NullLogger<CachedGeocodingProvider>.Instance);

        var first = await provider.SearchAsync("Nablus");

        var second = await provider.SearchAsync(" nablus ");

        Assert.Single(first);
        Assert.Single(second);
        Assert.Equal(1, inner.CallCount);
    }

    [Fact]
    public async Task Cache_DifferentQueries_CallProviderSeparately()
    {
        var inner = new FakeProvider();

        var cache = new MemoryDistributedCache(
            Options.Create(
                new MemoryDistributedCacheOptions()));

        var provider = new CachedGeocodingProvider(
            inner,
            cache,
            NullLogger<CachedGeocodingProvider>.Instance);

        await provider.SearchAsync("Nablus");

        await provider.SearchAsync("Qalqilya");

        Assert.Equal(2, inner.CallCount);
    }

    [Fact]
    public async Task Cache_FailedProviderResponse_IsNotCached()
    {
        var inner = new FakeProvider
        {
            ShouldFail = true
        };

        var cache = new MemoryDistributedCache(
            Options.Create(
                new MemoryDistributedCacheOptions()));

        var provider = new CachedGeocodingProvider(
            inner,
            cache,
            NullLogger<CachedGeocodingProvider>.Instance);

        await Assert.ThrowsAsync<GeocodingUnavailableException>(
            () => provider.SearchAsync("Nablus"));

        inner.ShouldFail = false;

        var result = await provider.SearchAsync("Nablus");

        Assert.Single(result);
        Assert.Equal(2, inner.CallCount);
    }

    private static HttpClient CreateClient(
        HttpMessageHandler handler)
    {
        return new HttpClient(handler)
        {
            BaseAddress = new Uri(
                "https://example.test/"),

            Timeout = TimeSpan.FromSeconds(4)
        };
    }

    private static HttpResponseMessage Response(
        HttpStatusCode statusCode,
        string content)
    {
        return new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(
                content,
                Encoding.UTF8,
                "application/json")
        };
    }

    private sealed class FakeHttpHandler
        : HttpMessageHandler
    {
        private readonly Queue<Func<HttpResponseMessage>>
            _responses;

        public int CallCount { get; private set; }

        public FakeHttpHandler(
            params Func<HttpResponseMessage>[] responses)
        {
            _responses = new Queue<Func<HttpResponseMessage>>(
                responses);
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            CallCount++;

            return Task.FromResult(
                _responses.Dequeue().Invoke());
        }
    }

    private sealed class FakeProvider : IGeocodingProvider
    {
        public int CallCount { get; private set; }

        public bool ShouldFail { get; set; }

        public Task<IReadOnlyList<GeocodingResultDto>> SearchAsync(
            string query,
            CancellationToken cancellationToken = default)
        {
            CallCount++;

            if (ShouldFail)
            {
                throw new GeocodingUnavailableException();
            }

            IReadOnlyList<GeocodingResultDto> results =
                new List<GeocodingResultDto>
                {
                    new(
                        query,
                        32.221m,
                        35.254m,
                        "Palestine",
                        null,
                        "Fake",
                        "Test data")
                };

            return Task.FromResult(results);
        }
    }
}

