using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public interface IRssFeedService
    {
        List<RssFeedDto> GetAllFeeds(string? search, bool? isActive);
        RssFeedDto? GetFeedById(long feedId);
        Task<(bool Success, string Message, long? NewFeedId)> CreateFeedAsync(CreateRssFeedRequest request, string createdBy);
        Task<(bool Success, string Message)> UpdateFeedAsync(long feedId, UpdateRssFeedRequest request, string updatedBy);
        (bool Success, string Message) DeleteFeed(long feedId, string deletedBy);
        (bool Success, string Message, bool IsActive) ToggleStatus(long feedId, string updatedBy);

        Task<RssFetchResultDto> FetchFeedNowAsync(long feedId, string fetchedBy);
        Task<List<RssFetchResultDto>> FetchAllActiveFeedsAsync(CancellationToken cancellationToken);

        List<RssArticleDto> GetAllArticles(long? feedId, string? search, string? importStatus, int topCount);
        RssArticleDto? GetArticleById(long articleId);

        List<RssToolArticleItemDto> GetRssNewsForTool(string? query, int count, long? feedId);
        Task<ImportRssDraftResponse> ImportArticleAsDraftAsync(ImportRssDraftRequest request, string ipAddress, string importedBy);
    }
}
