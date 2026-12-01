using Qaryati.Domain.Enums;

namespace Qaryati.Domain.Entities;

public sealed class KnowledgeEntry : VillageRecord
{
    public KnowledgeKind Kind { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string? Category { get; set; }

    public int? EventYear { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }
}
