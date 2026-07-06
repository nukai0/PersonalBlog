using backend.Documents;
using backend.DTOs;

namespace backend.Services.Elasticsearch;

public interface IElasticsearchService
{
    Task IndexPostAsync(PostDocument post);
    Task DeletePostAsync(int postId);
    Task<PagedResponseDto<PostDocument>> SearchPostsAsync(string searchTerm, int from, int size);
    Task<SyncResultDto> SyncAllPostsAsync();
}