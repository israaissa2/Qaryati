using Qaryati.Application.Exceptions;
using Qaryati.Application.Interfaces;

namespace Qaryati.Application.Common;

public static class ServiceRules
{
    public static string RequireRole(
        ICurrentUser user,
        params string[] roles)
    {
        var actor = user.UserId;

        if (!user.IsAuthenticated ||
            string.IsNullOrWhiteSpace(actor))
        {
            throw new AppException(
                ErrorType.Unauthorized,
                "Authentication is required.");
        }

        if (!roles.Any(role => user.IsInRole(role)))
        {
            throw new AppException(
                ErrorType.Forbidden,
                "Insufficient permissions.");
        }

        return actor;
    }

    public static void CheckVersion(
        Guid currentVersion,
        Guid requestedVersion)
    {
        if (currentVersion != requestedVersion)
        {
            throw new AppException(
                ErrorType.Conflict,
                "The record has been modified. Reload and try again.");
        }
    }

    public static string Required(
        string? value,
        string field,
        int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new AppException(
                ErrorType.Validation,
                $"{field} is required.");
        }

        return Optional(value, field, maxLength)!;
    }

    public static string? Optional(
        string? value,
        string field,
        int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();

        if (value.Length > maxLength)
        {
            throw new AppException(
                ErrorType.Validation,
                $"{field} exceeds the maximum length.");
        }

        return value;
    }
}
