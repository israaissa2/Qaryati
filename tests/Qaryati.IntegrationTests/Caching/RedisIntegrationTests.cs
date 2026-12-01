using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Options;
using Xunit;

namespace Qaryati.IntegrationTests.Caching;

public sealed class RedisIntegrationTests
{
    [Fact]
    public async Task Redis_ValueIsSharedBetweenIndependentClients()
    {
        using var writer = CreateCache();
        using var reader = CreateCache();

        var key = $"integration-test:{Guid.NewGuid():N}";

        try
        {
            await writer.SetStringAsync(
                key,
                "Qaryati cache integration test",
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow =
                        TimeSpan.FromMinutes(5)
                });

            var result = await reader.GetStringAsync(key);

            Assert.Equal(
                "Qaryati cache integration test",
                result);

            await writer.RemoveAsync(key);

            Assert.Null(
                await reader.GetStringAsync(key));
        }
        finally
        {
            await writer.RemoveAsync(key);
        }
    }

    [Fact]
    public async Task GeocodingEndpoint_ReturnsCachedRedisResult()
    {
        using var cache = CreateCache();

        using var client = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:8080"),
            Timeout = TimeSpan.FromSeconds(30)
        };

        var email = RequiredEnvironment(
            "QARYATI_TEST_ADMIN_EMAIL");

        var password = RequiredEnvironment(
            "QARYATI_TEST_ADMIN_PASSWORD");

        using var loginResponse =
            await client.PostAsJsonAsync(
                "/api/v1/auth/login",
                new { email, password });

        Assert.Equal(
            HttpStatusCode.OK,
            loginResponse.StatusCode);

        var login = await loginResponse.Content
            .ReadFromJsonAsync<JsonElement>();

        var token = login
            .GetProperty("accessToken")
            .GetString();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", token);

        var query = $"Integration cache {Guid.NewGuid():N}";

        var hash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(
                    query.Trim().ToUpperInvariant())));

        var key = $"geocoding:openmeteo:v1:{hash}";

        var cachedResults = new[]
        {
            new
            {
                Name = "Redis Integration Test Location",
                Latitude = 32.221m,
                Longitude = 35.254m,
                Country = "Palestine",
                AdministrativeArea = "Test Area",
                Provider = "IntegrationTest",
                Attribution = "Synthetic test data"
            }
        };

        try
        {
            await cache.SetStringAsync(
                key,
                JsonSerializer.Serialize(cachedResults),
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow =
                        TimeSpan.FromMinutes(5)
                });

            using var response = await client.GetAsync(
                "/api/v1/geocoding/search?query=" +
                Uri.EscapeDataString(query));

            Assert.Equal(
                HttpStatusCode.OK,
                response.StatusCode);

            var results = await response.Content
                .ReadFromJsonAsync<JsonElement>();

            var result = Assert.Single(
                results.EnumerateArray());

            Assert.Equal(
                "Redis Integration Test Location",
                result.GetProperty("name").GetString());

            Assert.Equal(
                "IntegrationTest",
                result.GetProperty("provider").GetString());

            Assert.Equal(
                32.221m,
                result.GetProperty("latitude").GetDecimal());
        }
        finally
        {
            await cache.RemoveAsync(key);
        }
    }

    private static RedisCache CreateCache()
    {
        return new RedisCache(
            Options.Create(new RedisCacheOptions
            {
                Configuration = RequiredEnvironment(
                    "QARYATI_TEST_REDIS_CONNECTION"),

                InstanceName = "qaryati:"
            }));
    }

    private static string RequiredEnvironment(string name)
    {
        return Environment.GetEnvironmentVariable(name)
            ?? throw new InvalidOperationException(
                $"Missing test configuration: {name}");
    }
}
