using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Qaryati.Application.Interfaces;

namespace Qaryati.Application.Services;

public sealed class AuditQueryService
{
    private readonly IAuditRepository _repository;
    private readonly ICurrentUser _currentUser;

    public AuditQueryService(
        IAuditRepository repository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<AuditEntryDto>> GetHistoryAsync(
        string entityType,
        Guid entityId,
        CancellationToken cancellationToken = default)
    {
        ServiceRules.RequireRole(_currentUser, Roles.Admin);

        var allowedTypes = new[]
        {
            "Village",
            "Governorate",
            "Source",
            "VillageName",
            "PopulationRecord",
            "KnowledgeEntry",
            "NearbyPlace"
        };

        var canonicalType = allowedTypes.FirstOrDefault(x =>
            string.Equals(
                x, entityType,
                StringComparison.OrdinalIgnoreCase));

        if (canonicalType is null)
        {
            throw new Exceptions.AppException(
                Exceptions.ErrorType.Validation,
                "Invalid audit entity type.");
        }

        var entries = await _repository.GetHistoryAsync(
            canonicalType, entityId, cancellationToken);

        return entries.Select(x => new AuditEntryDto(
            x.Id,
            x.ActorId,
            x.At,
            x.EntityType,
            x.EntityId,
            x.Action,
            x.BeforeJson,
            x.AfterJson)).ToList();
    }
}
