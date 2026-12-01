namespace Qaryati.Application.DTOs;

public sealed record AuditEntryDto(
    Guid Id,
    string ActorId,
    DateTimeOffset At,
    string EntityType,
    Guid EntityId,
    string Action,
    string? BeforeJson,
    string? AfterJson);
