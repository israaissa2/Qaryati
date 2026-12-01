namespace Qaryati.Domain.Entities;

public sealed class AuditEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string ActorId { get; set; } = string.Empty;

    public DateTimeOffset At { get; set; } = DateTimeOffset.UtcNow;

    public string EntityType { get; set; } = string.Empty;

    public Guid EntityId { get; set; }

    public string Action { get; set; } = string.Empty;

    public string? BeforeJson { get; set; }

    public string? AfterJson { get; set; }
}
