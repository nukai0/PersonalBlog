using System.Security.Claims;
using backend.Services.PostLikes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/posts/{postId}/postLikes")]
[Authorize]
public class PostLikesController : ControllerBase
{
    private readonly IPostLikeService _postLikeService;
    public PostLikesController(IPostLikeService postLikeService)
    {
        _postLikeService = postLikeService;
    }

    private int GetCurrentUserId()
    {
        return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    }

    [HttpPost("toggle")]
    public async Task<IActionResult> TogglePostLike(int postId)
    {
        var userId = GetCurrentUserId();
        var result = await _postLikeService.TogglePostLikeAsync(postId, userId);
        return Ok(result);
    }

    [HttpGet("count")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPostLikesCount(int postId)
    {
        var count = _postLikeService.GetPostLikesCountAsync(postId);
        return Ok(new { postId, likesCount = count});
    }

    [HttpGet("check")]
    public async Task<IActionResult> CheckUserLikedPost(int postId)
    {
        var userId = GetCurrentUserId();
        var hasLiked = await _postLikeService.UserLikedPostAsync(postId, userId);
        return Ok(new { postId, hasLiked});
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetPostLikes(int postId)
    {
        var likes = await _postLikeService.GetPostLikesAsync(postId);
        return Ok(likes);
    }
}