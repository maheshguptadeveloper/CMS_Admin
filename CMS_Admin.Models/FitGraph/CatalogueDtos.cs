using System.Collections.Generic;

namespace CMS_Admin.Models.FitGraph
{
    public class FitCategoryDto
    {
        public int CategoryId { get; set; }
        public int? ParentCategoryId { get; set; }
        public string CategoryCode { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public int DisplayOrder { get; set; }
        public int ProductCount { get; set; }
    }

    public class FitStorefrontConfigDto
    {
        public Dictionary<string, string> Settings { get; set; } = new();
    }

    public class FitBrandDto
    {
        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
    }

    public class FitProductListItemDto
    {
        public long ProductId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int? BrandId { get; set; }
        public string? BrandName { get; set; }
        public string? ShortDescription { get; set; }
        public decimal Price { get; set; }
        public decimal? CompareAtPrice { get; set; }
        public string CurrencyCode { get; set; } = "INR";
        public int StockQuantity { get; set; }
        public bool IsVerified { get; set; }
        public short? WarrantyMonths { get; set; }
        public string? PrimaryImageUrl { get; set; }
    }

    public class FitProductImageDto
    {
        public long ProductImageId { get; set; }
        public long ProductId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string? AltText { get; set; }
        public short DisplayOrder { get; set; }
        public bool IsPrimary { get; set; }
        public string ImageSource { get; set; } = string.Empty;
    }

    public class FitProductAttributeDto
    {
        public long ProductAttributeId { get; set; }
        public long ProductId { get; set; }
        public string AttributeKey { get; set; } = string.Empty;
        public string AttributeValue { get; set; } = string.Empty;
        public string? Unit { get; set; }
        public bool IsVerified { get; set; }
        public string? SourceNote { get; set; }
    }

    public class FitProductDetailDto : FitProductListItemDto
    {
        public string? Description { get; set; }
        public List<FitProductImageDto> Images { get; set; } = new();
        public List<FitProductAttributeDto> Attributes { get; set; } = new();
    }

    public class FitProductSearchResultDto
    {
        public List<FitProductListItemDto> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }

    public class FitProductSearchQuery
    {
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }
        public string? BrandIds { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool InStockOnly { get; set; }
        public string Availability { get; set; } = "all";
        public bool HasDiscount { get; set; }
        public string? SpecKey { get; set; }
        public string? SpecValue { get; set; }
        public string SortBy { get; set; } = "relevance";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 24;
    }

    public class FitSpecFacetOptionDto
    {
        public string Value { get; set; } = string.Empty;
        public int ProductCount { get; set; }
    }

    public class FitSpecFacetGroupDto
    {
        public string AttributeKey { get; set; } = string.Empty;
        public List<FitSpecFacetOptionDto> Options { get; set; } = new();
    }

    public class FitCatalogueFiltersDto
    {
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
        public List<FitSpecFacetGroupDto> Specifications { get; set; } = new();
    }

    public class FitCompatibilityResultDto
    {
        public long ProductId { get; set; }
        public long TargetProductId { get; set; }
        public string Status { get; set; } = "Not Verified"; // Compatible | Partially Compatible | Not Compatible | Not Verified
        public string? CompatibilityType { get; set; }
        public decimal? ConfidenceScore { get; set; }
        public string Explanation { get; set; } = string.Empty;
        public bool IsVerified { get; set; }
    }

    public class FitProductAlternativesDto
    {
        public List<FitProductListItemDto> Similar { get; set; } = new();
        public List<FitProductListItemDto> Better { get; set; } = new();
        public List<FitProductListItemDto> Budget { get; set; } = new();
    }

    public class FitProductReviewDto
    {
        public long ProductReviewId { get; set; }
        public long ProductId { get; set; }
        public string ReviewerName { get; set; } = string.Empty;
        public byte Rating { get; set; }
        public string? Title { get; set; }
        public string Comment { get; set; } = string.Empty;
        public bool IsVerifiedPurchase { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }

    public class FitProductReviewSummaryDto
    {
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public Dictionary<int, int> Distribution { get; set; } = new() { { 5, 0 }, { 4, 0 }, { 3, 0 }, { 2, 0 }, { 1, 0 } };
        public List<FitProductReviewDto> Reviews { get; set; } = new();
    }

    public class CreateProductReviewRequest
    {
        [System.ComponentModel.DataAnnotations.Range(1, 5)]
        public byte Rating { get; set; }

        [System.ComponentModel.DataAnnotations.StringLength(200)]
        public string? Title { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(2000, MinimumLength = 3)]
        public string Comment { get; set; } = string.Empty;
    }

    public class FitProductQuestionDto
    {
        public long ProductQuestionId { get; set; }
        public long ProductId { get; set; }
        public string AskerName { get; set; } = string.Empty;
        public string QuestionText { get; set; } = string.Empty;
        public string? AnswerText { get; set; }
        public string? AnsweredBy { get; set; }
        public bool IsVerifiedAnswer { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }

    public class CreateProductQuestionRequest
    {
        [System.ComponentModel.DataAnnotations.StringLength(150)]
        public string? AskerName { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(1000, MinimumLength = 3)]
        public string QuestionText { get; set; } = string.Empty;
    }

    public class ProductAskAIRequest
    {
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(500, MinimumLength = 2)]
        public string Question { get; set; } = string.Empty;
    }

    public class ProductAskAIResponse
    {
        public string Answer { get; set; } = string.Empty;
        public bool IsVerifiedData { get; set; }
    }

    public class FitCompareRequest
    {
        public List<long> ProductIds { get; set; } = new();
        public string? Requirement { get; set; }
    }

    public class FitCompareAskRequest
    {
        public List<long> ProductIds { get; set; } = new();
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(500, MinimumLength = 2)]
        public string Question { get; set; } = string.Empty;
    }

    public class FitCompareSpecRowDto
    {
        public string AttributeKey { get; set; } = string.Empty;
        public Dictionary<long, string> Values { get; set; } = new();
        public bool HasDifference { get; set; }
    }

    public class FitCompareResponseDto
    {
        public List<FitProductDetailDto> Products { get; set; } = new();
        public List<FitCompareSpecRowDto> SpecRows { get; set; } = new();
        public List<FitProductListItemDto> Alternatives { get; set; } = new();
        public bool IsMixedCategories { get; set; }
        public long? LowestPriceProductId { get; set; }
        public long? HighestStockProductId { get; set; }
        public long? LongestWarrantyProductId { get; set; }
        public string AISummary { get; set; } = string.Empty;
        public string PriceVsValueNote { get; set; } = string.Empty;
        public string LimitationsNote { get; set; } = string.Empty;
        public string? RequirementVerdict { get; set; }
    }
}
