using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.OutputCaching;

namespace Qaryati.API.Caching;

public sealed class VillageCacheInvalidationFilter
    : IAsyncActionFilter
{
    public const string CacheTag = "village-search";

    private readonly IOutputCacheStore _cache;

    public VillageCacheInvalidationFilter(
        IOutputCacheStore cache)
    {
        _cache = cache;
    }

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        var request = context.HttpContext.Request;

        var invalidatesSearch =
            request.Path.StartsWithSegments(
                "/api/v1/villages") &&
            (
                HttpMethods.IsPost(request.Method) ||
                HttpMethods.IsPut(request.Method) ||
                HttpMethods.IsPatch(request.Method) ||
                HttpMethods.IsDelete(request.Method)
            );

        var executed = await next();

        if (invalidatesSearch &&
            executed.Exception is null &&
            !executed.Canceled &&
            executed.Result is IStatusCodeActionResult result &&
            result.StatusCode is >= 200 and < 300)
        {
            await _cache.EvictByTagAsync(
                CacheTag,
                CancellationToken.None);
        }
    }
}
