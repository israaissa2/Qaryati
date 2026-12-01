using Qaryati.Domain.Exceptions;

namespace Qaryati.Domain.Entities;

public sealed class PopulationRecord : VillageRecord
{
    public int Year { get; set; }

    public long Population { get; set; }

    public string? Notes { get; set; }

    public static void Validate(
        int year,
        long population,
        Guid? sourceId,
        int currentYear)
    {
        if (year < 1 || year > currentYear)
            throw new DomainRuleException("Invalid reference year.");

        if (population < 0)
            throw new DomainRuleException("Population cannot be negative.");

        if (sourceId is null || sourceId == Guid.Empty)
            throw new DomainRuleException("Population records require a source.");
    }
}
