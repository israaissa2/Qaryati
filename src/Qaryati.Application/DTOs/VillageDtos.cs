namespace Qaryati.Application.DTOs;

public sealed record VillageDto(
    Guid Id,
    string NameAr,
    string? NameEn,
    string? NameOrigin,
    Guid? NameOriginSourceId,
    Guid GovernorateId,
    string? Municipality,
    decimal Latitude,
    decimal Longitude,
    string LocationDescription,
    decimal? ElevationMeters,
    decimal? LandAreaKm2,
    DateTimeOffset CreatedAt,
    Guid Version);

public sealed record CreateVillageRequest(
    string NameAr,
    string? NameEn,
    string? NameOrigin,
    Guid? NameOriginSourceId,
    Guid GovernorateId,
    string? Municipality,
    decimal Latitude,
    decimal Longitude,
    string LocationDescription,
    decimal? ElevationMeters,
    decimal? LandAreaKm2);

public sealed record UpdateVillageRequest(
    string NameAr,
    string? NameEn,
    string? NameOrigin,
    Guid? NameOriginSourceId,
    Guid GovernorateId,
    string? Municipality,
    decimal Latitude,
    decimal Longitude,
    string LocationDescription,
    decimal? ElevationMeters,
    decimal? LandAreaKm2,
    Guid Version);
