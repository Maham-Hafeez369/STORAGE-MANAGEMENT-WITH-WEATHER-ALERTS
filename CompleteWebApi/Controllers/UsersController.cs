// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Authorization;
// using CompleteWebApi.Services.Interfaces;
// using CompleteWebApi.Dtos.RequestDtos;
// using CompleteWebApi.Dtos.ResponseDtos;

// namespace CompleteWebApi.Controllers;

// /// <summary>
// /// User management: creates new user accounts.
// /// </summary>
// /// <remarks>
// /// The controller's job is to:
// ///   read the request -> call the user service -> choose a status code.
// /// Password hashing, duplicate-email checks and user creation
// /// belong in UserService and UserRepository.
// /// </remarks>
// [ApiController]
// [Route("api/[controller]")]
// [Produces("application/json")]
// [Authorize(Roles = "Administrator")] // Only authenticated Administrators can access this controller.
// public class UsersController : ControllerBase
// {
//     private readonly IUserService _userService;

//     // Inject IUserService through dependency injection.
//     public UsersController(IUserService userService)
//     {
//         _userService = userService;
//     }

//     /// <summary>Creates a new user account.</summary>
//     /// <param name="request">The information required to create the user.</param>
//     /// <param name="ct">Cancellation token for the request.</param>
//     /// <response code="201">User account created successfully.</response>
//     /// <response code="400">The request body failed validation.</response>
//     /// <response code="401">The user is not authenticated.</response>
//     /// <response code="403">The authenticated user is not an Administrator.</response>
//     /// <response code="409">An account with this email already exists.</response>
//     [HttpPost]
//     [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
//     [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
//     [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
//     [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
//     [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
//     public async Task<ActionResult<UserResponse>> CreateUser(
//         [FromBody] CreateUserRequest request,
//         CancellationToken ct)
//     {
//         var response = await _userService.CreateUserAsync(request, ct);

//         return StatusCode(StatusCodes.Status201Created, response);
//     }

// [HttpPost("create-manager")]
// [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
// [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
// [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
// public async Task<ActionResult<UserResponse>> CreateManager(
//     [FromBody] CreateManagerRequest request,
//     CancellationToken ct)
// {
//     var response = await _userService.CreateManagerAsync(
//         request,
//         ct);

//     return StatusCode(StatusCodes.Status201Created, response);
// }
    
// }
