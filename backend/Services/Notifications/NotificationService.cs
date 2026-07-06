using backend.Data;
using backend.DTOs.NotificationDto;
using backend.Helpers;
using Microsoft.EntityFrameworkCore;

namespace backend.Services.Notifications;

public class NotificationService : INotificationService
{
    private readonly AppDbContext _context;

    public NotificationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task NotifyFollowersAboutNewPostAsync(int postId, int authorId)
    {
        var post = await _context.Posts
            .Include(p => p.Author)
            .FirstOrDefaultAsync(p => p.Id == postId)
            ?? throw new KeyNotFoundException($"Post with id: {postId} not found");

        var followers = await _context.Subscriptions
            .Where(s => s.AuthorId == authorId)
            .Select(s => s.SubscriberId)
            .ToListAsync();

        if (followers.Count == 0) return;

        var notifications = followers.Select(followerId =>
            NotificationFactory.CreateNewPost(
                followerId,
                authorId,
                postId,
                post.Author.Username,
                post.Title
            )
        );

        _context.Notifications.AddRange(notifications);
        await _context.SaveChangesAsync();
    }

    public async Task NotifyAboutNewCommentAsync(int postId, int authorId)
    {
        var post = await _context.Posts
            .Include(p => p.Author)
            .FirstOrDefaultAsync(p => p.Id == postId)
            ?? throw new KeyNotFoundException($"Post with id: {postId} not found");

        var commentAuthor = await _context.Users.FindAsync(authorId)
            ?? throw new KeyNotFoundException($"Author with id: {authorId} not found");

        if (post.AuthorId == authorId) return;

        var notification = NotificationFactory.CreateNewComment(
            post.AuthorId,
            authorId,
            postId,
            commentAuthor.Username,
            post.Title
        );

        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();
    }

    public async Task NotifyAboutNewFollowerAsync(int userId, int followerId)
    {
        var user = await _context.Users.FindAsync(userId)
            ?? throw new KeyNotFoundException($"User with id: {userId} not found");

        var follower = await _context.Users.FindAsync(followerId)
            ?? throw new KeyNotFoundException($"Follower with id: {followerId} not found");

        var notification = NotificationFactory.CreateNewFollower(
            userId,
            followerId,
            follower.Username
        );

        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();
    }

    public async Task NotifyAboutPostLikeAsync(int postId, int userId)
    {
        var post = await _context.Posts
            .Include(p => p.Author)
            .FirstOrDefaultAsync(p => p.Id == postId)
            ?? throw new KeyNotFoundException($"Post with id: {postId} not found");
        
        var liker = await _context.Users.FindAsync(userId)
            ?? throw new KeyNotFoundException($"User with id: {userId} not found");

        if (post.AuthorId == userId) return;

        var notification = NotificationFactory.CreatePostLiked(
            post.AuthorId,
            userId,
            postId,
            liker.Username,
            post.Title
        );

        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();
    }

    public async Task<List<NotificationResponseDto>> GetUserNotificationsAsync(int userId, int limit = 20)
    {
        var notifications = await _context.Notifications
            .Include(n => n.Actor)
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(limit)
            .ToListAsync();

        return notifications.Select(n =>
        {
            var url = n.Type switch
            {
                NotificationTypes.NewPost => $"/frontend/post.html?id={n.TargetId}",
                NotificationTypes.NewComment => $"/frontend/post.html?id={n.TargetId}",
                NotificationTypes.NewFollower => $"/frontend/profile.html?userId={n.TargetId}",
                NotificationTypes.PostLiked => $"/frontend/post.html?id={n.TargetId}",
                _ => "#"
            };
            return NotificationFactory.ToDto(n, url);
        }).ToList();
    }

    public async Task<int> GetUnreadCountAsync(int userId)
    {
        return await _context.Notifications
            .CountAsync(n => n.UserId == userId && !n.IsRead);
    }

    public async Task MarkAsReadAsync(int notificationId)
    {
        var notification = await _context.Notifications.FindAsync(notificationId)
            ?? throw new KeyNotFoundException($"Notification with id: {notificationId} not found");

        notification.IsRead = true;
        await _context.SaveChangesAsync();
    }

    public async Task MarkAllAsReadAsync(int userId)
    {
        var notifications = await _context.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync();

        foreach (var n in notifications) n.IsRead = true;

        await _context.SaveChangesAsync();
    }
}