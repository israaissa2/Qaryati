using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Interfaces;
using Qaryati.Domain.Entities;
using Qaryati.Domain.Enums;

namespace Qaryati.Application.Services;

public sealed class NearbyPlaceService
    : VillageRecordService<
        NearbyPlace,
        NearbyPlaceDto,
        CreateNearbyPlaceRequest,
        UpdateNearbyPlaceRequest>
{
    private readonly IVillageRepository _villages;

    public NearbyPlaceService(
        IVillageRecordRepository<NearbyPlace> repository,
        IVillageRepository villages,
        IRepository<Source> sources,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        AuditWriter audit)
        : base(
            repository,
            villages,
            sources,
            unitOfWork,
            currentUser,
            audit)
    {
        _villages = villages;
    }

    protected override void Apply(
        NearbyPlace entity,
        CreateNearbyPlaceRequest request)
    {
        if (!Enum.IsDefined(request.Kind))
        {
            throw new AppException(
                ErrorType.Validation,
                "Invalid nearby place type.");
        }

        entity.Kind = request.Kind;
        entity.RelatedVillageId = request.RelatedVillageId;

        entity.PlaceName = ServiceRules.Optional(
            request.PlaceName, "Place name", 200);

        entity.Relationship = ServiceRules.Required(
            request.Relationship, "Relationship", 300);

        entity.DistanceKm = request.DistanceKm;
        entity.SourceId = request.SourceId;

        entity.Validate();
    }

    protected override async Task ValidateRecordAsync(
        NearbyPlace entity,
        Guid? excludedRecordId,
        CancellationToken cancellationToken)
    {
        if (entity.RelatedVillageId.HasValue &&
            !await _villages.ExistsAsync(
                entity.RelatedVillageId.Value,
                cancellationToken))
        {
            throw new AppException(
                ErrorType.Validation,
                "Related village does not exist.");
        }
    }

    protected override NearbyPlaceDto Map(NearbyPlace entity)
    {
        return new NearbyPlaceDto(
            entity.Id,
            entity.VillageId,
            entity.Kind,
            entity.RelatedVillageId,
            entity.PlaceName,
            entity.Relationship,
            entity.DistanceKm,
            entity.SourceId,
            entity.Status,
            entity.Version);
    }

    protected override CreateNearbyPlaceRequest ToCreateRequest(
        UpdateNearbyPlaceRequest request)
    {
        return new CreateNearbyPlaceRequest(
            request.Kind,
            request.RelatedVillageId,
            request.PlaceName,
            request.Relationship,
            request.DistanceKm,
            request.SourceId);
    }

    protected override Guid GetVersion(
        UpdateNearbyPlaceRequest request)
    {
        return request.Version;
    }
}
