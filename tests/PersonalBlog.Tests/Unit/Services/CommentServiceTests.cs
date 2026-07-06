using AutoMapper;
using backend.Data;
using backend.DTOs.CommentDto;
using backend.Mappings;
using backend.Models;
using backend.Services.Comments;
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

public class CommentServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly Mock<INotificationService> _notificationServiceMock;
    private readonly Mock<IElasticsearchService> _elasticsearchServiceMock;
    private readonly CommentService _commentService;
    private readonly PostService _postService;

    public CommentServiceTests()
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
        _commentService = new CommentService(_context, _mapper, _notificationServiceMock.Object, _postService);
    }

    [Fact]
    public async Task CreateAsync_WithEmptyText_ThrowsArgumentException()
    {
        // Arrange
        var dto = new CommentCreateDto { PostId = 1, Text = "" };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _commentService.CreateAsync(dto, 1));
    }

    [Fact]
    public async Task CreateAsync_WithValidData_CreatesComment()
    {
        // Arrange
        var post = TestDataFactory.CreatePost(1, 1);
        _context.Posts.Add(post);
        await _context.SaveChangesAsync();

        var dto = new CommentCreateDto { PostId = 1, Text = "Great post!" };

        // Act
        var result = await _commentService.CreateAsync(dto, 2);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Great post!", result.Text);
        Assert.Equal(2, result.UserId);
        Assert.Equal(1, result.PostId);
    }

    [Fact]
    public async Task CreateAsync_WithNonExistentPost_ThrowsKeyNotFoundException()
    {
        // Arrange
        var dto = new CommentCreateDto { PostId = 999, Text = "Comment" };

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _commentService.CreateAsync(dto, 1));
    }

    [Fact]
    public async Task DeleteAsync_WithUnauthorizedUser_ReturnsFalse()
    {
        // Arrange
        var comment = TestDataFactory.CreateComment(1, 1, 2, "Comment");
        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        // Act
        var result = await _commentService.DeleteAsync(1, 3);

        // Assert
        Assert.False(result);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}