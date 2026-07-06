using AutoMapper;
using backend.Data;
using backend.Documents;
using backend.DTOs;
using Elastic.Clients.Elasticsearch;
using Microsoft.EntityFrameworkCore;

namespace backend.Services.Elasticsearch;

public class ElasticsearchService : IElasticsearchService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly ElasticsearchClient _client;
    private const string IndexName = "blog_posts";

    public ElasticsearchService(ElasticsearchClient client, AppDbContext context, IMapper mapper)
    {
        _client = client;
        _context = context;
        _mapper = mapper;
    }

    public async Task IndexPostAsync(PostDocument post)
    {
        var response = await _client.IndexAsync(post, i => i.Index(IndexName));
        if (!response.IsValidResponse)
            Console.WriteLine($"Ошибка индексации: {response.DebugInformation}");
    }

    public async Task DeletePostAsync(int postId)
    {
        await _client.DeleteAsync(IndexName, postId);
    }


    public async Task<PagedResponseDto<PostDocument>> SearchPostsAsync(string searchTerm, int from = 0, int size = 20)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return new PagedResponseDto<PostDocument>
            {
                Items = [],
                Page = 1,
                PageSize = size,
                TotalCount = 0
            };

        // Создаем поисковый запрос
        var response = await _client.SearchAsync<PostDocument>(s => s
            .Indices(IndexName)
            .From(from) 
            .Size(size) 
            .Query(q => q
                .Match(m => m
                    .Field("title")
                    .Query(searchTerm)
                    .Fuzziness(1)
                )
            )    
        );

        if (!response.IsValidResponse || response.Documents == null)
            return new PagedResponseDto<PostDocument>
            {
                Items = [],
                Page = 1,
                PageSize = size,
                TotalCount = 0
            };
        
        return new PagedResponseDto<PostDocument>
        {
            Items = response.Documents.ToList(),
            Page = (from / size) + 1,
            PageSize = size,
            TotalCount = (int)response.Total
        };
    }

    public async Task<SyncResultDto> SyncAllPostsAsync()
    {
        var result = new SyncResultDto();

        try
        {
            var posts = await _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .ToListAsync();

            result.Total = posts.Count;

            foreach (var post in posts)
            {
                try
                {
                    var document = _mapper.Map<PostDocument>(post);
                    await IndexPostAsync(document);
                    result.Indexed++;
                }
                catch (Exception ex)
                {
                    result.Errors++;
                    result.ErrorMessages.Add($"Post {post.Id}: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            result.Errors++;
            result.ErrorMessages.Add($"General error: {ex.Message}");
        }

        return result;
    }
}