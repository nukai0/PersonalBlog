namespace backend.DTOs.PostDto;

public class PostResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;     
    public string? AuthorAvatar { get; set; }   
    public int CommentsCount { get; set; }     
    public int LikesCount { get; set; }     
}