using backend.Data;
using backend.DTOs.PostDto;
using backend.Services.Elasticsearch;
using backend.Services.Notifications;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace PersonalBlog.Tests.Integration;

public class ApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ApiTests(WebApplicationFactory<Program> factory)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.Test.json", optional: false)
            .Build();

        var testConnectionString = config.GetConnectionString("DefaultConnection");

        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var descriptors = services
                    .Where(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                                d.ServiceType == typeof(DbContextOptions))
                    .ToList();

                foreach (var descriptor in descriptors)
                    services.Remove(descriptor);

                var providerDescriptors = services
                    .Where(d => d.ServiceType.FullName?.Contains("EntityFrameworkCore") == true)
                    .ToList();

                foreach (var descriptor in providerDescriptors)
                    services.Remove(descriptor);

                services.AddDbContext<AppDbContext>(options =>
                    options.UseNpgsql(testConnectionString));

                services.Configure<Microsoft.AspNetCore.Authorization.AuthorizationOptions>(options =>
                {
                    options.DefaultPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
                        .RequireAssertion(_ => true)
                        .Build();
                });

                var elasticDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IElasticsearchService));
                if (elasticDescriptor != null)
                    services.Remove(elasticDescriptor);

                var notificationDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(INotificationService));
                if (notificationDescriptor != null)
                    services.Remove(notificationDescriptor);

                services.AddScoped(_ => new Mock<IElasticsearchService>().Object);
                services.AddScoped(_ => new Mock<INotificationService>().Object);
            });
        });
    }

    [Fact]
    public async Task CreatePost_WithValidData_ReturnsCreated() // Для работы теста нужно в PostsController методе GetCurrentUserId возврщать 1, ИНАЧЕ РАБОТАТЬ НЕ БУДЕТ!!!!
    {
        // Arrange
        var client = _factory.CreateClient();

        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();

        var user = new backend.Models.User
        {
            Id = 1,
            Username = "testuser",
            Email = "test@mail.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            Role = "user"
        };
        context.Users.Add(user);
        await context.SaveChangesAsync();

        var dto = new PostCreateDto { Title = "Integration Test", Content = "Integration Content" };

        // Act
        var response = await client.PostAsJsonAsync("/api/posts", dto);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task GetPosts_ReturnsOk()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/posts?page=1&pageSize=10");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetNonExistentPost_ReturnsNotFound()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/posts/9999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}