using Qaryati.Domain.Enums;

namespace Qaryati.Application.DTOs;

public sealed record PopulationRecordDto(
    Guid Id,
    Guid VillageId,
    int Year,
    long Population,
    Guid? SourceId,
    string? Notes,
    ReviewStatus Status,
    Guid Version);

public sealed record CreatePopulationRecordRequest(
    int Year,
    long Population,
    Guid SourceId,
    string? Notes);

public sealed record UpdatePopulationRecordRequest(
    int Year,
    long Population,
    Guid SourceId,
    string? Notes,
    Guid Version);
