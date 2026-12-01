using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.DTOs;
using Qaryati.Application.Interfaces;

namespace Qaryati.API.Controllers;

[Route("api/v1/villages/{villageId:guid}/knowledge")]
public sealed class KnowledgeController
    : VillageRecordsController<
        KnowledgeEntryDto,
        CreateKnowledgeEntryRequest,
        UpdateKnowledgeEntryRequest>
{
    public KnowledgeController(
        IVillageRecordService<
            KnowledgeEntryDto,
            CreateKnowledgeEntryRequest,
            UpdateKnowledgeEntryRequest> service)
        : base(service)
    {
    }

    protected override Guid GetId(
        KnowledgeEntryDto dto) => dto.Id;
}
