using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Interfaces;

namespace Qaryati.Application.Services;

public sealed class GeocodingService
{
    private readonly IGeocodingProvider _provider;
    private readonly ICurrentUser _currentUser;

    public GeocodingService(
        IGeocodingProvider provider,
        ICurrentUser currentUser)
    {
        _provider = provider;
        _currentUser = currentUser;
    }

    public Task<IReadOnlyList<GeocodingResultDto>> SearchAsync(
        string query,
        CancellationToken cancellationToken = default)
    {
        ServiceRules.RequireRole(
            _currentUser, Roles.Editor, Roles.Admin);

        var normalized = ServiceRules.Required(
            query, "Location query", 200);

        if (normalized.Length < 3)
        {
            throw new AppException(
                ErrorType.Validation,
                "Location query must contain at least three characters.");
        }

        return _provider.SearchAsync(
            normalized, cancellationToken);
    }
}
