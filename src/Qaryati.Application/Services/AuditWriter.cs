using System.Text.Json;
using Qaryati.Application.Interfaces;
using Qaryati.Domain.Entities;

namespace Qaryati.Application.Services;

public sealed class AuditWriter
{
    private readonly IAuditRepository _repository;

    public AuditWriter(IAuditRepository repository)
    {
        _repository = repository;
    }

    public void Record(
        string actor,
        string entityType,
        Guid entityId,
        string action,
        object? before,
        object? after)
    {
        _repository.Add(new AuditEntry
        {
            ActorId = actor,
            EntityType = entityType,
            EntityId = entityId,
            Action = action,
            At = DateTimeOffset.UtcNow,
            BeforeJson = before is null
                ? null
                : JsonSerializer.Serialize(before),
            AfterJson = after is null
                ? null
                : JsonSerializer.Serialize(after)
        });
    }
}
