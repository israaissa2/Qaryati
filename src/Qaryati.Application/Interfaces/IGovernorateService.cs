using Qaryati.Application.DTOs;

namespace Qaryati.Application.Interfaces;

public interface IGovernorateService
{
    Task<IReadOnlyList<GovernorateDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<GovernorateDto> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<GovernorateDto> CreateAsync(
        CreateGovernorateRequest request,
        CancellationToken cancellationToken = default);

    Task<GovernorateDto> UpdateAsync(
        Guid id,
        UpdateGovernorateRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid id,
        Guid version,
        CancellationToken cancellationToken = default);
}
