using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Interfaces;
using Qaryati.Domain.Entities;
using Qaryati.Domain.Enums;

namespace Qaryati.Infrastructure.Persistence.Repositories;

public class VillageRecordRepository<T>
    : EfRepository<T>, IVillageRecordRepository<T>
    where T : VillageRecord
{
    public VillageRecordRepository(QaryatiDbContext context)
        : base(context)
    {
    }

    public virtual async Task<IReadOnlyList<T>> GetByVillageIdAsync(
        Guid villageId,
        bool includeUnverified,
        CancellationToken cancellationToken = default)
    {
        return await Entities
            .AsNoTracking()
            .Where(x =>
                x.VillageId == villageId &&
                (includeUnverified ||
                 x.Status == ReviewStatus.Verified))
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<T?> GetByVillageAndIdAsync(
        Guid villageId,
        Guid recordId,
        CancellationToken cancellationToken = default)
    {
        return Entities.FirstOrDefaultAsync(
            x => x.Id == recordId &&
                 x.VillageId == villageId,
            cancellationToken);
    }
}
