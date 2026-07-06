using AutoMapper;
using backend.Data;
using backend.DTOs.PostDto;
using backend.Mappings;
using backend.Models;
using backend.Services.Elasticsearch;
using backend.Services.Notifications;
using backend.Services.Posts;
using Microsoft.EntityFrameworkCore;
using Moq;
using PersonalBlog.Tests.Unit.Helpers;
using System;
using System.Threading.Tasks;
using Xunit;

namespace PersonalBlog.Tests.Unit.Services;

public class PostServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly Mock<INotificationService> _notificationServiceMock;
    private readonly Mock<IElasticsearchService> _elasticsearchServiceMock;
    private readonly PostService _postService;

    public PostServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);

        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();

        _notificationServiceMock = new Mock<INotificationService>();
        _elasticsearchServiceMock = new Mock<IElasticsearchService>();

        _postService = new PostService(_context, _mapper, _notificationServiceMock.Object, _elasticsearchServiceMock.Object);
    }

    [Fact]
    public async Task CreateAsync_WithEmptyTitle_ThrowsArgumentException()
    {
        // Arrange
        var dto = new PostCreateDto { Title = "", Content = "Content" };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _postService.CreateAsync(dto, 1));
    }

    [Fact]
    public async Task CreateAsync_WithEmptyContent_ThrowsArgumentException()
    {
        // Arrange
        var dto = new PostCreateDto { Title = "Title", Content = "" };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _postService.CreateAsync(dto, 1));
    }

    [Fact]
    public async Task CreateAsync_WithValidData_CreatesPost()
    {
        // Arrange
        var dto = new PostCreateDto { Title = "New Post", Content = "New Content" };
        var author = TestDataFactory.CreateUser(1, "author");
        _context.Users.Add(author);
        await _context.SaveChangesAsync();

        // Act
        var result = await _postService.CreateAsync(dto, 1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New Post", result.Title);
        Assert.Equal("New Content", result.Content);
        Assert.Equal(1, result.AuthorId);
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ThrowsKeyNotFoundException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _postService.GetByIdAsync(999));
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsPost()
    {
        // Arrange
        var post = TestDataFactory.CreatePost(1, 1, "Test Title", "Test Content");
        _context.Posts.Add(post);
        await _context.SaveChangesAsync();

        // Act
        var result = await _postService.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Title", result.Title);
        Assert.Equal("Test Content", result.Content);
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _postService.DeleteAsync(999, 1, false));
    }

    [Fact]
    public async Task DeleteAsync_WithUnauthorizedUser_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        var post = TestDataFactory.CreatePost(1, 2, "Test", "Content");
        _context.Posts.Add(post);
        await _context.SaveChangesAsync();

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _postService.DeleteAsync(1, 1, false));
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}