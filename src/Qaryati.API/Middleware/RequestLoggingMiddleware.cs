using System.Diagnostics;

namespace Qaryati.API.Middleware;

public sealed class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        using var scope = _logger.BeginScope(
            new Dictionary<string, object>
            {
                ["TraceId"] = context.TraceIdentifier
            });

        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Request-Id"] =
                context.TraceIdentifier;

            return Task.CompletedTask;
        });

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            _logger.LogInformation(
                "HTTP {Method} {Endpoint} responded {StatusCode} " +
                "in {ElapsedMs} ms. TraceId: {TraceId}",
                context.Request.Method,
                context.GetEndpoint()?.DisplayName ?? "Unmatched",
                context.Response.StatusCode,
                stopwatch.Elapsed.TotalMilliseconds,
                context.TraceIdentifier);
        }
    }
}
