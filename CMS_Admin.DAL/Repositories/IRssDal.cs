using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public interface IRssDal
    {
        List<RssFeedDto> GetAllFeeds(string? searchText, bool? isActive);
        RssFeedDto? GetFeedById(long feedId);
        long CreateFeed(CreateRssFeedRequest request, string createdBy);
        bool UpdateFeed(long feedId, UpdateRssFeedRequest request, string updatedBy);
        bool DeleteFeed(long feedId, string deletedBy);
        (bool Success, bool IsActive) ToggleFeedStatus(long feedId, string updatedBy);
        bool UpdateFeedFetchStatus(long feedId, string status, string? errorMessage, int itemCount);

        List<RssArticleDto> GetAllArticles(long? feedId, string? searchText, string? importStatus, int topCount);
        RssArticleDto? GetArticleById(long articleId);
        (long ArticleId, bool AlreadyExisted) UpsertArticle(RssArticleDto article);
        bool UpdateArticleImport(long articleId, long newsId, string? aiSummary, string? aiCategory, string? aiTags, string importedBy);
    }
}
