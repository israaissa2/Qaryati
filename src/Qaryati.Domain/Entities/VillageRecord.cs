using Qaryati.Domain.Common;
using Qaryati.Domain.Enums;
using Qaryati.Domain.Exceptions;

namespace Qaryati.Domain.Entities;

public abstract class VillageRecord : Entity
{
    public Guid VillageId { get; set; }

    public Guid? SourceId { get; set; }

    public ReviewStatus Status { get; set; } = ReviewStatus.Draft;

    public string? ReviewedBy { get; set; }

    public DateTimeOffset? ReviewedAt { get; set; }

    public string? ReviewNote { get; set; }

    public void ResetReview()
    {
        Status = ReviewStatus.Draft;
        ReviewedBy = null;
        ReviewedAt = null;
        ReviewNote = null;
    }

    public void Review(
        ReviewStatus status,
        string actor,
        string? note)
    {
        if (status is not (ReviewStatus.Verified or ReviewStatus.Rejected))
            throw new DomainRuleException("Invalid review status.");

        if (string.IsNullOrWhiteSpace(actor))
            throw new DomainRuleException("Reviewer is required.");

        if (status == ReviewStatus.Rejected &&
            string.IsNullOrWhiteSpace(note))
            throw new DomainRuleException("Rejection requires a reason.");

        Status = status;
        ReviewedBy = actor;
        ReviewedAt = DateTimeOffset.UtcNow;
        ReviewNote = note;
    }
}
