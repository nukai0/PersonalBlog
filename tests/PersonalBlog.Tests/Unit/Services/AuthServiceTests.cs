using backend.Data;
using backend.DTOs.AuthDto;
using backend.Models;
using backend.Services.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using PersonalBlog.Tests.Unit.Helpers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace PersonalBlog.Tests.Unit.Services;

public class AuthServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);

        // Настраиваем IConfiguration
        var configData = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "SuperSecretKey123456789012345678901234567890123",
            ["Jwt:Issuer"] = "PersonalBlog",
            ["Jwt:Audience"] = "PersonalBlogUsers"
        };
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(configData)
            .Build();
        _configuration = config;

        _authService = new AuthService(_context, _configuration);
    }

    [Fact]
    public async Task RegisterAsync_WithEmptyUsername_ThrowsArgumentException()
    {
        // Arrange
        var dto = new RegisterDto { Username = "", Email = "test@mail.com", Password = "Password123!" };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _authService.RegisterAsync(dto));
    }

    [Fact]
    public async Task RegisterAsync_WithShortPassword_ThrowsArgumentException()
    {
        // Arrange
        var dto = new RegisterDto { Username = "user", Email = "test@mail.com", Password = "123" };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _authService.RegisterAsync(dto));
    }

    [Fact]
    public async Task RegisterAsync_WithExistingEmail_ThrowsArgumentException()
    {
        // Arrange
        var user = TestDataFactory.CreateUser(1, "user", "test@mail.com");
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var dto = new RegisterDto { Username = "user2", Email = "test@mail.com", Password = "Password123!" };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _authService.RegisterAsync(dto));
    }

    [Fact]
    public async Task RegisterAsync_WithValidData_CreatesUser()
    {
        // Arrange
        var dto = new RegisterDto { Username = "newuser", Email = "new@mail.com", Password = "Password123!" };

        // Act
        var result = await _authService.RegisterAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Registration is successful", result.Message);
        Assert.Equal("newuser", result.User.Username);
        Assert.Equal("new@mail.com", result.User.Email);
        Assert.Equal("user", result.User.Role);
        Assert.NotEmpty(result.Token);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}