using System.Security.Claims;
using backend.DTOs.SubscriptionDto;
using backend.Services.Subscriptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SubscriptionController : ControllerBase
{
    private readonly ISubscriptionService _subscriptionService;

    public SubscriptionController(ISubscriptionService subscriptionService)
    {
        _subscriptionService = subscriptionService;
    }

    private int GetCurrentUserId()
    {
        return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    }

    [HttpPost("follow")]
    public async Task<IActionResult> Follow([FromBody] FollowRequestDto request)
    {
        var userId = GetCurrentUserId();
        var result = await _subscriptionService.FollowAsync(userId, request.AuthorId);
        return Ok(result);
    }

    [HttpDelete("unfollow/{authorId}")]
    public async Task<IActionResult> Unfollow(int authorId)
    {
        var userId = GetCurrentUserId();
        await _subscriptionService.UnfollowAsync(userId, authorId);
        return Ok(new { message = "Unfollowed successfully"});
    }

    [HttpGet("following/{userId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetFollowingByUserId(int userId, int page = 1, int pageSize = 10)
    {
        var currentUserId = User.Identity?.IsAuthenticated == true
            ? GetCurrentUserId()
            : 0;
        var following = await _subscriptionService.GetFollowingForUserAsync(userId, page, pageSize, currentUserId);
        return Ok(following);
    }

    [HttpGet("followers/{userId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetFollowersByUserId(int userId, int page = 1, int pageSize = 10)
    {
        var currentUserId = User.Identity?.IsAuthenticated == true
            ? GetCurrentUserId()
            : 0;
        var followers = await _subscriptionService.GetFollowersForUserAsync(userId, page, pageSize, currentUserId);
        return Ok(followers);
    }

    [HttpGet("status/{authorId}")]
    public async Task<IActionResult> GetFollowStatus(int authorId)
    {
        var userId = GetCurrentUserId();
        var isFollowing = await _subscriptionService.IsFollowingAsync(userId, authorId);
        return Ok(new { isFollowing });
    }
}