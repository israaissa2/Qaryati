using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.DTOs;
using Qaryati.Application.Interfaces;

namespace Qaryati.API.Controllers;

[Route("api/v1/villages/{villageId:guid}/population")]
public sealed class PopulationController
    : VillageRecordsController<
        PopulationRecordDto,
        CreatePopulationRecordRequest,
        UpdatePopulationRecordRequest>
{
    public PopulationController(
        IVillageRecordService<
            PopulationRecordDto,
            CreatePopulationRecordRequest,
            UpdatePopulationRecordRequest> service)
        : base(service)
    {
    }

    protected override Guid GetId(
        PopulationRecordDto dto) => dto.Id;
}
