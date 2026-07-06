using backend.Helpers;
using backend.DTOs.NotificationDto;
using backend.Models;

namespace backend.Services.Notifications;

public static class NotificationFactory
{
    public static Notification CreateNewPost(int userId, int actorId, int postId, string actorName, string postTitle)
    {
        return new Notification
        {
            UserId = userId,
            ActorId = actorId,
            Type = NotificationTypes.NewPost,
            TargetId = postId,
            ActorName = actorName,
            TargetTitle = postTitle,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static Notification CreateNewComment(int userId, int actorId, int postId, string actorName, string postTitle)
    {
        return new Notification
        {
            UserId = userId,
            ActorId = actorId,
            Type = NotificationTypes.NewComment,
            TargetId = postId,
            ActorName = actorName,
            TargetTitle = postTitle,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static Notification CreateNewFollower(int userId, int actorId, string actorName)
    {
        return new Notification
        {
            UserId = userId,
            ActorId = actorId,
            Type = NotificationTypes.NewFollower,
            TargetId = actorId,
            ActorName = actorName,
            TargetTitle = actorName,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static Notification CreatePostLiked(int userId, int actorId, int postId, string actorName, string postTitle)
    {
        return new Notification
        {
            UserId = userId,
            ActorId = actorId,
            Type = NotificationTypes.PostLiked,
            TargetId = postId,
            ActorName = actorName,
            TargetTitle = postTitle,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static NotificationResponseDto ToDto(Notification notification, string url)
    {
        return new NotificationResponseDto
        {
            Id = notification.Id,
            Type = notification.Type,
            ActorId = notification.ActorId,
            ActorName = notification.ActorName ?? "Unknown",
            ActorAvatar = notification.Actor?.AvatarPath ?? "",
            TargetId = notification.TargetId,
            TargetTitle = notification.TargetTitle,
            Url = url,
            IsRead = notification.IsRead,
            CreatedAt = notification.CreatedAt
        };
    }
}