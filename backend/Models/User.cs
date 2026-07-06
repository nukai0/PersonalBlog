namespace backend.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? AvatarPath { get; set; }
    public ICollection<Post> Posts { get; set;} = [];
    public ICollection<Comment> Comments { get; set; } = [];
    public ICollection<PostLike> Likes { get; set; } = [];
    public ICollection<Subscription> Followers { get; set; } = [];
    public ICollection<Subscription> Following { get; set; } = [];
}