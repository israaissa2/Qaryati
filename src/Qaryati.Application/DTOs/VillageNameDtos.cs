using Qaryati.Domain.Enums;

namespace Qaryati.Application.DTOs;

public sealed record VillageNameDto(
    Guid Id,
    Guid VillageId,
    string Name,
    NameKind Kind,
    string? Language,
    Guid? SourceId,
    ReviewStatus Status,
    Guid Version);

public sealed record CreateVillageNameRequest(
    string Name,
    NameKind Kind,
    string? Language,
    Guid? SourceId);

public sealed record UpdateVillageNameRequest(
    string Name,
    NameKind Kind,
    string? Language,
    Guid? SourceId,
    Guid Version);
