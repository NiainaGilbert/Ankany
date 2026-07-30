// Ankany/Controllers/UsersController.cs
using System.Security.Claims;
using Ankany.Application.Services.Interfaces;
using Ankany.Shared.Models.Dtos.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ankany.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserProfileService _userProfileService;

    public UsersController(IUserProfileService userProfileService)
    {
        _userProfileService = userProfileService;
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("me")]
    public async Task<ActionResult<UserProfileDto>> GetMe()
    {
        var profile = await _userProfileService.GetProfileAsync(CurrentUserId);
        return profile is null ? NotFound() : Ok(profile);
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UserProfileUpdateDto dto)
    {
        var success = await _userProfileService.UpdateProfileAsync(CurrentUserId, dto);
        return success ? NoContent() : NotFound();
    }

    [HttpPut("me/password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var result = await _userProfileService.ChangePasswordAsync(CurrentUserId, dto);
        return result.Succeeded ? NoContent() : BadRequest(new { message = result.ErrorMessage });
    }
}