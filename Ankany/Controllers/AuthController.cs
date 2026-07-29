// Ankany/Controllers/AuthController.cs
using Ankany.Application.Services.Interfaces;
using Ankany.Shared.Models.Dtos.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ankany.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IIdentityService _identityService;

    public AuthController(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var result = await _identityService.LoginAsync(request.Email, request.Password);

        var response = new AuthResponse
        {
            Succeeded = result.Succeeded,
            UserId = result.UserId,
            Token = result.Token,
            Errors = result.Errors
        };

        return result.Succeeded ? Ok(response) : Unauthorized(response);
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        var result = await _identityService.RegisterAsync(request.Email, request.Password, request.Role);

        var response = new AuthResponse
        {
            Succeeded = result.Succeeded,
            UserId = result.UserId,
            Token = result.Token,
            Errors = result.Errors
        };

        return result.Succeeded ? Ok(response) : BadRequest(response);
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
        var roles = User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(c => c.Value);

        return Ok(new { userId, email, roles });
    }
}