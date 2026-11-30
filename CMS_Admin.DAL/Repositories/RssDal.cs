using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public class RssDal : IRssDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public RssDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<RssFeedDto> GetAllFeeds(string? searchText, bool? isActive)
        {
            var list = new List<RssFeedDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_RssFeed_GetAll", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@SearchText", SqlDbType.NVarChar, 100) { Value = (object?)searchText ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit) { Value = (object?)isActive ?? DBNull.Value });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new RssFeedDto
                {
                    FeedId = reader.GetInt64(reader.GetOrdinal("FeedId")),
                    FeedName = reader.GetString(reader.GetOrdinal("FeedName")),
                    FeedUrl = reader.GetString(reader.GetOrdinal("FeedUrl")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                    CategoryId = reader.IsDBNull(reader.GetOrdinal("CategoryId")) ? null : reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    CategoryName = reader.IsDBNull(reader.GetOrdinal("CategoryName")) ? null : reader.GetString(reader.GetOrdinal("CategoryName")),
                    FetchIntervalMinutes = reader.GetInt32(reader.GetOrdinal("FetchIntervalMinutes")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    LastFetchDate = reader.IsDBNull(reader.GetOrdinal("LastFetchDate")) ? null : reader.GetDateTime(reader.GetOrdinal("LastFetchDate")),
                    LastFetchStatus = reader.IsDBNull(reader.GetOrdinal("LastFetchStatus")) ? null : reader.GetString(reader.GetOrdinal("LastFetchStatus")),
                    LastErrorMessage = reader.IsDBNull(reader.GetOrdinal("LastErrorMessage")) ? null : reader.GetString(reader.GetOrdinal("LastErrorMessage")),
                    LastItemCount = reader.GetInt32(reader.GetOrdinal("LastItemCount")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    CreatedBy = reader.GetString(reader.GetOrdinal("CreatedBy")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                    UpdatedBy = reader.IsDBNull(reader.GetOrdinal("UpdatedBy")) ? null : reader.GetString(reader.GetOrdinal("UpdatedBy")),
                    TotalArticlesCount = reader.GetInt32(reader.GetOrdinal("TotalArticlesCount")),
                    ImportedDraftsCount = reader.GetInt32(reader.GetOrdinal("ImportedDraftsCount"))
                });
            }
            return list;
        }

        public RssFeedDto? GetFeedById(long feedId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_RssFeed_GetById", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add(new SqlParameter("@FeedId", SqlDbType.BigInt) { Value = feedId });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new RssFeedDto
                {
                    FeedId = reader.GetInt64(reader.GetOrdinal("FeedId")),
                    FeedName = reader.GetString(reader.GetOrdinal("FeedName")),
                    FeedUrl = reader.GetString(reader.GetOrdinal("FeedUrl")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                    CategoryId = reader.IsDBNull(reader.GetOrdinal("CategoryId")) ? null : reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    CategoryName = reader.IsDBNull(reader.GetOrdinal("CategoryName")) ? null : reader.GetString(reader.GetOrdinal("CategoryName")),
                    FetchIntervalMinutes = reader.GetInt32(reader.GetOrdinal("FetchIntervalMinutes")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    LastFetchDate = reader.IsDBNull(reader.GetOrdinal("LastFetchDate")) ? null : reader.GetDateTime(reader.GetOrdinal("LastFetchDate")),
                    LastFetchStatus = reader.IsDBNull(reader.GetOrdinal("LastFetchStatus")) ? null : reader.GetString(reader.GetOrdinal("LastFetchStatus")),
                    LastErrorMessage = reader.IsDBNull(reader.GetOrdinal("LastErrorMessage")) ? null : reader.GetString(reader.GetOrdinal("LastErrorMessage")),
                    LastItemCount = reader.GetInt32(reader.GetOrdinal("LastItemCount")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    CreatedBy = reader.GetString(reader.GetOrdinal("CreatedBy")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                    UpdatedBy = reader.IsDBNull(reader.GetOrdinal("UpdatedBy")) ? null : reader.GetString(reader.GetOrdinal("UpdatedBy"))
                };
            }
            return null;
        }

        public long CreateFeed(CreateRssFeedRequest request, string createdBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_RssFeed_Create", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@FeedName", SqlDbType.NVarChar, 150) { Value = request.FeedName.Trim() });
            cmd.Parameters.Add(new SqlParameter("@FeedUrl", SqlDbType.NVarChar, 1000) { Value = request.FeedUrl.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Description", SqlDbType.NVarChar, 500) { Value = (object?)request.Description?.Trim() ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@CategoryId", SqlDbType.Int) { Value = (object?)request.CategoryId ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@FetchIntervalMinutes", SqlDbType.Int) { Value = request.FetchIntervalMinutes });
            cmd.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit) { Value = request.IsActive });
            cmd.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.NVarChar, 128) { Value = createdBy });

            conn.Open();
            var res = cmd.ExecuteScalar();
            return Convert.ToInt64(res);
        }

        public bool UpdateFeed(long feedId, UpdateRssFeedRequest request, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_RssFeed_Update", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@FeedId", SqlDbType.BigInt) { Value = feedId });
            cmd.Parameters.Add(new SqlParameter("@FeedName", SqlDbType.NVarChar, 150) { Value = request.FeedName.Trim() });
            cmd.Parameters.Add(new SqlParameter("@FeedUrl", SqlDbType.NVarChar, 1000) { Value = request.FeedUrl.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Description", SqlDbType.NVarChar, 500) { Value = (object?)request.Description?.Trim() ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@CategoryId", SqlDbType.Int) { Value = (object?)request.CategoryId ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@FetchIntervalMinutes", SqlDbType.Int) { Value = request.FetchIntervalMinutes });
            cmd.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit) { Value = request.IsActive });
            cmd.Parameters.Add(new SqlParameter("@UpdatedBy", SqlDbType.NVarChar, 128) { Value = updatedBy });

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool DeleteFeed(long feedId, string deletedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_RssFeed_Delete", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@FeedId", SqlDbType.BigInt) { Value = feedId });
            cmd.Parameters.Add(new SqlParameter("@DeletedBy", SqlDbType.NVarChar, 128) { Value = deletedBy });

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public (bool Success, bool IsActive) ToggleFeedStatus(long feedId, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_RssFeed_ToggleStatus", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@FeedId", SqlDbType.BigInt) { Value = feedId });
            cmd.Parameters.Add(new SqlParameter("@UpdatedBy", SqlDbType.NVarChar, 128) { Value = updatedBy });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return (true, reader.GetBoolean(reader.GetOrdinal("IsActive")));
            }
            return (false, false);
        }

        public bool UpdateFeedFetchStatus(long feedId, string status, string? errorMessage, int itemCount)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_RssFeed_UpdateFetchStatus", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@FeedId", SqlDbType.BigInt) { Value = feedId });
            cmd.Parameters.Add(new SqlParameter("@LastFetchStatus", SqlDbType.NVarChar, 50) { Value = status });
            cmd.Parameters.Add(new SqlParameter("@LastErrorMessage", SqlDbType.NVarChar, 1000) { Value = (object?)errorMessage ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@LastItemCount", SqlDbType.Int) { Value = itemCount });

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public List<RssArticleDto> GetAllArticles(long? feedId, string? searchText, string? importStatus, int topCount)
        {
            var list = new List<RssArticleDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_RssArticle_GetAll", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@FeedId", SqlDbType.BigInt) { Value = (object?)feedId ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@SearchText", SqlDbType.NVarChar, 150) { Value = (object?)searchText ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@ImportStatus", SqlDbType.NVarChar, 50) { Value = (object?)importStatus ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@TopCount", SqlDbType.Int) { Value = topCount });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new RssArticleDto
                {
                    ArticleId = reader.GetInt64(reader.GetOrdinal("ArticleId")),
                    FeedId = reader.GetInt64(reader.GetOrdinal("FeedId")),
                    FeedName = reader.GetString(reader.GetOrdinal("FeedName")),
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    Summary = reader.IsDBNull(reader.GetOrdinal("Summary")) ? null : reader.GetString(reader.GetOrdinal("Summary")),
                    Content = reader.IsDBNull(reader.GetOrdinal("Content")) ? null : reader.GetString(reader.GetOrdinal("Content")),
                    OriginalUrl = reader.GetString(reader.GetOrdinal("OriginalUrl")),
                    CanonicalUrl = reader.GetString(reader.GetOrdinal("CanonicalUrl")),
                    ExternalId = reader.IsDBNull(reader.GetOrdinal("ExternalId")) ? null : reader.GetString(reader.GetOrdinal("ExternalId")),
                    Author = reader.IsDBNull(reader.GetOrdinal("Author")) ? null : reader.GetString(reader.GetOrdinal("Author")),
                    Source = reader.IsDBNull(reader.GetOrdinal("Source")) ? null : reader.GetString(reader.GetOrdinal("Source")),
                    PublishDate = reader.IsDBNull(reader.GetOrdinal("PublishDate")) ? null : reader.GetDateTime(reader.GetOrdinal("PublishDate")),
                    ImageUrl = reader.IsDBNull(reader.GetOrdinal("ImageUrl")) ? null : reader.GetString(reader.GetOrdinal("ImageUrl")),
                    AiSummary = reader.IsDBNull(reader.GetOrdinal("AiSummary")) ? null : reader.GetString(reader.GetOrdinal("AiSummary")),
                    AiSuggestedCategory = reader.IsDBNull(reader.GetOrdinal("AiSuggestedCategory")) ? null : reader.GetString(reader.GetOrdinal("AiSuggestedCategory")),
                    AiSuggestedTags = reader.IsDBNull(reader.GetOrdinal("AiSuggestedTags")) ? null : reader.GetString(reader.GetOrdinal("AiSuggestedTags")),
                    ImportStatus = reader.GetString(reader.GetOrdinal("ImportStatus")),
                    NewsId = reader.IsDBNull(reader.GetOrdinal("NewsId")) ? null : reader.GetInt64(reader.GetOrdinal("NewsId")),
                    IsDuplicate = reader.GetBoolean(reader.GetOrdinal("IsDuplicate")),
                    DateFetched = reader.GetDateTime(reader.GetOrdinal("DateFetched")),
                    DateImported = reader.IsDBNull(reader.GetOrdinal("DateImported")) ? null : reader.GetDateTime(reader.GetOrdinal("DateImported")),
                    ImportedBy = reader.IsDBNull(reader.GetOrdinal("ImportedBy")) ? null : reader.GetString(reader.GetOrdinal("ImportedBy"))
                });
            }
            return list;
        }

        public RssArticleDto? GetArticleById(long articleId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_RssArticle_GetById", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add(new SqlParameter("@ArticleId", SqlDbType.BigInt) { Value = articleId });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new RssArticleDto
                {
                    ArticleId = reader.GetInt64(reader.GetOrdinal("ArticleId")),
                    FeedId = reader.GetInt64(reader.GetOrdinal("FeedId")),
                    FeedName = reader.GetString(reader.GetOrdinal("FeedName")),
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    Summary = reader.IsDBNull(reader.GetOrdinal("Summary")) ? null : reader.GetString(reader.GetOrdinal("Summary")),
                    Content = reader.IsDBNull(reader.GetOrdinal("Content")) ? null : reader.GetString(reader.GetOrdinal("Content")),
                    OriginalUrl = reader.GetString(reader.GetOrdinal("OriginalUrl")),
                    CanonicalUrl = reader.GetString(reader.GetOrdinal("CanonicalUrl")),
                    ExternalId = reader.IsDBNull(reader.GetOrdinal("ExternalId")) ? null : reader.GetString(reader.GetOrdinal("ExternalId")),
                    Author = reader.IsDBNull(reader.GetOrdinal("Author")) ? null : reader.GetString(reader.GetOrdinal("Author")),
                    Source = reader.IsDBNull(reader.GetOrdinal("Source")) ? null : reader.GetString(reader.GetOrdinal("Source")),
                    PublishDate = reader.IsDBNull(reader.GetOrdinal("PublishDate")) ? null : reader.GetDateTime(reader.GetOrdinal("PublishDate")),
                    ImageUrl = reader.IsDBNull(reader.GetOrdinal("ImageUrl")) ? null : reader.GetString(reader.GetOrdinal("ImageUrl")),
                    AiSummary = reader.IsDBNull(reader.GetOrdinal("AiSummary")) ? null : reader.GetString(reader.GetOrdinal("AiSummary")),
                    AiSuggestedCategory = reader.IsDBNull(reader.GetOrdinal("AiSuggestedCategory")) ? null : reader.GetString(reader.GetOrdinal("AiSuggestedCategory")),
                    AiSuggestedTags = reader.IsDBNull(reader.GetOrdinal("AiSuggestedTags")) ? null : reader.GetString(reader.GetOrdinal("AiSuggestedTags")),
                    ImportStatus = reader.GetString(reader.GetOrdinal("ImportStatus")),
                    NewsId = reader.IsDBNull(reader.GetOrdinal("NewsId")) ? null : reader.GetInt64(reader.GetOrdinal("NewsId")),
                    IsDuplicate = reader.GetBoolean(reader.GetOrdinal("IsDuplicate")),
                    DateFetched = reader.GetDateTime(reader.GetOrdinal("DateFetched")),
                    DateImported = reader.IsDBNull(reader.GetOrdinal("DateImported")) ? null : reader.GetDateTime(reader.GetOrdinal("DateImported")),
                    ImportedBy = reader.IsDBNull(reader.GetOrdinal("ImportedBy")) ? null : reader.GetString(reader.GetOrdinal("ImportedBy"))
                };
            }
            return null;
        }

        public (long ArticleId, bool AlreadyExisted) UpsertArticle(RssArticleDto article)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_RssArticle_Upsert", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@FeedId", SqlDbType.BigInt) { Value = article.FeedId });
            cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 500) { Value = article.Title.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Summary", SqlDbType.NVarChar) { Value = (object?)article.Summary ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Content", SqlDbType.NVarChar) { Value = (object?)article.Content ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@OriginalUrl", SqlDbType.NVarChar, 1000) { Value = article.OriginalUrl.Trim() });
            cmd.Parameters.Add(new SqlParameter("@CanonicalUrl", SqlDbType.NVarChar, 1000) { Value = article.CanonicalUrl.Trim() });
            cmd.Parameters.Add(new SqlParameter("@ExternalId", SqlDbType.NVarChar, 500) { Value = (object?)article.ExternalId ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Author", SqlDbType.NVarChar, 150) { Value = (object?)article.Author ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Source", SqlDbType.NVarChar, 150) { Value = (object?)article.Source ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@PublishDate", SqlDbType.DateTime2) { Value = (object?)article.PublishDate ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@ImageUrl", SqlDbType.NVarChar, 1000) { Value = (object?)article.ImageUrl ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@IsDuplicate", SqlDbType.Bit) { Value = article.IsDuplicate });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var id = Convert.ToInt64(reader["ArticleId"]);
                var existed = Convert.ToInt32(reader["AlreadyExisted"]) == 1;
                return (id, existed);
            }
            return (0, false);
        }

        public bool UpdateArticleImport(long articleId, long newsId, string? aiSummary, string? aiCategory, string? aiTags, string importedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_RssArticle_UpdateImport", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@ArticleId", SqlDbType.BigInt) { Value = articleId });
            cmd.Parameters.Add(new SqlParameter("@NewsId", SqlDbType.BigInt) { Value = newsId });
            cmd.Parameters.Add(new SqlParameter("@AiSummary", SqlDbType.NVarChar) { Value = (object?)aiSummary ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@AiSuggestedCategory", SqlDbType.NVarChar, 100) { Value = (object?)aiCategory ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@AiSuggestedTags", SqlDbType.NVarChar, 250) { Value = (object?)aiTags ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@ImportedBy", SqlDbType.NVarChar, 128) { Value = importedBy });

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
    }
}
