using Qaryati.Application.DTOs;

namespace Qaryati.Application.Interfaces;

public interface IGeocodingProvider
{
    Task<IReadOnlyList<GeocodingResultDto>> SearchAsync(
        string query,
        CancellationToken cancellationToken = default);
}
