using backend.DTOs;
using backend.DTOs.CommentDto;

namespace backend.Services.Comments;

public interface ICommentService
{
    Task<PagedResponseDto<CommentResponseDto>> GetByPostIdAsync(int page, int pageSize, int postId);
    Task<CommentResponseDto> CreateAsync(CommentCreateDto dto, int userId);
    Task<bool> DeleteAsync(int id, int userId);
}