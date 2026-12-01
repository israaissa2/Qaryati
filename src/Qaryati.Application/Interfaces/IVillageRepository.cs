using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Qaryati.Domain.Entities;

namespace Qaryati.Application.Interfaces;

public interface IVillageRepository : IRepository<Village>
{
    Task<PagedResult<Village>> SearchAsync(
        VillageQuery query,
        CancellationToken cancellationToken = default);
}
