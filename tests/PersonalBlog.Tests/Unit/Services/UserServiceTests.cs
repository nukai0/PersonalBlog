using backend.Data;
using backend.DTOs.UserDto;
using backend.Models;
using backend.Services.Subscriptions;
using backend.Services.Users;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Moq;
using PersonalBlog.Tests.Unit.Helpers;
using System;
using System.Threading.Tasks;
using Xunit;

namespace PersonalBlog.Tests.Unit.Services;

public class UserServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _webHostEnvironment;
     private readonly Mock<ISubscriptionService> _subscriptionServiceMock;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        
        // Для тестов используем пустой WebHostEnvironment
        _webHostEnvironment = new HostEnvironment();
        _subscriptionServiceMock = new Mock<ISubscriptionService>();

        _userService = new UserService(_context, _subscriptionServiceMock.Object, _webHostEnvironment);
    }

    [Fact]
    public async Task GetCurrentUserAsync_WithInvalidId_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => 
            _userService.GetCurrentUserAsync(999));
    }

    [Fact]
    public async Task GetCurrentUserAsync_WithValidId_ReturnsUser()
    {
        // Arrange
        var user = TestDataFactory.CreateUser(1, "testuser", "test@mail.com");
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Act
        var result = await _userService.GetCurrentUserAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("testuser", result.Username);
        Assert.Equal("test@mail.com", result.Email);
        Assert.Equal("user", result.Role);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}

// Вспомогательный класс для имитации IWebHostEnvironment
public class HostEnvironment : IWebHostEnvironment
{
    public string ApplicationName { get; set; } = "Test";
    public string EnvironmentName { get; set; } = "Test";
    public string ContentRootPath { get; set; } = Directory.GetCurrentDirectory();
    public string WebRootPath { get; set; } = Directory.GetCurrentDirectory();
    public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
}