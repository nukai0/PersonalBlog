using AutoMapper;
using backend.Data;
using backend.DTOs;
using backend.DTOs.CommentDto;
using backend.Models;
using backend.Services.Notifications;
using backend.Services.Posts;
using Microsoft.EntityFrameworkCore;

namespace backend.Services.Comments;

public class CommentService : ICommentService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly INotificationService _notificationService;
    private readonly IPostService _postService;

    public CommentService(AppDbContext context, IMapper mapper, INotificationService notificationService, IPostService postService)
    {
        _context = context;
        _mapper = mapper;
        _notificationService = notificationService;
        _postService = postService;
    }

    public async Task<PagedResponseDto<CommentResponseDto>> GetByPostIdAsync(int page, int pageSize, int postId)
    {
        if (!await _postService.PostExistsAsync(postId))
            throw new KeyNotFoundException($"Post with id: {postId} not found");

        var comments = _context.Comments
            .Where(c => c.PostId == postId)
            .OrderBy(c => c.CreatedAt);

        var totalCount = await comments.CountAsync();

        var items = await comments
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(c => c.User)
            .Select(comment => _mapper.Map<CommentResponseDto>(comment))
            .ToListAsync();

        return new PagedResponseDto<CommentResponseDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<CommentResponseDto> CreateAsync(CommentCreateDto dto, int userId)
    {
        if (string.IsNullOrWhiteSpace(dto.Text))
            throw new ArgumentException("Text can't be null");

        if (dto.Text.Length > 1000)
            throw new ArgumentException("Comment can't be longer 1000 symbols");
        
        if (!await _postService.PostExistsAsync(dto.PostId))
            throw new KeyNotFoundException($"Post with id: {dto.PostId} not found");

        var comment = _mapper.Map<Comment>(dto);
        comment.UserId = userId;
        comment.CreatedAt = DateTime.UtcNow;

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        await _notificationService.NotifyAboutNewCommentAsync(dto.PostId, userId);

        await _context.Entry(comment)
            .Reference(c => c.User)
            .LoadAsync();

        return _mapper.Map<CommentResponseDto>(comment);
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment == null)
            return false;

        var isCommentOwner = comment.UserId == userId;
        var isPostOwner = await _postService.UserOwnsPostAsync(comment.PostId, userId);

        if (!isCommentOwner && !isPostOwner)
            return false;
        
        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();
        return true;
    }
}