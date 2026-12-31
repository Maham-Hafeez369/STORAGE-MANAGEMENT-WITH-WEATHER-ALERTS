using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CompleteWebApi.Services.Interfaces;
using CompleteWebApi.Dtos.RequestDtos;
using CompleteWebApi.Dtos.ResponseDtos;

namespace CompleteWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize(Roles = "Administrator")]
public class LocationsController : ControllerBase
{
    private readonly ILocationService _locationService;

    public LocationsController(ILocationService locationService)
    {
        _locationService = locationService;
    }

    [HttpPost("create-location")]
    [ProducesResponseType(typeof(LocationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LocationResponse>> CreateLocation(
        [FromBody] CreateLocationRequest request,
        CancellationToken ct)
    {
        var response = await _locationService.CreateLocationAsync(
            request,
            ct);

        return StatusCode(StatusCodes.Status201Created, response);
    }
    [HttpGet("get-location-list")]
    [ProducesResponseType(typeof(IEnumerable<LocationResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<LocationResponse>>> GetAll(
    CancellationToken ct)
    {
        var locations = await _locationService.GetAllAsync(ct);

        return Ok(locations);
    }
}