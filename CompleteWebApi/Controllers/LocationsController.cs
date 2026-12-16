using Microsoft.AspNetCore.Mvc;

namespace CompleteApi.Controllers;

[ApiController]
[Route("api/[controller]")]

public class LocationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetLocations()
    {
        return Ok("Locations endpoint is working!");
    }
}