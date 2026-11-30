using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models
{
    public class RssFeedDto
    {
        public long FeedId { get; set; }
        public string FeedName { get; set; } = string.Empty;
        public string FeedUrl { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int FetchIntervalMinutes { get; set; } = 60;
        public bool IsActive { get; set; } = true;
        public DateTime? LastFetchDate { get; set; }
        public string? LastFetchStatus { get; set; }
        public string? LastErrorMessage { get; set; }
        public int LastItemCount { get; set; }
        public int TotalArticlesCount { get; set; }
        public int ImportedDraftsCount { get; set; }
        public DateTime DateCreated { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? LastUpdated { get; set; }
        public string? UpdatedBy { get; set; }
    }

    public class CreateRssFeedRequest
    {
        [Required(ErrorMessage = "Feed name is required.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Feed name must be between 2 and 150 characters.")]
        public string FeedName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Feed URL is required.")]
        [Url(ErrorMessage = "Please enter a valid HTTP or HTTPS URL.")]
        [StringLength(1000, ErrorMessage = "Feed URL cannot exceed 1000 characters.")]
        public string FeedUrl { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }

        public int? CategoryId { get; set; }

        [Range(15, 1440, ErrorMessage = "Fetch interval must be between 15 minutes and 1440 minutes (24 hours).")]
        public int FetchIntervalMinutes { get; set; } = 60;

        public bool IsActive { get; set; } = true;
    }

    public class UpdateRssFeedRequest : CreateRssFeedRequest
    {
    }

    public class RssArticleDto
    {
        public long ArticleId { get; set; }
        public long FeedId { get; set; }
        public string FeedName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Summary { get; set; }
        public string? Content { get; set; }
        public string OriginalUrl { get; set; } = string.Empty;
        public string CanonicalUrl { get; set; } = string.Empty;
        public string? ExternalId { get; set; }
        public string? Author { get; set; }
        public string? Source { get; set; }
        public DateTime? PublishDate { get; set; }
        public string? ImageUrl { get; set; }
        public string? AiSummary { get; set; }
        public string? AiSuggestedCategory { get; set; }
        public string? AiSuggestedTags { get; set; }
        public string ImportStatus { get; set; } = "Fetched"; // Fetched, DraftCreated, Duplicate
        public long? NewsId { get; set; }
        public bool IsDuplicate { get; set; }
        public DateTime DateFetched { get; set; }
        public DateTime? DateImported { get; set; }
        public string? ImportedBy { get; set; }
    }

    public class RssFetchResultDto
    {
        public long FeedId { get; set; }
        public string FeedName { get; set; } = string.Empty;
        public int ItemsFetched { get; set; }
        public int NewItemsAdded { get; set; }
        public int DuplicateCount { get; set; }
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class ImportRssDraftRequest
    {
        [Required(ErrorMessage = "Article ID is required.")]
        public long ArticleId { get; set; }

        public int? OverrideCategoryId { get; set; }
        public bool GenerateAiSummary { get; set; } = true;
        public string? AdditionalInstructions { get; set; }
    }

    public class ImportRssDraftResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public long? CreatedNewsId { get; set; }
        public string? Title { get; set; }
        public string? Summary { get; set; }
        public string? Category { get; set; }
        public string? Status { get; set; } = "Draft";
    }

    public class RssToolArticleItemDto
    {
        public long ArticleId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Summary { get; set; }
        public string? Date { get; set; }
        public string? Source { get; set; }
        public string OriginalUrl { get; set; } = string.Empty;
        public bool IsAlreadyImported { get; set; }
    }
}
