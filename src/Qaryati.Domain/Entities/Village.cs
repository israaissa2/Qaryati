using Qaryati.Domain.Common;

namespace Qaryati.Domain.Entities;

public sealed class Village : Entity
{
    public string NameAr { get; set; } = string.Empty;

    public string? NameEn { get; set; }

    public string? NameOrigin { get; set; }

    public Guid? NameOriginSourceId { get; set; }

    public Guid GovernorateId { get; set; }

    public string? Municipality { get; set; }

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }

    public string LocationDescription { get; set; } = string.Empty;

    public decimal? ElevationMeters { get; set; }

    public decimal? LandAreaKm2 { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
        = DateTimeOffset.UtcNow;
}
