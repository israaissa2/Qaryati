using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Qaryati.Application.DTOs;
using Qaryati.Application.Interfaces;

namespace Qaryati.API.Controllers;

[ApiController]
[Route("api/v1/sources")]
public sealed class SourcesController : ControllerBase
{
    private readonly ISourceService _service;

    public SourcesController(ISourceService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<SourceDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetAllAsync(
            cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<SourceDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetByIdAsync(
            id, cancellationToken));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [Authorize(Policy = "CanEdit")]
    public async Task<ActionResult<SourceDto>> Create(
        [FromBody] CreateSourceRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.CreateAsync(
            request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "CanEdit")]
    public async Task<ActionResult<SourceDto>> Update(
        Guid id,
        [FromBody] UpdateSourceRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.UpdateAsync(
            id, request, cancellationToken));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(
        Guid id,
        [FromQuery, BindRequired] Guid version,
        CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(
            id, version, cancellationToken);

        return NoContent();
    }
}

