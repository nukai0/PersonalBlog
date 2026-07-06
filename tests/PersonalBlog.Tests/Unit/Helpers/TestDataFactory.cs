using backend.Models;
using Elastic.Clients.Elasticsearch;

namespace PersonalBlog.Tests.Unit.Helpers;

public static class TestDataFactory
{
    public static Post CreatePost(int id = 1, int authorId = 1, string title = "Test Post", string content = "Test Content")
    {
        return new Post
        {
            Id = id,
            Title = title,
            Content = content,
            CreatedAt = DateTime.UtcNow,
            AuthorId = authorId,
            Author = CreateUser(authorId, "Author" + authorId),
            Comments = [],
            Likes = []
        };
    }

    public static User CreateUser(int id = 1, string username = "testuser", string email = "test@mail.com")
    {
        return new User
        {
            Id = id,
            Username = username,
            Email = email,
            Role = "user",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            Posts = [],
            Comments = [],
            Likes = [],
            Followers = [],
            Following = []
        };
    }

    public static Comment CreateComment(int id = 1, int postId = 1, int userId = 1, string text = "Test comment")
    {
        return new Comment
        {
            Id = id,
            PostId = postId,
            UserId = userId,
            Text = text,
            CreatedAt = DateTime.UtcNow,
            User = CreateUser(userId)
        };
    }

    public static Subscription CreateSubscription(int id, int subscriberId = 1, int authorId = 2)
    {
        return new Subscription
        {
            Id = id,
            SubscriberId = subscriberId,
            AuthorId = authorId,
            CreatedAt = DateTime.UtcNow
        };
    }
}