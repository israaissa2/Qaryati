using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Interfaces;
using Qaryati.Domain.Entities;

namespace Qaryati.Application.Services;

public sealed class KnowledgeEntryService
    : VillageRecordService<
        KnowledgeEntry,
        KnowledgeEntryDto,
        CreateKnowledgeEntryRequest,
        UpdateKnowledgeEntryRequest>
{
    public KnowledgeEntryService(
        IVillageRecordRepository<KnowledgeEntry> repository,
        IVillageRepository villages,
        IRepository<Source> sources,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        AuditWriter audit)
        : base(
            repository,
            villages,
            sources,
            unitOfWork,
            currentUser,
            audit)
    {
    }

    protected override void Apply(
        KnowledgeEntry entity,
        CreateKnowledgeEntryRequest request)
    {
        if (!Enum.IsDefined(request.Kind))
        {
            throw new AppException(
                ErrorType.Validation,
                "Invalid knowledge entry type.");
        }

        entity.Kind = request.Kind;

        entity.Title = ServiceRules.Required(
            request.Title, "Title", 300);

        entity.Description = ServiceRules.Required(
            request.Description, "Description", 8000);

        entity.Category = ServiceRules.Optional(
            request.Category, "Category", 100);

        entity.EventYear = request.EventYear;
        entity.Latitude = request.Latitude;
        entity.Longitude = request.Longitude;
        entity.SourceId = request.SourceId;

        entity.Validate();
    }

    protected override KnowledgeEntryDto Map(
        KnowledgeEntry entity)
    {
        return new KnowledgeEntryDto(
            entity.Id,
            entity.VillageId,
            entity.Kind,
            entity.Title,
            entity.Description,
            entity.Category,
            entity.EventYear,
            entity.Latitude,
            entity.Longitude,
            entity.SourceId,
            entity.Status,
            entity.Version);
    }

    protected override CreateKnowledgeEntryRequest ToCreateRequest(
        UpdateKnowledgeEntryRequest request)
    {
        return new CreateKnowledgeEntryRequest(
            request.Kind,
            request.Title,
            request.Description,
            request.Category,
            request.EventYear,
            request.Latitude,
            request.Longitude,
            request.SourceId);
    }

    protected override Guid GetVersion(
        UpdateKnowledgeEntryRequest request)
    {
        return request.Version;
    }
}
