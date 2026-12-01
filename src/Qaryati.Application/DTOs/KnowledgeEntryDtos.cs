using Qaryati.Domain.Enums;

namespace Qaryati.Application.DTOs;

public sealed record KnowledgeEntryDto(
    Guid Id,
    Guid VillageId,
    KnowledgeKind Kind,
    string Title,
    string Description,
    string? Category,
    int? EventYear,
    decimal? Latitude,
    decimal? Longitude,
    Guid? SourceId,
    ReviewStatus Status,
    Guid Version);

public sealed record CreateKnowledgeEntryRequest(
    KnowledgeKind Kind,
    string Title,
    string Description,
    string? Category,
    int? EventYear,
    decimal? Latitude,
    decimal? Longitude,
    Guid? SourceId);

public sealed record UpdateKnowledgeEntryRequest(
    KnowledgeKind Kind,
    string Title,
    string Description,
    string? Category,
    int? EventYear,
    decimal? Latitude,
    decimal? Longitude,
    Guid? SourceId,
    Guid Version);
