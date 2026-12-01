using Qaryati.Domain.Entities;

namespace Qaryati.Application.Interfaces;

public interface IPopulationRepository
    : IVillageRecordRepository<PopulationRecord>
{
    Task<bool> RecordExistsAsync(
        Guid villageId,
        int year,
        Guid sourceId,
        Guid? excludedRecordId = null,
        CancellationToken cancellationToken = default);
}
