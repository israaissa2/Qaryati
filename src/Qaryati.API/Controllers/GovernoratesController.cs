using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Qaryati.Application.DTOs;
using Qaryati.Application.Interfaces;

namespace Qaryati.API.Controllers;

[ApiController]
[Route("api/v1/governorates")]
public sealed class GovernoratesController : ControllerBase
{
    private readonly IGovernorateService _service;

    public GovernoratesController(
        IGovernorateService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<GovernorateDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetAllAsync(
            cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<GovernorateDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetByIdAsync(
            id, cancellationToken));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<GovernorateDto>> Create(
        [FromBody] CreateGovernorateRequest request,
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
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<GovernorateDto>> Update(
        Guid id,
        [FromBody] UpdateGovernorateRequest request,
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

