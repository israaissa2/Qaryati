using Qaryati.Domain.Enums;
using Qaryati.Domain.Exceptions;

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

    public void Validate()
    {
        if ((Kind is KnowledgeKind.History or KnowledgeKind.HistoricalEvent)
            && (SourceId is null || SourceId == Guid.Empty))
            throw new DomainRuleException("Historical entries require a source.");

        if (Kind == KnowledgeKind.HistoricalEvent && EventYear is null)
            throw new DomainRuleException("Historical events require a year.");

        if (EventYear is int year &&
            (year < 1 || year > DateTime.UtcNow.Year))
            throw new DomainRuleException("Invalid event year.");

        if ((Latitude is null) != (Longitude is null) ||
            Latitude is < -90 or > 90 ||
            Longitude is < -180 or > 180)
            throw new DomainRuleException("Invalid geographic coordinates.");
    }
}
