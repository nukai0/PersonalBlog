 namespace backend.DTOs.SubscriptionDto;

 public class AuthorDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? AvatarPath { get; set; }
    public int FollowersCount { get; set; }
    public bool IsFollowing { get; set; }
}