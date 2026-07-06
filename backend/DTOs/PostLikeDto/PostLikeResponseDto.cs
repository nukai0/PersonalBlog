namespace backend.DTOs.PostLikeDto;

public class PostLikeResponseDto
{
    public int PostId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}