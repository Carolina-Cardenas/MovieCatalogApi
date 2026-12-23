using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MovieApi.Controllers;

/// <summary>An example endpoint that requires a valid JWT.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SecureDataController : ControllerBase
{
    /// <summary>Returns a message for the logged-in user.</summary>
    /// <returns>A greeting with the user name from the token.</returns>
    /// <response code="200">The token is valid.</response>
    /// <response code="401">The token is missing, invalid or expired.</response>
    [HttpGet]
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    public IActionResult GetSecureData()
    {
        var userName = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;
        return Ok(new { Message = $"Congratulations {userName}, you reached a protected endpoint!" });
    }
}
