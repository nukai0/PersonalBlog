using backend.DTOs;
using backend.DTOs.PostDto;

namespace backend.Services.Posts;

public interface IPostService
{
    Task<PagedResponseDto<PostResponseDto>> GetAllAsync(int page, int pageSize);
    Task<PagedResponseDto<PostResponseDto>> GetPostsByUserAsync(int userId, int page, int pageSize);
    Task<PostResponseDto> GetByIdAsync(int id);
    Task<PostResponseDto> CreateAsync(PostCreateDto dto, int authorId);
    Task<PostResponseDto> UpdateAsync(int id, PostUpdateDto dto, int currentUserId, bool isAdmin);
    Task<bool> DeleteAsync(int id, int currentUserId, bool isAdmin);
    Task<bool> UserOwnsPostAsync(int postId, int userId);
    Task<bool> PostExistsAsync(int postId);
}