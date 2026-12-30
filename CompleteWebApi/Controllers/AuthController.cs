using CompleteWebApi.Services.Interfaces;
using CompleteWebApi.Dtos.RequestDtos;
using CompleteWebApi.Dtos.ResponseDtos;
using Microsoft.AspNetCore.Mvc;

namespace CompleteWebApi.Controllers;

/// <summary>
/// Authentication: allows users to log in and receive a JWT token.
/// </summary>
/// <remarks>
/// The controller's job is to:
///   read the login request -> call the authentication service -> choose a status code.
/// No password verification, JWT creation, database access or business rules here.
/// Those responsibilities belong in AuthService and the repository.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    // The authentication service is provided through dependency injection.
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Authenticates a user and returns a JWT token.</summary>
    /// <param name="request">The user's email and password.</param>
    /// <param name="ct">Cancellation token for the request.</param>
    /// <response code="200">Login successful. Returns the JWT token and user information.</response>
    /// <response code="400">The request body failed validation.</response>
    /// <response code="401">The email or password is invalid, or the account is inactive.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken ct)
    {
        var response = await _authService.LoginAsync(request, ct);

        return Ok(response);
    }
}
