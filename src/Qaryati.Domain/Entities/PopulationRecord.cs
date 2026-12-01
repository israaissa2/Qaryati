namespace Qaryati.Domain.Entities;

public sealed class PopulationRecord : VillageRecord
{
    public int Year { get; set; }

    public long Population { get; set; }

    public string? Notes { get; set; }
}
