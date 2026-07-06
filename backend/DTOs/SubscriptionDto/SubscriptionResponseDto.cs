namespace backend.DTOs.SubscriptionDto;

public class SubscriptionResponseDto
{
    public int Id { get; set; }
    public int SubscriberId { get; set; }
    public string SubscriberName { get; set; } = string.Empty;
    public string? SubscriberAvatar { get; set; } 
    public int AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string? AuthorAvatar { get; set; }
    public DateTime CreatedAt { get; set; }
}