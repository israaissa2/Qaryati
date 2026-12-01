using Qaryati.Domain.Entities;

namespace Qaryati.Application.Interfaces;

public interface IVillageRecordRepository<T> : IRepository<T>
    where T : VillageRecord
{
    Task<IReadOnlyList<T>> GetByVillageIdAsync(
        Guid villageId,
        bool includeUnverified,
        CancellationToken cancellationToken = default);

    Task<T?> GetByVillageAndIdAsync(
        Guid villageId,
        Guid recordId,
        CancellationToken cancellationToken = default);
}
