namespace Qaryati.Application.DTOs;

public sealed class VillageQuery
{
    public string? Search { get; set; }

    public Guid? GovernorateId { get; set; }

    public string SortBy { get; set; } = "name";

    public bool Descending { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;
}
