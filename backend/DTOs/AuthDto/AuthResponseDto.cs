using backend.DTOs.UserDto;

namespace backend.DTOs.AuthDto;

public class AuthResponseDto
{
    public string Message { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public UserResponseDto User { get; set; } = new();
}