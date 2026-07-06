namespace backend.DTOs.PostLikeDto;

public class ToggleLikeResultDto
{
    public bool Liked { get; set; }
    public int LikesCount { get; set; }
    public PostLikeResponseDto? Like { get; set; }
}