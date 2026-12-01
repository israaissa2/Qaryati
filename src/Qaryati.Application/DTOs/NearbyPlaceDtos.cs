using Qaryati.Domain.Enums;

namespace Qaryati.Application.DTOs;

public sealed record NearbyPlaceDto(
    Guid Id,
    Guid VillageId,
    NearbyKind Kind,
    Guid? RelatedVillageId,
    string? PlaceName,
    string Relationship,
    decimal? DistanceKm,
    Guid? SourceId,
    ReviewStatus Status,
    Guid Version);

public sealed record CreateNearbyPlaceRequest(
    NearbyKind Kind,
    Guid? RelatedVillageId,
    string? PlaceName,
    string Relationship,
    decimal? DistanceKm,
    Guid? SourceId);

public sealed record UpdateNearbyPlaceRequest(
    NearbyKind Kind,
    Guid? RelatedVillageId,
    string? PlaceName,
    string Relationship,
    decimal? DistanceKm,
    Guid? SourceId,
    Guid Version);
