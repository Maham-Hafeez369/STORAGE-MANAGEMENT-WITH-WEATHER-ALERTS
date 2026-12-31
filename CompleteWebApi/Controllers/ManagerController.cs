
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
public class ManagersController : ControllerBase
{
    private readonly IUserService _userService;

    public ManagersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("create-manager")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserResponse>> CreateManager(
        [FromBody] CreateManagerRequest request,
        CancellationToken ct)
    {
        var response = await _userService.CreateManagerAsync(
            request,
            ct);

        return StatusCode(StatusCodes.Status201Created, response);
    }


    [HttpGet("get-manager-list")]
    [ProducesResponseType(
    typeof(IEnumerable<ManagerResponse>),
    StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ManagerResponse>>> GetAllManagers(
    CancellationToken ct)
    {
        var managers = await _userService.GetAllManagersAsync(ct);

        return Ok(managers);
    }
}






// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Authorization;
// using CompleteWebApi.Services.Interfaces;
// using CompleteWebApi.Dtos.RequestDtos;
// using CompleteWebApi.Dtos.ResponseDtos;

// namespace CompleteWebApi.Controllers;

// [ApiController]
// [Route("api/[controller]")]
// [Produces("application/json")]
// [Authorize(Roles = "Administrator")]
// public class ManagersController : ControllerBase
// {
//     private readonly IUserService _userService;

//     public ManagersController(IUserService userService)
//     {
//         _userService = userService;
//     }

//     [HttpPost("create-manager")]
//     [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
//     [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
//     [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//     [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
//     public async Task<ActionResult<UserResponse>> CreateManager(
//         [FromBody] CreateManagerRequest request,
//         CancellationToken ct)
//     {
//         var response = await _userService.CreateManagerAsync(request, ct);

//         return StatusCode(StatusCodes.Status201Created, response);
//     }
// }