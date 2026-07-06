using System.Security.Claims;
using backend.DTOs.CommentDto;
using backend.Services.Comments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;
    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    private int GetCurrentUserId()
    {
        return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    }

    [HttpGet("post/{postId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByPostId(int postId, int page = 1, int pageSize = 10)
    {
        var comments = await _commentService.GetByPostIdAsync(page, pageSize, postId);
        return Ok(comments);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CommentCreateDto dto)
    {
        var userId = GetCurrentUserId();
        var comment = await _commentService.CreateAsync(dto, userId);
        return StatusCode(201, comment);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetCurrentUserId();
        var success = await _commentService.DeleteAsync(id, userId);
        if (!success) return NotFound();
        return NoContent();
    }
}