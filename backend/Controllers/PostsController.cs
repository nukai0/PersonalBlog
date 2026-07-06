using System.Security.Claims;
using backend.DTOs.PostDto;
using backend.Services.Elasticsearch;
using backend.Services.Posts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PostsController : ControllerBase
{
    private readonly IPostService _postService;
    private readonly IElasticsearchService _elasticsearchService;

    public PostsController(IPostService postService, IElasticsearchService elasticsearchService)
    {
        _postService = postService;
        _elasticsearchService = elasticsearchService;
    }

    private int GetCurrentUserId()
    {
        return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value); 
    }

    [HttpPost("sync-elasticsearch")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SyncElasticsearch()
    {
        var result = await _elasticsearchService.SyncAllPostsAsync();
        return Ok(result);
    }

    [HttpGet("search")]
    [AllowAnonymous]
    public async Task<IActionResult> Search(string query, int from, int size)
    {
        var results = await _elasticsearchService.SearchPostsAsync(query, from, size);
        return Ok(results);
    }

    [HttpGet]
    [AllowAnonymous] 
    public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10)
    {
        var posts = await _postService.GetAllAsync(page, pageSize);
        return Ok(posts);
    }

    [HttpGet("user/{userId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPostsByUser(int userId, int page = 1, int pageSize = 10)
    {
        var posts = await _postService.GetPostsByUserAsync(userId, page, pageSize);
        return Ok(posts);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var post = await _postService.GetByIdAsync(id);
        return Ok(post);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PostCreateDto dto)
    {
        var userId = GetCurrentUserId();
        var post = await _postService.CreateAsync(dto, userId);
        return CreatedAtAction(nameof(GetById), new { id = post.Id }, post);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] PostUpdateDto dto)
    {
        var userId = GetCurrentUserId();
        var isAdmin = User.IsInRole("Admin");
        var post = await _postService.UpdateAsync(id, dto, userId, isAdmin);
        return Ok(post);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetCurrentUserId();
        var isAdmin = User.IsInRole("Admin");
        var success = await _postService.DeleteAsync(id, userId, isAdmin);
        if (!success) return NotFound();
        return NoContent();
    }
}