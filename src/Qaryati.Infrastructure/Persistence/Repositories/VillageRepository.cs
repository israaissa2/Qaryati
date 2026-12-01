using Dapper;
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Qaryati.Application.Interfaces;
using Qaryati.Domain.Entities;
using Qaryati.Domain.Enums;

namespace Qaryati.Infrastructure.Persistence.Repositories;

public sealed class VillageRepository
    : EfRepository<Village>, IVillageRepository
{
    public VillageRepository(QaryatiDbContext context)
        : base(context)
    {
    }

    public async Task<PagedResult<Village>> SearchAsync(
        VillageQuery query,
        CancellationToken cancellationToken = default)
    {
        var sortColumn = query.SortBy switch
        {
            "nameen" => "v.[NameEn]",
            "createdat" => "v.[CreatedAt]",
            _ => "v.[NameAr]"
        };

        var direction = query.Descending
            ? "DESC"
            : "ASC";

        const string filter = @"
            WHERE
                (@GovernorateId IS NULL
                 OR v.[GovernorateId] = @GovernorateId)
            AND
                (@Search IS NULL
                 OR CHARINDEX(@Search, v.[NameAr]) > 0
                 OR CHARINDEX(@Search, v.[NameEn]) > 0
                 OR EXISTS
                 (
                     SELECT 1
                     FROM [dbo].[VillageNames] AS n
                     WHERE n.[VillageId] = v.[Id]
                       AND n.[Status] = @VerifiedStatus
                       AND CHARINDEX(@Search, n.[Name]) > 0
                 ))";

        var sql = $@"
            SELECT COUNT_BIG(*)
            FROM [dbo].[Villages] AS v
            {filter};

            SELECT
                v.[Id],
                v.[NameAr],
                v.[NameEn],
                v.[NameOrigin],
                v.[NameOriginSourceId],
                v.[GovernorateId],
                v.[Municipality],
                v.[Latitude],
                v.[Longitude],
                v.[LocationDescription],
                v.[ElevationMeters],
                v.[LandAreaKm2],
                v.[CreatedAt],
                v.[Version]
            FROM [dbo].[Villages] AS v
            {filter}
            ORDER BY {sortColumn} {direction}, v.[Id] ASC
            OFFSET @Offset ROWS
            FETCH NEXT @PageSize ROWS ONLY;";

        var parameters = new
        {
            query.Search,
            query.GovernorateId,
            query.PageSize,
            VerifiedStatus = (int)ReviewStatus.Verified,
            Offset = (query.Page - 1) * query.PageSize
        };

        var command = new CommandDefinition(
            sql,
            parameters,
            cancellationToken: cancellationToken);

        var connection = Context.Database.GetDbConnection();

        using var result = await connection.QueryMultipleAsync(
            command);

        var total = await result.ReadSingleAsync<long>();

        var villages = (await result.ReadAsync<Village>())
            .ToList();

        return new PagedResult<Village>(
            villages,
            query.Page,
            query.PageSize,
            total);
    }
}
