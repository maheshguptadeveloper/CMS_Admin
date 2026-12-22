using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models.FitGraph
{
    public class AIStudioChatRequest
    {
        public long? ConversationId { get; set; }

        [StringLength(120)]
        public string? SessionKey { get; set; }

        [Required(ErrorMessage = "Message is required.")]
        [StringLength(2000, MinimumLength = 1, ErrorMessage = "Message must be between 1 and 2000 characters.")]
        public string Message { get; set; } = string.Empty;

        public ExtractedShoppingIntent? PreviousIntent { get; set; }
    }

    public class ExtractedShoppingIntent
    {
        public string Intent { get; set; } = "product_discovery";
        public string? Category { get; set; }
        public string? UseCase { get; set; }
        public decimal? Budget { get; set; }
        public int? MinimumRamGB { get; set; }
        public int? PreferredRamGB { get; set; }
        public string? Storage { get; set; }
        public string? Brand { get; set; }
        public string? SearchKeyword { get; set; }
        public string? SpecKeyword { get; set; }
        public string SortBy { get; set; } = "relevance";
        public bool IsFollowUp { get; set; }
        public bool IsComparison { get; set; }
    }

    public class AIStudioProductDto : FitProductListItemDto
    {
        public List<FitProductAttributeDto> Attributes { get; set; } = new();
        public string? Processor { get; set; }
        public string? Ram { get; set; }
        public string? Storage { get; set; }
        public string MatchExplanation { get; set; } = string.Empty;
        public bool IsRecommendedMatch { get; set; }
    }

    public class AIStudioChatResponse
    {
        public long ConversationId { get; set; }
        public string ConversationTitle { get; set; } = string.Empty;
        public string AssistantMessage { get; set; } = string.Empty;
        public ExtractedShoppingIntent ExtractedIntent { get; set; } = new();
        public List<AIStudioProductDto> Products { get; set; } = new();
        public List<AIStudioProductDto> AlternativeProducts { get; set; } = new();
        public bool UsedOllama { get; set; }
        public bool ExactMatchFound { get; set; }
        public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    }

    public class AIConversationSummaryDto
    {
        public long ConversationId { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime StartedAtUtc { get; set; }
        public DateTime LastActivityAtUtc { get; set; }
    }

    public class AIMessageDto
    {
        public long MessageId { get; set; }
        public long ConversationId { get; set; }
        public string Role { get; set; } = string.Empty;
        public string MessageText { get; set; } = string.Empty;
        public ExtractedShoppingIntent? ExtractedIntent { get; set; }
        public List<AIStudioProductDto>? Products { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}
