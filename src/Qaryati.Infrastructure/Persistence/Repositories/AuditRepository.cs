using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Interfaces;
using Qaryati.Domain.Entities;

namespace Qaryati.Infrastructure.Persistence.Repositories;

public sealed class AuditRepository : IAuditRepository
{
    private readonly QaryatiDbContext _context;

    public AuditRepository(QaryatiDbContext context)
    {
        _context = context;
    }

    public void Add(AuditEntry entry)
    {
        _context.AuditEntries.Add(entry);
    }

    public async Task<IReadOnlyList<AuditEntry>> GetHistoryAsync(
        string entityType,
        Guid entityId,
        CancellationToken cancellationToken = default)
    {
        return await _context.AuditEntries
            .AsNoTracking()
            .Where(x =>
                x.EntityType == entityType &&
                x.EntityId == entityId)
            .OrderByDescending(x => x.At)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }
}
