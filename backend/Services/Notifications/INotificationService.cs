using backend.DTOs.NotificationDto;

namespace backend.Services.Notifications;

public interface INotificationService
{
    Task NotifyFollowersAboutNewPostAsync(int postId, int authorId);
    Task NotifyAboutNewCommentAsync(int postId, int authorId);
    Task NotifyAboutNewFollowerAsync(int userId, int followerId);
    Task NotifyAboutPostLikeAsync(int postId, int userId);
    Task<List<NotificationResponseDto>> GetUserNotificationsAsync(int userId, int limit = 20);
    Task<int> GetUnreadCountAsync(int userId);
    Task MarkAsReadAsync(int notificationId);
    Task MarkAllAsReadAsync(int userId);
}