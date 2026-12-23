using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace MovieApi.Controllers;

/// <summary>Issues JWT tokens for authentication.</summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public AuthController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>Logs in and returns a JWT token.</summary>
    /// <param name="model">The username and password.</param>
    /// <returns>An object with the token.</returns>
    /// <response code="200">The login succeeded. The token is valid for 30 minutes.</response>
    /// <response code="401">The username or password is wrong.</response>
    [HttpPost("login")]
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    public IActionResult Login([FromBody] LoginModel model)
    {
        // Demo only: a hard-coded check. Replace it with a database or ASP.NET Core Identity.
        if (model.Username != "admin" || model.Password != "hemligt")
        {
            return Problem(statusCode: 401, title: "Invalid credentials");
        }

        // Claims are the information stored inside the token.
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, model.Username),
            new Claim(ClaimTypes.Role, "Admin")
        };

        var secret = _configuration["JwtSettings:Secret"]
            ?? throw new InvalidOperationException("JwtSettings:Secret is missing.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["JwtSettings:Issuer"],
            audience: _configuration["JwtSettings:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: credentials
        );

        return Ok(new { Token = new JwtSecurityTokenHandler().WriteToken(token) });
    }
}

/// <summary>The data sent to log in.</summary>
public class LoginModel
{
    /// <summary>The username.</summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>The password.</summary>
    public string Password { get; set; } = string.Empty;
}
