using Microsoft.AspNetCore.OutputCaching;

namespace Qaryati.API.Caching;

public static class OutputCacheRegistration
{
    public static IServiceCollection AddQaryatiOutputCache(
        this IServiceCollection services)
    {
        services.AddOutputCache(options =>
        {
            options.SizeLimit = 16 * 1024 * 1024;

            options.AddPolicy(
                "VillageSearch",
                policy => policy
                    .Expire(TimeSpan.FromSeconds(10))
                    .SetVaryByQuery("*")
                    .SetVaryByHeader("Accept")
                    .Tag(VillageCacheInvalidationFilter.CacheTag));
        });

        return services;
    }
}
