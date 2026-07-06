using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using backend.Data;
using backend.DTOs.AuthDto;
using backend.DTOs.UserDto;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace backend.Services.Auth;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        // Проверка имени
        if (string.IsNullOrWhiteSpace(dto.Username))
            throw new ArgumentException("Username is required");

        if (dto.Username.Length < 4)
            throw new ArgumentException("Username must be at least 4 characters");

        // Проверка почты
        if (!IsValidEmail(dto.Email))
            throw new ArgumentException("Invalid email format");

        // Проверка пароля
        if (string.IsNullOrWhiteSpace(dto.Password))
            throw new ArgumentException("Password is required");

        if (dto.Password.Length < 8)
            throw new ArgumentException("Password must be at least 8 characters");
        
        // Проверка, существует ли такой пользователь с почтой
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == dto.Email);
        
        if (existingUser != null)
            throw new InvalidOperationException("User with this email already exists");

        string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = passwordHash,
            Role = "user"
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var token = GenerateJwtToken(user);

        return new AuthResponseDto
        {
            Message = "Registration is successful",
            Token = token,
            User = new UserResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                AvatarPath = user.AvatarPath
            }
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        // Проверка почты
        if (!IsValidEmail(dto.Email))
            throw new ArgumentException("Invalid email format");

        // Проверка пароля
        if (string.IsNullOrWhiteSpace(dto.Password))
            throw new ArgumentException("Password is required");

        // Проверка на существование пользователя с такой почтой
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == dto.Email) 
            ?? throw new UnauthorizedAccessException("Invalid email or password");
            
        // Проверка на совпадение паролей
        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
        if (!isPasswordValid)
            throw new UnauthorizedAccessException("Invalid email or password");

        var token = GenerateJwtToken(user);

        return new AuthResponseDto
        {
            Message = "Login successful",
            Token = token,
            User = new UserResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                AvatarPath = user.AvatarPath
            }
        };
    }

    private string GenerateJwtToken(User user)
    {
        var jwtKey = _configuration["Jwt:Key"]!;
        var jwtIssuer = _configuration["Jwt:Issuer"];
        var jwtAudience = _configuration["Jwt:Audience"];

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role), 
            new Claim("id", user.Id.ToString()), 
            new Claim("username", user.Username)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.Now.AddDays(7), 
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}