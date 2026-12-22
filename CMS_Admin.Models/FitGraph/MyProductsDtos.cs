using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models.FitGraph;

public class MyProductsDashboardDto
{
    public MyProductsSummaryDto Summary { get; set; } = new();
    public List<MyOwnedProductDto> Products { get; set; } = new();
    public List<MyProductActivityDto> RecentActivity { get; set; } = new();
}

public class MyProductsSummaryDto
{
    public int TotalOwnedProducts { get; set; }
    public int ActiveWarranties { get; set; }
    public int ExpiringSoonWarranties { get; set; }
    public int ExpiredWarranties { get; set; }
    public int MaintenanceDue { get; set; }
}

public class MyOwnedProductDto
{
    public long CustomerOwnedProductId { get; set; }
    public long CustomerId { get; set; }
    public long? ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? BrandName { get; set; }
    public string? CategoryName { get; set; }
    public string? CustomModel { get; set; }
    public string? SKU { get; set; }
    public string? PrimaryImageUrl { get; set; }
    public string? SerialNumber { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public string? PurchaseSource { get; set; }
    public decimal? PurchasePrice { get; set; }
    public DateTime? WarrantyEndDate { get; set; }
    public string? WarrantyProvider { get; set; }
    public int? WarrantyDurationMonths { get; set; }
    public string OwnershipStatus { get; set; } = "Active";
    public string ConditionStatus { get; set; } = "Good";
    public string? Notes { get; set; }
    public bool IsManualEntry { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string WarrantyStatus { get; set; } = "Unknown";
}

public class MyOwnedProductDetailDto
{
    public MyOwnedProductDto Product { get; set; } = new();
    public List<MyProductMaintenanceDto> Maintenance { get; set; } = new();
    public List<MyProductServiceRecordDto> ServiceHistory { get; set; } = new();
    public List<MyProductDocumentDto> Documents { get; set; } = new();
    public List<MyProductActivityDto> Activity { get; set; } = new();
    public MyProductLifetimeInsightDto LifetimeInsight { get; set; } = new();
}

public class RegisterMyProductRequest
{
    public long? ProductId { get; set; }
    [MaxLength(200)]
    public string? CustomProductName { get; set; }
    [MaxLength(120)]
    public string? CustomBrand { get; set; }
    [MaxLength(120)]
    public string? CustomCategory { get; set; }
    [MaxLength(150)]
    public string? CustomModel { get; set; }
    [MaxLength(100)]
    public string? SerialNumber { get; set; }
    public DateTime? PurchaseDate { get; set; }
    [MaxLength(120)]
    public string? PurchaseSource { get; set; }
    public decimal? PurchasePrice { get; set; }
    public DateTime? WarrantyEndDate { get; set; }
    [MaxLength(150)]
    public string? WarrantyProvider { get; set; }
    public int? WarrantyDurationMonths { get; set; }
    [MaxLength(40)]
    public string? ConditionStatus { get; set; }
    [MaxLength(1000)]
    public string? Notes { get; set; }
}

public class UpdateMyProductRequest
{
    [MaxLength(150)]
    public string? CustomModel { get; set; }
    [MaxLength(100)]
    public string? SerialNumber { get; set; }
    public DateTime? PurchaseDate { get; set; }
    [MaxLength(120)]
    public string? PurchaseSource { get; set; }
    public decimal? PurchasePrice { get; set; }
    public DateTime? WarrantyEndDate { get; set; }
    [MaxLength(150)]
    public string? WarrantyProvider { get; set; }
    public int? WarrantyDurationMonths { get; set; }
    [MaxLength(40)]
    public string? ConditionStatus { get; set; }
    [MaxLength(1000)]
    public string? Notes { get; set; }
}

public class MyProductMaintenanceDto
{
    public long MaintenanceId { get; set; }
    public long CustomerOwnedProductId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime? DueDate { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime? CompletedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class AddMaintenanceRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    [MaxLength(1000)]
    public string? Notes { get; set; }
    public DateTime? DueDate { get; set; }
}

public class UpdateMaintenanceStatusRequest
{
    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "Completed";
}

public class MyProductServiceRecordDto
{
    public long ServiceHistoryId { get; set; }
    public long CustomerOwnedProductId { get; set; }
    public DateTime ServiceDate { get; set; }
    public string? ServiceProvider { get; set; }
    public string IssueDescription { get; set; } = string.Empty;
    public string? RepairDetails { get; set; }
    public decimal? Cost { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class AddServiceRecordRequest
{
    [Required]
    public DateTime ServiceDate { get; set; }
    [MaxLength(150)]
    public string? ServiceProvider { get; set; }
    [Required]
    [MaxLength(500)]
    public string IssueDescription { get; set; } = string.Empty;
    [MaxLength(1000)]
    public string? RepairDetails { get; set; }
    public decimal? Cost { get; set; }
    [MaxLength(1000)]
    public string? Notes { get; set; }
}

public class MyProductDocumentDto
{
    public long DocumentId { get; set; }
    public long CustomerOwnedProductId { get; set; }
    public string DocumentType { get; set; } = "Invoice";
    public string OriginalFileName { get; set; } = string.Empty;
    public string StoredFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/octet-stream";
    public long FileSizeBytes { get; set; }
    public DateTime UploadedAtUtc { get; set; }
}

public class MyProductDocumentDownloadDto
{
    public string OriginalFileName { get; set; } = string.Empty;
    public string StoredFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/octet-stream";
    public byte[] FileBytes { get; set; } = Array.Empty<byte>();
}

public class MyProductActivityDto
{
    public long ActivityId { get; set; }
    public long CustomerId { get; set; }
    public long? CustomerOwnedProductId { get; set; }
    public string? ProductName { get; set; }
    public string ActivityType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

public class MyProductLifetimeInsightDto
{
    public long CustomerOwnedProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int? AgeInMonths { get; set; }
    public int? DaysUntilWarrantyExpiry { get; set; }
    public string WarrantyStatus { get; set; } = "Unknown";
    public string DataSourceBadge { get; set; } = "Manual / Unverified";
    public int PendingMaintenanceCount { get; set; }
    public int ServiceRecordCount { get; set; }
    public decimal TotalServiceCost { get; set; }
    public int DocumentCount { get; set; }
    public List<string> GroundedHighlights { get; set; } = new();
    public List<string> CareRecommendations { get; set; } = new();
}

public class AskMyProductsRequest
{
    [Required]
    [MaxLength(1000)]
    public string Question { get; set; } = string.Empty;
    public long? CustomerOwnedProductId { get; set; }
}

public class AskMyProductsResponseDto
{
    public string Answer { get; set; } = string.Empty;
    public bool UsedAiModel { get; set; }
    public List<string> ReferencedProducts { get; set; } = new();
    public string GroundingNote { get; set; } = "Grounded strictly in your registered FitGraph ownership records.";
}

public class MyProductUpgradeDto
{
    public long ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? BrandName { get; set; }
    public string? CategoryName { get; set; }
    public string? SKU { get; set; }
    public decimal Price { get; set; }
    public string? PrimaryImageUrl { get; set; }
    public string MatchReason { get; set; } = string.Empty;
    public bool IsVerifiedCatalogueProduct { get; set; } = true;
}
