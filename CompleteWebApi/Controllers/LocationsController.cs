using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CompleteApi.Controllers;

[ApiController]
[Route("api/[controller]")]

// Only users with the Administrator role can access this controller.
[Authorize(Roles = "Administrator")]
public class LocationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetLocations()
    {
        return Ok("Locations endpoint is working!");
    }
}
