using backend.DTOs.SubscriptionDto;

namespace backend.Services.Subscriptions;

public interface ISubscriptionService
{
    Task<bool> IsFollowingAsync(int subscriberId, int authorId);
    Task<SubscriptionResponseDto> FollowAsync(int subscriberId, int authorId);
    Task UnfollowAsync(int subscriberId, int authorId);
    Task<int> GetFollowersCountAsync(int authorId);
    Task<int> GetFollowingCountAsync(int userId);
    Task<List<AuthorDto>> GetFollowingForUserAsync(int userId, int page, int pageSize, int currentUserId);
    Task<List<AuthorDto>> GetFollowersForUserAsync(int userId, int page, int pageSize, int currentUserId);
}