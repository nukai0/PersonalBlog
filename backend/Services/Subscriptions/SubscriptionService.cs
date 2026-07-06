using AutoMapper;
using backend.Data;
using backend.DTOs.SubscriptionDto;
using backend.Models;
using backend.Services.Notifications;
using Microsoft.EntityFrameworkCore;

namespace backend.Services.Subscriptions;

public class SubscriptionService : ISubscriptionService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly INotificationService _notificationService;

    public SubscriptionService(AppDbContext context, IMapper mapper, INotificationService notificationService)
    {
        _context = context;
        _mapper = mapper;
        _notificationService = notificationService;
    }

    public async Task<bool> IsFollowingAsync(int subscriberId, int authorId)
    {
        return await _context.Subscriptions
            .AnyAsync(s => s.SubscriberId == subscriberId && s.AuthorId == authorId);
    }

    public async Task<SubscriptionResponseDto> FollowAsync(int subscriberId, int authorId)
    {
        // Нельзя подписаться на себя
        if (subscriberId == authorId)
            throw new InvalidOperationException("Cannot follow yourself");

        // Подписан ли уже
        if (await IsFollowingAsync(subscriberId, authorId))
            throw new InvalidOperationException("already following");

        var subscription = new Subscription
        {
            SubscriberId = subscriberId,
            AuthorId = authorId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Subscriptions.Add(subscription);
        await _context.SaveChangesAsync();

        await _notificationService.NotifyAboutNewFollowerAsync(authorId, subscriberId);

        var createdSubscription = await _context.Subscriptions
            .Include(s => s.Subscriber)
            .Include(s => s.Author)
            .FirstOrDefaultAsync(s => s.Id == subscription.Id);

        return _mapper.Map<SubscriptionResponseDto>(createdSubscription);
    }

    public async Task UnfollowAsync(int subscriberId, int authorId)
    {
        var subscription = await _context.Subscriptions
            .FirstOrDefaultAsync(s => s.SubscriberId == subscriberId && s.AuthorId == authorId)
            ?? throw new KeyNotFoundException("Subscription not found");

        _context.Subscriptions.Remove(subscription);
        await _context.SaveChangesAsync();
    }

    public async Task<int> GetFollowersCountAsync(int authorId)
    {
        return await _context.Subscriptions
            .CountAsync(s => s.AuthorId == authorId);
    }

    public async Task<int> GetFollowingCountAsync(int userId)
    {
        return await _context.Subscriptions
            .CountAsync(s => s.SubscriberId == userId);
    }

    public async Task<List<AuthorDto>> GetFollowingForUserAsync(int userId, int page, int pageSize, int currentUserId)
    {
        var subscriptions = await _context.Subscriptions
            .Where(s => s.SubscriberId == userId)
            .Include(s => s.Author)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var authors = new List<AuthorDto>();
        foreach (var sub in subscriptions)
        {
            authors.Add(new AuthorDto
            {
                Id = sub.Author.Id,
                Username = sub.Author.Username,
                AvatarPath = sub.Author.AvatarPath,
                FollowersCount = await GetFollowersCountAsync(sub.Author.Id),
                IsFollowing = await IsFollowingAsync(currentUserId, sub.Author.Id)
            });
        }

        return authors;
    }

    public async Task<List<AuthorDto>> GetFollowersForUserAsync(int userId, int page, int pageSize, int currentUserId)
    {
        var subscriptions = await _context.Subscriptions
            .Where(s => s.AuthorId == userId)
            .Include(s => s.Subscriber)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var followers = new List<AuthorDto>();
        foreach(var sub in subscriptions)
        {
            followers.Add(new AuthorDto
            {
                Id = sub.Subscriber.Id,
                Username = sub.Subscriber.Username,
                AvatarPath = sub.Subscriber.AvatarPath,
                FollowersCount = await GetFollowersCountAsync(sub.Subscriber.Id),
                IsFollowing = await IsFollowingAsync(currentUserId, sub.Subscriber.Id)
            });
        }

        return followers;
    }
}