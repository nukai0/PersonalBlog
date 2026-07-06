using System.Security.Claims;
using backend.Services.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    private int GetCurrentUserId()
    {
        return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    }

    [HttpPost("uploadAvatar")]
    public async Task<IActionResult> UploadAvatar(IFormFile file)
    {
        var userId = GetCurrentUserId();
        var avatarPath = await _userService.UploadAvatarAsync(userId, file);
        return Ok(new { avatarPath});
    }

    [HttpDelete("deleteAvatar")]
    public async Task<IActionResult> DeleteAvatar()
    {
        var userId = GetCurrentUserId();
        await _userService.DeleteAvatarAsync(userId);
        return Ok(new { message = "avatar deleted"});
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = GetCurrentUserId();
        var user = await _userService.GetCurrentUserAsync(userId);
        return Ok(user);
    }

    [HttpGet("profile/{userId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProfile(int userId)
    {
        var currentUserId = User.Identity?.IsAuthenticated == true
            ? GetCurrentUserId()
            : 0;

        var profile = await _userService.GetUserProfileAsync(userId, currentUserId);
        return Ok(profile);
    }
}