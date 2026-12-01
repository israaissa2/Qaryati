using Qaryati.Domain.Enums;

namespace Qaryati.Application.DTOs;

public sealed record ReviewRecordRequest(
    ReviewStatus Status,
    string? Note,
    Guid Version);
