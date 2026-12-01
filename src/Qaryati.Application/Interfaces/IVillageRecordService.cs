using Qaryati.Application.DTOs;

namespace Qaryati.Application.Interfaces;

public interface IVillageRecordService<TDto, TCreate, TUpdate>
{
    Task<IReadOnlyList<TDto>> GetAllAsync(
        Guid villageId,
        CancellationToken cancellationToken = default);

    Task<TDto> GetByIdAsync(
        Guid villageId,
        Guid recordId,
        CancellationToken cancellationToken = default);

    Task<TDto> CreateAsync(
        Guid villageId,
        TCreate request,
        CancellationToken cancellationToken = default);

    Task<TDto> UpdateAsync(
        Guid villageId,
        Guid recordId,
        TUpdate request,
        CancellationToken cancellationToken = default);

    Task<TDto> ReviewAsync(
        Guid villageId,
        Guid recordId,
        ReviewRecordRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid villageId,
        Guid recordId,
        Guid version,
        CancellationToken cancellationToken = default);
}
