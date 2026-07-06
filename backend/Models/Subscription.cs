namespace backend.Models;

public class Subscription
{
    public int Id { get; set; }
    public int SubscriberId { get; set; }
    public int AuthorId { get; set; }
    public DateTime CreatedAt { get; set; }
    public User Subscriber { get; set; } = null!;
    public User Author { get; set; } = null!;
}