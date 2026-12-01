using Qaryati.Application.DTOs;

namespace Qaryati.Application.Interfaces;

public interface ISourceService
{
    Task<IReadOnlyList<SourceDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<SourceDto> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<SourceDto> CreateAsync(
        CreateSourceRequest request,
        CancellationToken cancellationToken = default);

    Task<SourceDto> UpdateAsync(
        Guid id,
        UpdateSourceRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid id,
        Guid version,
        CancellationToken cancellationToken = default);
}
