namespace backend.DTOs.NotificationDto;

public class NotificationResponseDto
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public int ActorId { get; set; }
    public string ActorName { get; set; } = string.Empty;
    public string ActorAvatar { get; set; } = string.Empty;
    public int TargetId { get; set; }
    public string TargetTitle { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}