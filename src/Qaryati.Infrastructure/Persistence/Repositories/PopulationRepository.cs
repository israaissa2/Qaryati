using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Interfaces;
using Qaryati.Domain.Entities;
using Qaryati.Domain.Enums;

namespace Qaryati.Infrastructure.Persistence.Repositories;

public sealed class PopulationRepository
    : VillageRecordRepository<PopulationRecord>,
      IPopulationRepository
{
    public PopulationRepository(QaryatiDbContext context)
        : base(context)
    {
    }

    public Task<bool> RecordExistsAsync(
        Guid villageId,
        int year,
        Guid sourceId,
        Guid? excludedRecordId = null,
        CancellationToken cancellationToken = default)
    {
        return Entities.AnyAsync(x =>
            x.VillageId == villageId &&
            x.Year == year &&
            x.SourceId == sourceId &&
            (!excludedRecordId.HasValue ||
             x.Id != excludedRecordId.Value),
            cancellationToken);
    }

    public override async Task<IReadOnlyList<PopulationRecord>>
        GetByVillageIdAsync(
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
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }
}
