
using CompleteWebApi.Services.Interfaces;
using CompleteWebApi.Dtos.ResponseDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompleteWebApi.Controllers;

/// <summary>
/// Weather notifications: allows administrators to view active notifications.
/// </summary>
/// <remarks>
/// The controller's job is to:
///   receive the request -> call the weather notification service -> choose a status code.
/// No database access, notification retrieval logic or DTO mapping here.
/// Those responsibilities belong in WeatherNotificationService and NotificationRepository.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize(Roles = "Administrator")]
public class NotificationsController : ControllerBase
{
    private readonly IWeatherNotificationService _weatherNotificationService;

    // The weather notification service is provided through dependency injection.
    public NotificationsController(
        IWeatherNotificationService weatherNotificationService)
    {
        _weatherNotificationService = weatherNotificationService;
    }

    /// <summary>Retrieves all currently active weather notifications.</summary>
    /// <param name="ct">Cancellation token for the request.</param>
    /// <response code="200">Successfully retrieved active notifications.</response>
    /// <response code="401">The user is not authenticated.</response>
    /// <response code="403">The user is authenticated but is not an administrator.</response>
    [HttpGet("active")]
    [ProducesResponseType(typeof(IEnumerable<NotificationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<NotificationResponse>>> GetAllActive(
        CancellationToken ct)
    {
        var response = await _weatherNotificationService.GetAllActiveAsync(ct);

        return Ok(response);
    }
}
