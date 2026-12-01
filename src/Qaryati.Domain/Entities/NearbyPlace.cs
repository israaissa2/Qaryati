using Qaryati.Domain.Enums;

namespace Qaryati.Domain.Entities;

public sealed class NearbyPlace : VillageRecord
{
    public NearbyKind Kind { get; set; }

    public Guid? RelatedVillageId { get; set; }

    public string? PlaceName { get; set; }

    public string Relationship { get; set; } = string.Empty;

    public decimal? DistanceKm { get; set; }
}
