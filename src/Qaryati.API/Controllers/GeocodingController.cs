using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.DTOs;
using Qaryati.Application.Services;

namespace Qaryati.API.Controllers;

[ApiController]
[Authorize(Policy = "CanEdit")]
[Route("api/v1/geocoding")]
public sealed class GeocodingController : ControllerBase
{
    private readonly GeocodingService _service;

    public GeocodingController(GeocodingService service)
    {
        _service = service;
    }

    [HttpGet("search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<IReadOnlyList<GeocodingResultDto>>>
        Search(
            [FromQuery] string query,
            CancellationToken cancellationToken)
    {
        return Ok(await _service.SearchAsync(
            query, cancellationToken));
    }
}
