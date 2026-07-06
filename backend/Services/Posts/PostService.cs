using AutoMapper;
using backend.Data;
using backend.Documents;
using backend.DTOs;
using backend.DTOs.PostDto;
using backend.Models;
using backend.Services.Elasticsearch;
using backend.Services.Notifications;
using Microsoft.EntityFrameworkCore;


namespace backend.Services.Posts;

public class PostService : IPostService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly INotificationService _notificationService;
    private readonly IElasticsearchService _elasticsearchService;

    public PostService(AppDbContext context, IMapper mapper, INotificationService notificationService, IElasticsearchService elasticsearchService)
    {
        _context = context;
        _mapper = mapper;
        _notificationService = notificationService;
        _elasticsearchService = elasticsearchService;
    }

    public async Task<PagedResponseDto<PostResponseDto>> GetAllAsync(int page, int pageSize)
    {
        var posts = _context.Posts.AsQueryable();

        posts = posts.OrderByDescending(p => p.CreatedAt);

        int totalCount = await posts.CountAsync();

        var items = await posts
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(post => new PostResponseDto
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                CreatedAt = post.CreatedAt,
                AuthorId = post.Author.Id,
                AuthorAvatar = post.Author.AvatarPath,
                AuthorName = post.Author.Username,
                LikesCount = post.Likes.Count,
                CommentsCount = post.Comments.Count 
            })
            .ToListAsync();

        return new PagedResponseDto<PostResponseDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<PagedResponseDto<PostResponseDto>> GetPostsByUserAsync(int userId, int page, int pageSize)
    {
        var posts = _context.Posts
            .Where(p => p.AuthorId == userId)
            .OrderByDescending(p => p.CreatedAt);

        var totalCount = await posts.CountAsync();

        var items = await posts
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(post => new PostResponseDto
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                CreatedAt = post.CreatedAt,
                AuthorId = post.Author.Id,
                AuthorName = post.Author.Username,
                AuthorAvatar = post.Author.AvatarPath,
                CommentsCount = post.Comments.Count,
                LikesCount = post.Likes.Count
            })
            .ToListAsync();
        
        return new PagedResponseDto<PostResponseDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            Items = items
        };
    }

    public async Task<PostResponseDto> GetByIdAsync(int id)
    {
        var post = await _context.Posts
            .Include(p => p.Author)
            .Include(p => p.Likes)
            .Include(p => p.Comments)
            .FirstOrDefaultAsync(p => p.Id == id) 
            ?? throw new KeyNotFoundException($"Post with id: {id} not found");

        return _mapper.Map<PostResponseDto>(post);
    }

    public async Task<PostResponseDto> CreateAsync(PostCreateDto dto, int authorId)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Title is required");

        if (string.IsNullOrWhiteSpace(dto.Content))
            throw new ArgumentException("Content is required");

        var post = _mapper.Map<Post>(dto);
        post.AuthorId = authorId;
        post.CreatedAt = DateTime.UtcNow;

        _context.Posts.Add(post);
        await _context.SaveChangesAsync();

        await _notificationService.NotifyFollowersAboutNewPostAsync(post.Id, authorId);

        var postDocument = _mapper.Map<PostDocument>(post);
        await _elasticsearchService.IndexPostAsync(postDocument);

        var postWithAuthor = await _context.Posts
            .Include(p => p.Author)
            .FirstAsync(p => p.Id == post.Id);

        return _mapper.Map<PostResponseDto>(postWithAuthor);
    }

    public async Task<PostResponseDto> UpdateAsync(int id, PostUpdateDto dto, int currentUserId, bool isAdmin)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Title is required");

        if (string.IsNullOrWhiteSpace(dto.Content))
            throw new ArgumentException("Content is required");

        var post = await _context.Posts.FindAsync(id) 
        ?? throw new KeyNotFoundException($"Post with id: {id} not found");

        if (!isAdmin && post.AuthorId != currentUserId)
            throw new UnauthorizedAccessException("You can edit only your own posts");

        _mapper.Map(dto, post);
        await _context.SaveChangesAsync();

        var postDocument = _mapper.Map<PostDocument>(post);
        await _elasticsearchService.IndexPostAsync(postDocument);

        var postWithAuthor = await _context.Posts
            .Include(p => p.Author)
            .FirstAsync(p => p.Id == id);
         
        return _mapper.Map<PostResponseDto>(postWithAuthor);
    }

    public async Task<bool> DeleteAsync(int id, int currentUserId, bool isAdmin)
    {
        var post = await _context.Posts.FindAsync(id) 
        ?? throw new KeyNotFoundException($"Post with id: {id} not found");

        if (!isAdmin && post.AuthorId != currentUserId)
            throw new UnauthorizedAccessException("You can delete only your own posts");

        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();

        await _elasticsearchService.DeletePostAsync(id);

        return true;
    }

    public async Task<bool> UserOwnsPostAsync(int postId, int userId)
    {
        return await _context.Posts
            .AnyAsync(p => p.Id == postId && p.AuthorId == userId);
    }

    public async Task<bool> PostExistsAsync(int postId)
    {
        return await _context.Posts
            .AnyAsync(p => p.Id == postId);
    }
}