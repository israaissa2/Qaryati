using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Services;

namespace Qaryati.API.Controllers;

[ApiController]
[Authorize(Policy = "AdminOnly")]
[Route("api/v1/audit")]
public sealed class AuditController : ControllerBase
{
    private readonly AuditQueryService _service;

    public AuditController(AuditQueryService service)
    {
        _service = service;
    }

    [HttpGet("{entityType}/{entityId:guid}")]
    public async Task<ActionResult<IReadOnlyList<Qaryati.Application.DTOs.AuditEntryDto>>> GetHistory(
        string entityType,
        Guid entityId,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetHistoryAsync(
            entityType,
            entityId,
            cancellationToken));
    }
}

