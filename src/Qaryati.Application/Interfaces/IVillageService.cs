using Qaryati.Application.Common;
using Qaryati.Application.DTOs;

namespace Qaryati.Application.Interfaces;

public interface IVillageService
{
    Task<PagedResult<VillageDto>> SearchAsync(
        VillageQuery query,
        CancellationToken cancellationToken = default);

    Task<VillageDto> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<VillageDto> CreateAsync(
        CreateVillageRequest request,
        CancellationToken cancellationToken = default);

    Task<VillageDto> UpdateAsync(
        Guid id,
        UpdateVillageRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid id,
        Guid version,
        CancellationToken cancellationToken = default);
}
