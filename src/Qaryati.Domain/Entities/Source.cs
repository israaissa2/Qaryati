using Qaryati.Domain.Common;

namespace Qaryati.Domain.Entities;

public sealed class Source : Entity
{
    public string Title { get; set; } = string.Empty;

    public string? Publisher { get; set; }

    public string? Url { get; set; }

    public string? ReferenceDetails { get; set; }

    public DateOnly? PublishedDate { get; set; }
}
