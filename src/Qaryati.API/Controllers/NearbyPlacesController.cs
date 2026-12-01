using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.DTOs;
using Qaryati.Application.Interfaces;

namespace Qaryati.API.Controllers;

[Route("api/v1/villages/{villageId:guid}/nearby-places")]
public sealed class NearbyPlacesController
    : VillageRecordsController<
        NearbyPlaceDto,
        CreateNearbyPlaceRequest,
        UpdateNearbyPlaceRequest>
{
    public NearbyPlacesController(
        IVillageRecordService<
            NearbyPlaceDto,
            CreateNearbyPlaceRequest,
            UpdateNearbyPlaceRequest> service)
        : base(service)
    {
    }

    protected override Guid GetId(
        NearbyPlaceDto dto) => dto.Id;
}
