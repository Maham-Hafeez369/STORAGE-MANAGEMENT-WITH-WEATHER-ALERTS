using System.Security.Claims;
using CompleteWebApi.Dtos.RequestDtos;
using CompleteWebApi.Dtos.ResponseDtos;
using CompleteWebApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompleteWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize(Roles = "LocationManager")]
public class RoomsController : ControllerBase
{
    private readonly IStorageRoomService _roomService;

    public RoomsController(IStorageRoomService roomService)
    {
        _roomService = roomService;
    }

    [HttpPost("create-room")]
    [ProducesResponseType(typeof(StorageRoomResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StorageRoomResponse>> CreateRoom(
        [FromBody] CreateStorageRoomRequest request,
        CancellationToken ct)
    {
        // The manager's user id comes from the JWT, not from the request body.
        var managerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var response = await _roomService.CreateAsync(request, managerId, ct);

        return StatusCode(StatusCodes.Status201Created, response);
    }
}
