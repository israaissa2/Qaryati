using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Qaryati.Application.DTOs;
using Qaryati.Application.Interfaces;

namespace Qaryati.API.Controllers;

[ApiController]
[Route("api/v1/villages")]
public sealed class VillagesController : ControllerBase
{
    private readonly IVillageService _service;

    public VillagesController(IVillageService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Search(
        [FromQuery] VillageQuery query,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.SearchAsync(
            query, cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetByIdAsync(
            id, cancellationToken));
    }

    [HttpPost]
    [Authorize(Policy = "CanEdit")]
    public async Task<IActionResult> Create(
        [FromBody] CreateVillageRequest request,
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
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateVillageRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.UpdateAsync(
            id, request, cancellationToken));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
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
