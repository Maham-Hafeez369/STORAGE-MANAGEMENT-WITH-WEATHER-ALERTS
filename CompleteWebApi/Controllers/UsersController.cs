
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CompleteWebApi.Services.Interfaces;
using CompleteWebApi.Dtos.RequestDtos;

namespace CompleteWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrator")] // Only authenticated Administrators can access this controller.
public class UsersController : ControllerBase
{
    // Service responsible for user creation and business logic.
    private readonly IUserService _userService;

    // Inject IUserService through dependency injection.
    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    // POST: api/users
    // Creates a new user account.
    [HttpPost]
    public async Task<IActionResult> CreateUser(
        CreateUserRequest request,
        CancellationToken ct)
    {
        // Delegate user creation to the service layer.
        var response = await _userService.CreateUserAsync(request, ct);

        // Return HTTP 201 Created with the newly created user's information.
        return StatusCode(StatusCodes.Status201Created, response);
    }
}
