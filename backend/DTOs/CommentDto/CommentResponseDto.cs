namespace backend.DTOs.CommentDto;

public class CommentResponseDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string? AuthorAvatar { get; set; }    
    public int UserId { get; set; }          
    public int PostId { get; set; }
}