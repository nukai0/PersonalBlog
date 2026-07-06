using AutoMapper;
using backend.Data;
using backend.DTOs.SubscriptionDto;
using backend.Mappings;
using backend.Models;
using backend.Services.Notifications;
using backend.Services.Subscriptions;
using Microsoft.EntityFrameworkCore;
using Moq;
using PersonalBlog.Tests.Unit.Helpers;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace PersonalBlog.Tests.Unit.Services;

public class SubscriptionServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly Mock<INotificationService> _notificationServiceMock;
    private readonly SubscriptionService _subscriptionService;

    public SubscriptionServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);

        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();

        _notificationServiceMock = new Mock<INotificationService>();

        _subscriptionService = new SubscriptionService(_context, _mapper, _notificationServiceMock.Object);
    }

    [Fact]
    public async Task FollowAsync_WithSameUser_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _subscriptionService.FollowAsync(1, 1));
    }

    [Fact]
    public async Task FollowAsync_AlreadyFollowing_ThrowsArgumentException()
    {
        // Arrange
        var subscription = TestDataFactory.CreateSubscription(1, 1, 2);
        _context.Subscriptions.Add(subscription);
        await _context.SaveChangesAsync();

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _subscriptionService.FollowAsync(1, 2));
    }

    [Fact]
    public async Task FollowAsync_Valid_ReturnsSubscription()
    {
        // Arrange
        var subscriber = TestDataFactory.CreateUser(1, "subscriber");
        var author = TestDataFactory.CreateUser(2, "author");
        _context.Users.AddRange(subscriber, author);
        await _context.SaveChangesAsync();

        // Act
        var result = await _subscriptionService.FollowAsync(1, 2);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.SubscriberId);
        Assert.Equal(2, result.AuthorId);
    }

    [Fact]
    public async Task UnfollowAsync_RemovesSubscription()
    {
        // Arrange
        var subscription = TestDataFactory.CreateSubscription(1, 1, 2);
        _context.Subscriptions.Add(subscription);
        await _context.SaveChangesAsync();

        // Act
        await _subscriptionService.UnfollowAsync(1, 2);

        // Assert
        var exists = await _context.Subscriptions.AnyAsync(s => 
            s.SubscriberId == 1 && s.AuthorId == 2);
        Assert.False(exists);
    }

    [Fact]
    public async Task GetFollowersCountAsync_ReturnsCorrectCount()
    {
        // Arrange
        _context.Subscriptions.AddRange(
            TestDataFactory.CreateSubscription(1, 1, 5),
            TestDataFactory.CreateSubscription(2, 2, 5),
            TestDataFactory.CreateSubscription(3, 3, 5)
        );
        await _context.SaveChangesAsync();

        // Act
        var count = await _subscriptionService.GetFollowersCountAsync(5);

        // Assert
        Assert.Equal(3, count);
    }

    [Fact]
    public async Task IsFollowingAsync_ReturnsTrue_WhenFollowing()
    {
        // Arrange
        var subscription = TestDataFactory.CreateSubscription(1, 1, 2);
        _context.Subscriptions.Add(subscription);
        await _context.SaveChangesAsync();

        // Act
        var result = await _subscriptionService.IsFollowingAsync(1, 2);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task IsFollowingAsync_ReturnsFalse_WhenNotFollowing()
    {
        // Act
        var result = await _subscriptionService.IsFollowingAsync(1, 2);

        // Assert
        Assert.False(result);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}