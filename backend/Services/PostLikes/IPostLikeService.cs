using backend.DTOs.PostLikeDto;

namespace backend.Services.PostLikes;

public interface IPostLikeService
{
    Task<ToggleLikeResultDto> TogglePostLikeAsync(int postId, int userId);
    Task<int> GetPostLikesCountAsync(int postId);
    Task<bool> UserLikedPostAsync(int postId, int userId);
    Task<IEnumerable<PostLikeResponseDto>> GetPostLikesAsync(int postId);
}