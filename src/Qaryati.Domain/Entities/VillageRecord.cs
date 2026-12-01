using Qaryati.Domain.Common;
using Qaryati.Domain.Enums;

namespace Qaryati.Domain.Entities;

public abstract class VillageRecord : Entity
{
    public Guid VillageId { get; set; }

    public Guid? SourceId { get; set; }

    public ReviewStatus Status { get; set; } = ReviewStatus.Draft;

    public string? ReviewedBy { get; set; }

    public DateTimeOffset? ReviewedAt { get; set; }

    public string? ReviewNote { get; set; }
}
