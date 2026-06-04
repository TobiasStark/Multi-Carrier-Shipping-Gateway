using Microsoft.AspNetCore.Mvc;
using ShippingGateway.Api.Services;

namespace ShippingGateway.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
        {
            return BadRequest(new { message = "Username and password are required" });
        }

        var role = request.Username.Equals("admin", StringComparison.OrdinalIgnoreCase) ? "Admin" : "User";
        
        var token = _authService.GenerateToken(request.Username, role);

        return Ok(new LoginResponse
        {
            Token = token,
            Username = request.Username,
            Role = role,
            ExpiresIn = 3600
        });
    }
}

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
}