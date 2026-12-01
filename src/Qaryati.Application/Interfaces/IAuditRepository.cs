using Qaryati.Domain.Entities;

namespace Qaryati.Application.Interfaces;

public interface IAuditRepository
{
    void Add(AuditEntry entry);

    Task<IReadOnlyList<AuditEntry>> GetHistoryAsync(
        string entityType,
        Guid entityId,
        CancellationToken cancellationToken = default);
}
