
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
public class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;

    public RoomsController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    [HttpPost("create-room")]
    [ProducesResponseType(
        typeof(StorageRoomResponse),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StorageRoomResponse>> CreateRoom(
        [FromBody] CreateStorageRoomRequest request,
        CancellationToken ct)
    {
        var response = await _roomService.CreateAsync(request, ct);

        return StatusCode(StatusCodes.Status201Created, response);
    }
}
