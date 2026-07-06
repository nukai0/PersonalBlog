namespace backend.Models;

public class Notification
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int ActorId { get; set; }
    public User Actor { get; set; } = null!;
    public string Type { get; set; } = string.Empty;
    public int TargetId { get; set; }
    public string ActorName { get; set; } = string.Empty;
    public string TargetTitle { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}