namespace backend.DTOs.CommentDto;

public class CommentCreateDto
{
    public int PostId { get; set; }
    public string Text { get; set; } = string.Empty;
}