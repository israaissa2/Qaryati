using Qaryati.Domain.Enums;
using Qaryati.Domain.Exceptions;

namespace Qaryati.Domain.Entities;

public sealed class NearbyPlace : VillageRecord
{
    public NearbyKind Kind { get; set; }

    public Guid? RelatedVillageId { get; set; }

    public string? PlaceName { get; set; }

    public string Relationship { get; set; } = string.Empty;

    public decimal? DistanceKm { get; set; }

    public void Validate()
    {
        if (RelatedVillageId == VillageId)
            throw new DomainRuleException("A village cannot be related to itself.");

        if (Kind == NearbyKind.City && RelatedVillageId.HasValue)
            throw new DomainRuleException("City relations require a place name.");

        if (RelatedVillageId is null &&
            string.IsNullOrWhiteSpace(PlaceName))
            throw new DomainRuleException("A related place is required.");

        if (DistanceKm < 0)
            throw new DomainRuleException("Distance cannot be negative.");
    }
}
