using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Qaryati.Application.Interfaces;

namespace Qaryati.Infrastructure.Geocoding;

public static class GeocodingRegistration
{
    public static IServiceCollection AddQaryatiGeocoding(
        this IServiceCollection services,
        string? redisConnection,
        string? providerBaseUrl)
    {
        if (string.IsNullOrWhiteSpace(redisConnection))
        {
            services.AddDistributedMemoryCache();
        }
        else
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnection;
                options.InstanceName = "qaryati:";
            });
        }

        services.AddSingleton<GeocodingRequestGate>();

        services.AddHttpClient<OpenMeteoGeocodingProvider>(
            client =>
            {
                client.BaseAddress = new Uri(
                    (providerBaseUrl ??
                    "https://geocoding-api.open-meteo.com")
                    .TrimEnd('/') + "/");

                client.Timeout = TimeSpan.FromSeconds(4);

                client.DefaultRequestHeaders.UserAgent
                    .ParseAdd("Qaryati/1.0");
            });

        services.AddScoped<IGeocodingProvider>(
            provider => new CachedGeocodingProvider(
                provider.GetRequiredService<
                    OpenMeteoGeocodingProvider>(),

                provider.GetRequiredService<
                    IDistributedCache>(),

                provider.GetRequiredService<
                    ILogger<CachedGeocodingProvider>>()));

        return services;
    }
}
