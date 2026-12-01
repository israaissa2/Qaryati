using Microsoft.AspNetCore.Diagnostics;
using Qaryati.Application.Exceptions;
using Qaryati.Domain.Exceptions;

namespace Qaryati.API.Middleware;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var statusCode = exception switch
        {
            AppException appException =>
                appException.ErrorType switch
                {
                    ErrorType.Validation => 400,
                    ErrorType.Unauthorized => 401,
                    ErrorType.Forbidden => 403,
                    ErrorType.NotFound => 404,
                    ErrorType.Conflict => 409,
                    _ => 500
                },

            DomainRuleException => 400,

            GeocodingUnavailableException => 503,

            _ => 500
        };

        var title = statusCode switch
        {
            400 => "Validation failed",
            401 => "Authentication required",
            403 => "Access denied",
            404 => "Resource not found",
            409 => "Resource conflict",
            503 => "External service unavailable",
            _ => "Internal server error"
        };

        var detail = statusCode == 500
            ? "An unexpected error occurred."
            : exception.Message;

        if (statusCode == 500)
        {
            _logger.LogError(
                exception,
                "Unhandled exception. TraceId: {TraceId}",
                context.TraceIdentifier);
        }

        await Results.Problem(
            statusCode: statusCode,
            title: title,
            detail: detail,
            instance: context.Request.Path.ToString(),
            extensions: new Dictionary<string, object?>
            {
                ["traceId"] = context.TraceIdentifier
            }).ExecuteAsync(context);

        return true;
    }
}

