using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Qaryati.Application.DTOs;
using Qaryati.Application.Interfaces;

namespace Qaryati.API.Controllers;

[ApiController]
public abstract class VillageRecordsController<TDto, TCreate, TUpdate>
    : ControllerBase
{
    private readonly IVillageRecordService<TDto, TCreate, TUpdate>
        _service;

    protected VillageRecordsController(
        IVillageRecordService<TDto, TCreate, TUpdate> service)
    {
        _service = service;
    }

    protected abstract Guid GetId(TDto dto);

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<TDto>>> GetAll(
        Guid villageId,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetAllAsync(
            villageId, cancellationToken));
    }

    [HttpGet("{recordId:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<TDto>> GetById(
        Guid villageId,
        Guid recordId,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetByIdAsync(
            villageId, recordId, cancellationToken));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [Authorize(Policy = "CanEdit")]
    public async Task<ActionResult<TDto>> Create(
        Guid villageId,
        [FromBody] TCreate request,
        CancellationToken cancellationToken)
    {
        var result = await _service.CreateAsync(
            villageId, request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new
            {
                villageId,
                recordId = GetId(result)
            },
            result);
    }

    [HttpPut("{recordId:guid}")]
    [Authorize(Policy = "CanEdit")]
    public async Task<ActionResult<TDto>> Update(
        Guid villageId,
        Guid recordId,
        [FromBody] TUpdate request,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.UpdateAsync(
            villageId, recordId,
            request, cancellationToken));
    }

    [HttpPut("{recordId:guid}/review")]
    [Authorize(Policy = "CanVerify")]
    public async Task<ActionResult<TDto>> Review(
        Guid villageId,
        Guid recordId,
        [FromBody] ReviewRecordRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.ReviewAsync(
            villageId, recordId,
            request, cancellationToken));
    }

    [HttpDelete("{recordId:guid}")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(
        Guid villageId,
        Guid recordId,
        [FromQuery, BindRequired] Guid version,
        CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(
            villageId, recordId,
            version, cancellationToken);

        return NoContent();
    }
}

