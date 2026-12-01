using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.DTOs;
using Qaryati.Application.Interfaces;

namespace Qaryati.API.Controllers;

[Route("api/v1/villages/{villageId:guid}/names")]
public sealed class VillageNamesController
    : VillageRecordsController<
        VillageNameDto,
        CreateVillageNameRequest,
        UpdateVillageNameRequest>
{
    public VillageNamesController(
        IVillageRecordService<
            VillageNameDto,
            CreateVillageNameRequest,
            UpdateVillageNameRequest> service)
        : base(service)
    {
    }

    protected override Guid GetId(
        VillageNameDto dto) => dto.Id;
}
