using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models.FitGraph
{
    public class CompatibilityConnectionTypeDto
    {
        public int ConnectionTypeId { get; set; }
        public string ConnectionCode { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class CustomerOwnedProductDto
    {
        public long CustomerOwnedProductId { get; set; }
        public long CustomerId { get; set; }
        public long? ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string? Sku { get; set; }
        public string? PrimaryImageUrl { get; set; }
        public string? SerialNumber { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? WarrantyEndDate { get; set; }
        public string OwnershipStatus { get; set; } = "Owned";
        public string? Notes { get; set; }
        public bool IsManualEntry { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }

    public class RegisterOwnedProductRequest
    {
        public long? ProductId { get; set; }

        [StringLength(250)]
        public string? CustomProductName { get; set; }

        [StringLength(160)]
        public string? CustomBrand { get; set; }

        [StringLength(160)]
        public string? CustomCategory { get; set; }

        [StringLength(120)]
        public string? SerialNumber { get; set; }

        public DateTime? PurchaseDate { get; set; }
        public DateTime? WarrantyEndDate { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }
    }

    public class CompatibilityCheckRequest
    {
        public long? OwnedProductId { get; set; }
        public long? ProductAId { get; set; }
        public string? ProductACustomName { get; set; }

        [Required(ErrorMessage = "Target catalogue product is required.")]
        public long ProductBId { get; set; }

        public string? ConnectionType { get; set; }
    }

    public class CompatibilityAttributePairDto
    {
        public string AttributeName { get; set; } = string.Empty;
        public string ProductAValue { get; set; } = string.Empty;
        public string ProductBValue { get; set; } = string.Empty;
        public string MatchStatus { get; set; } = "Unknown";
    }

    public class CompatibilityCheckResponseDto
    {
        public long? ProductAId { get; set; }
        public long ProductBId { get; set; }
        public string ProductAName { get; set; } = string.Empty;
        public string ProductBName { get; set; } = string.Empty;
        public string? ConnectionType { get; set; }
        public string Status { get; set; } = "Not Verified"; // Compatible | Partially Compatible | Not Compatible | Not Verified
        public string SimpleExplanation { get; set; } = string.Empty;
        public string TechnicalExplanation { get; set; } = string.Empty;
        public string PotentialIssues { get; set; } = string.Empty;
        public string EvidenceBasis { get; set; } = string.Empty;
        public decimal? ConfidenceScore { get; set; }
        public bool IsVerified { get; set; }
        public List<CompatibilityAttributePairDto> TechnicalComparison { get; set; } = new();
        public List<CompatibleProductRecommendationDto> Alternatives { get; set; } = new();
    }

    public class CompatibleProductRecommendationDto : FitProductListItemDto
    {
        public string CompatibilityType { get; set; } = string.Empty;
        public string EvidenceNote { get; set; } = string.Empty;
        public bool RuleVerified { get; set; }
    }

    public class CompatibilityHistoryDto
    {
        public long CompatibilityCheckHistoryId { get; set; }
        public long? OwnedProductId { get; set; }
        public long? ProductAId { get; set; }
        public long ProductBId { get; set; }
        public string ProductAName { get; set; } = string.Empty;
        public string ProductBName { get; set; } = string.Empty;
        public string? ConnectionType { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public DateTime CheckedAtUtc { get; set; }
    }

    public class CompatibilityAskRequest
    {
        public long? ProductAId { get; set; }
        public string? ProductAName { get; set; }
        public long ProductBId { get; set; }
        public string? ConnectionType { get; set; }

        [Required]
        [StringLength(500, MinimumLength = 2)]
        public string Question { get; set; } = string.Empty;
    }
}
