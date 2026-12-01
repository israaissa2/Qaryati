using Qaryati.Domain.Enums;

namespace Qaryati.Domain.Entities;

public sealed class VillageName : VillageRecord
{
    public string Name { get; set; } = string.Empty;

    public NameKind Kind { get; set; }

    public string? Language { get; set; }
}
