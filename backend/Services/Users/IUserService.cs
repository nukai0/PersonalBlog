using backend.DTOs.UserDto;

namespace backend.Services.Users;

public interface IUserService
{
    Task<string> UploadAvatarAsync(int userId, IFormFile file);
    Task DeleteAvatarAsync(int userId);
    Task<UserResponseDto> GetCurrentUserAsync(int userId);
    Task<ProfileResponseDto> GetUserProfileAsync(int userId, int currentUserId);
}