using AutoMapper;
using backend.Data;
using backend.DTOs.PostLikeDto;
using backend.Models;
using backend.Services.Notifications;
using backend.Services.Posts;
using Microsoft.EntityFrameworkCore;

namespace backend.Services.PostLikes;

public class PostLikeService : IPostLikeService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly INotificationService _notificationService;
    private readonly IPostService _postService;

    public PostLikeService (AppDbContext context, IMapper mapper, INotificationService notificationService, IPostService postService)
    {
        _context = context;
        _mapper = mapper;
        _notificationService = notificationService;
        _postService = postService;
    }
    
    public async Task<ToggleLikeResultDto> TogglePostLikeAsync(int postId, int userId)
    {
        // Проверка существования поста
        if (!await _postService.PostExistsAsync(postId))
            throw new KeyNotFoundException($"Post with id: {postId} not found");

        // Нельзя лайкнуть свой пост
        if (await _postService.UserOwnsPostAsync(postId, userId))
            throw new InvalidOperationException("Cannot like your own post");
        
        // Находим существующий лайк
        var existingLike = await _context.PostLikes
            .FirstOrDefaultAsync(l => l.PostId == postId && l.UserId == userId);

        if (existingLike != null)
        {
            _context.PostLikes.Remove(existingLike);
            await _context.SaveChangesAsync();

            return new ToggleLikeResultDto
            {
                Liked = false,
                LikesCount = await GetPostLikesCountAsync(postId)
            };
        }
        else
        {
            var like = new PostLike
            {
                PostId = postId,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.PostLikes.Add(like);
            await _context.SaveChangesAsync();

            await _notificationService.NotifyAboutPostLikeAsync(postId, userId);

            await _context.Entry(like)
                .Reference(l => l.User)
                .LoadAsync();
            
            return new ToggleLikeResultDto
            {
                Liked = true,
                LikesCount = await GetPostLikesCountAsync(postId),
                Like = _mapper.Map<PostLikeResponseDto>(like)
            };
        }
    }

    public async Task<int> GetPostLikesCountAsync(int postId)
    {
        return await _context.PostLikes
            .CountAsync(l => l.PostId == postId);
    }

    public async Task<bool> UserLikedPostAsync(int postId, int userId)
    {
        return await _context.PostLikes
            .AnyAsync(l => l.PostId == postId && l.UserId == userId);
    }

    public async Task<IEnumerable<PostLikeResponseDto>> GetPostLikesAsync(int postId)
    {
        var likes = await _context.PostLikes
            .Include(l => l.User)
            .Where(l => l.PostId == postId)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();

        return _mapper.Map<IEnumerable<PostLikeResponseDto>>(likes);
    }
}