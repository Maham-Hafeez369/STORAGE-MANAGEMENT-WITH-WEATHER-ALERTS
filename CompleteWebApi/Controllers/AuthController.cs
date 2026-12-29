using CompleteWebApi.Services.Interfaces;
using CompleteWebApi.Dtos.RequestDtos;
using Microsoft.AspNetCore.Mvc;

namespace CompleteWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequest request,
        CancellationToken ct)
    {
        var response = await _authService.LoginAsync(request, ct);

        return Ok(response);
    }
}