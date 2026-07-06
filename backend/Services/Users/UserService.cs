using backend.Data;
using backend.DTOs.UserDto;
using backend.Services.Subscriptions;

namespace backend.Services.Users;

public class UserService : IUserService
{
    private readonly AppDbContext _context;
    private readonly ISubscriptionService _subscriptionService;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public UserService(AppDbContext context, ISubscriptionService subscriptionService, IWebHostEnvironment webHostEnvironment)
    {
        _context = context;
        _subscriptionService = subscriptionService;
        _webHostEnvironment = webHostEnvironment;
    }

    public async Task<string> UploadAvatarAsync(int userId, IFormFile file)
    {
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp"};

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
            throw new ArgumentException("Only images are allowed (jpg, jpeg, png, gif, webp)");
        
        if (file.Length > 2 * 1024 * 1024)
            throw new ArgumentException("Maximum file size 2MB");

        var webRootPath = _webHostEnvironment.WebRootPath;
        if (string.IsNullOrEmpty(webRootPath))
        {
            webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            if (!Directory.Exists(webRootPath))
                Directory.CreateDirectory(webRootPath);
        }

        var uploadsFolder = Path.Combine(webRootPath, "uploads", "avatars");
        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        var user = await _context.Users.FindAsync(userId) 
        ?? throw new KeyNotFoundException("User not found");

        if (!string.IsNullOrEmpty(user.AvatarPath))
        {
            var oldPath = Path.Combine(webRootPath, user.AvatarPath.TrimStart('/'));
            if (File.Exists(oldPath))
                File.Delete(oldPath);
        }

        var fileName = $"{userId}_{DateTime.Now.Ticks}{extension}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var avatarPath = $"/uploads/avatars/{fileName}";
        user.AvatarPath = avatarPath;
        await _context.SaveChangesAsync();

        return avatarPath;
    }

    public async Task DeleteAvatarAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null || string.IsNullOrEmpty(user.AvatarPath))
            return;

        var webRootPath = _webHostEnvironment.WebRootPath;
        if (string.IsNullOrEmpty(webRootPath))
            webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

        var fullPath = Path.Combine(webRootPath, user.AvatarPath.TrimStart('/'));
        if (File.Exists(fullPath))
            File.Delete(fullPath);

        user.AvatarPath = null;
        await _context.SaveChangesAsync();
    }

    public async Task<UserResponseDto> GetCurrentUserAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId) 
        ?? throw new KeyNotFoundException("User not found");

        return new UserResponseDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            AvatarPath = user.AvatarPath
        };
    }

    public async Task<ProfileResponseDto> GetUserProfileAsync(int userId, int currentUserId)
    {
        var user = await _context.Users.FindAsync(userId) 
        ?? throw new KeyNotFoundException("User not found");

        var followersCount = await _subscriptionService.GetFollowersCountAsync(userId);
        var followingCount = await _subscriptionService.GetFollowingCountAsync(userId);
        var isFollowing = await _subscriptionService.IsFollowingAsync(currentUserId, userId);

        return new ProfileResponseDto
        {
            Id = user.Id,
            Username = user.Username,
            AvatarPath = user.AvatarPath,
            FollowersCount = followersCount,
            FollowingCount = followingCount,
            IsFollowing = isFollowing
        };
    }
}