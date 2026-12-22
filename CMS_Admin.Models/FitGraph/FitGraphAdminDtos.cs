using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models.FitGraph;

public class AdminFitProductDto
{
    public long ProductId { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string? ProductCode { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public int? BrandId { get; set; }
    public string? BrandName { get; set; }
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal TaxPercent { get; set; } = 18;
    public int? WeightGrams { get; set; }
    public string? Dimensions { get; set; }
    public string? VideoUrl { get; set; }
    public string? SeoTitle { get; set; }
    public string? SeoDescription { get; set; }
    public string? Keywords { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsTrending { get; set; }
    public bool IsNewArrival { get; set; }
    public bool IsExpressEligible { get; set; } = true;
    public string CurrencyCode { get; set; } = "INR";
    public int StockQuantity { get; set; }
    public int WarrantyMonths { get; set; }
    public bool IsActive { get; set; }
    public bool IsPublished { get; set; } = true;
    public string? PrimaryImageUrl { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class AdminUpsertProductRequest
{
    public long? ProductId { get; set; }
    [Required, MaxLength(80)]
    public string SKU { get; set; } = string.Empty;
    [MaxLength(60)]
    public string? ProductCode { get; set; }
    [Required, MaxLength(250)]
    public string ProductName { get; set; } = string.Empty;
    [Required]
    public int CategoryId { get; set; }
    public int? BrandId { get; set; }
    [MaxLength(500)]
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    [Range(0.01, 10000000)]
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal TaxPercent { get; set; } = 18;
    public int? WeightGrams { get; set; }
    [MaxLength(80)]
    public string? Dimensions { get; set; }
    [MaxLength(500)]
    public string? VideoUrl { get; set; }
    [MaxLength(200)]
    public string? SeoTitle { get; set; }
    [MaxLength(500)]
    public string? SeoDescription { get; set; }
    [MaxLength(300)]
    public string? Keywords { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsTrending { get; set; }
    public bool IsNewArrival { get; set; }
    public bool IsExpressEligible { get; set; } = true;
    [Range(0, 1000000)]
    public int StockQuantity { get; set; }
    public int WarrantyMonths { get; set; } = 12;
    public bool IsActive { get; set; } = true;
    public bool IsPublished { get; set; } = true;
    [MaxLength(500)]
    public string? PrimaryImageUrl { get; set; }
}

public class AdminFitCategoryDto
{
    public int CategoryId { get; set; }
    public int? ParentCategoryId { get; set; }
    public string? ParentCategoryName { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public string? ImageUrl { get; set; }
}

public class AdminFitBrandDto
{
    public int BrandId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class AdminCategoriesAndBrandsDto
{
    public List<AdminFitCategoryDto> Categories { get; set; } = new();
    public List<AdminFitBrandDto> Brands { get; set; } = new();
}

public class AdminUpsertCategoryRequest
{
    public int? CategoryId { get; set; }
    public int? ParentCategoryId { get; set; }
    [Required, MaxLength(120)]
    public string CategoryName { get; set; } = string.Empty;
    [MaxLength(400)]
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsPublished { get; set; } = true;
    [MaxLength(500)]
    public string? ImageUrl { get; set; }
}

public class AdminUpsertBrandRequest
{
    public int? BrandId { get; set; }
    [Required, MaxLength(120)]
    public string BrandName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public class AdminFitOrderDto
{
    public long OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public long CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public decimal SubtotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal ShippingAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string CurrencyCode { get; set; } = "INR";
    public string OrderStatus { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public int ItemCount { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class AdminFitCustomerDto
{
    public long CustomerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? MobileNumber { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public int OrderCount { get; set; }
    public int OwnedProductCount { get; set; }
}

public class AdminFeatureSettingDto
{
    public int FeatureSettingId { get; set; }
    public string SettingKey { get; set; } = string.Empty;
    public string SettingValue { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}

public class AdminUpsertFeatureSettingRequest
{
    [Required, MaxLength(150)]
    public string SettingKey { get; set; } = string.Empty;
    [MaxLength(500)]
    public string SettingValue { get; set; } = string.Empty;
}

public class DashboardChartPointDto
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public int Count { get; set; }
}

public class DashboardLowStockProductDto
{
    public long ProductId { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public decimal Price { get; set; }
}

public class DashboardTransactionItemDto
{
    public long TransactionId { get; set; }
    public string TransactionRef { get; set; } = string.Empty;
    public string OrderNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

public class AdminDashboardDto
{
    public string DateRangeLabel { get; set; } = "Last 30 Days";
    public DateTime FromUtc { get; set; }
    public DateTime ToUtc { get; set; }

    // 14 Business KPIs (100% live from SQL Server)
    public decimal TotalRevenue { get; set; }
    public decimal TodaysRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int TodaysOrders { get; set; }
    public int PendingOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int CancelledOrders { get; set; }
    public int TotalCustomers { get; set; }
    public int NewCustomers { get; set; }
    public int TotalProducts { get; set; }
    public int ActiveProducts { get; set; }
    public int LowStockProducts { get; set; }
    public int PendingRefunds { get; set; }
    public decimal AverageOrderValue { get; set; }

    // 7 Chart Series
    public List<DashboardChartPointDto> RevenueOverview { get; set; } = new();
    public List<DashboardChartPointDto> OrdersOverview { get; set; } = new();
    public List<DashboardChartPointDto> MonthlySales { get; set; } = new();
    public List<DashboardChartPointDto> TopSellingProducts { get; set; } = new();
    public List<DashboardChartPointDto> CategoryWiseSales { get; set; } = new();
    public List<DashboardChartPointDto> CustomerAcquisition { get; set; } = new();
    public List<DashboardChartPointDto> OrderStatusDistribution { get; set; } = new();

    // 6 Operational Panels
    public List<AdminFitOrderDto> RecentOrders { get; set; } = new();
    public List<DashboardLowStockProductDto> LowStockAlerts { get; set; } = new();
    public List<AdminFitCustomerDto> RecentCustomers { get; set; } = new();
    public List<AdminDeliveryOrderSummaryDto> PendingDeliveryAssignments { get; set; } = new();
    public List<DashboardTransactionItemDto> RecentTransactions { get; set; } = new();
}

public class AdminInventoryTransactionDto
{
    public long TransactionId { get; set; }
    public long ProductId { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int DeltaQuantity { get; set; }
    public int PreviousStock { get; set; }
    public int NewStock { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? CreatedBy { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class AdminAdjustStockRequest
{
    public long ProductId { get; set; }
    public int DeltaQuantity { get; set; }
    [Required, MaxLength(250)]
    public string Reason { get; set; } = string.Empty;
}

public class AdminOrderItemDto
{
    public long OrderItemId { get; set; }
    public long ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? SKU { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public class AdminPaymentTransactionDto
{
    public long TransactionId { get; set; }
    public long OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string TransactionRef { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

public class AdminPaymentRefundDto
{
    public long RefundId { get; set; }
    public long OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string TransactionRef { get; set; } = string.Empty;
    public string RefundRef { get; set; } = string.Empty;
    public decimal RefundAmount { get; set; }
    public string RefundType { get; set; } = "Full";
    public string? Reason { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? ProcessedAtUtc { get; set; }
}

public class AdminCouponDto
{
    public int CouponId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string DiscountType { get; set; } = "Percent";
    public decimal DiscountValue { get; set; }
    public decimal MinOrderAmount { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public int? UsageLimit { get; set; }
    public int UsedCount { get; set; }
    public DateTime? ExpiresAtUtc { get; set; }
    public bool IsActive { get; set; } = true;
}

public class AdminProductReviewDto
{
    public long ReviewId { get; set; }
    public long ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Title { get; set; }
    public string? Comment { get; set; }
    public bool IsApproved { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class AdminNotificationTemplateDto
{
    public int TemplateId { get; set; }
    public string Channel { get; set; } = "Email";
    public string EventKey { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string BodyTemplate { get; set; } = string.Empty;
    public bool IsEnabled { get; set; } = true;
    public DateTime UpdatedAtUtc { get; set; }
}

public class AdminProductImageDto
{
    public long ProductImageId { get; set; }
    public long ProductId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsPrimary { get; set; }
}

public class AdminAddProductImageUrlRequest
{
    [Required, MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public bool IsPrimary { get; set; }
}

public class AdminProductVariantDto
{
    public long VariantId { get; set; }
    public long ProductId { get; set; }
    [Required, MaxLength(80)]
    public string VariantSKU { get; set; } = string.Empty;
    public string? Size { get; set; }
    public string? Colour { get; set; }
    public string? Weight { get; set; }
    public string? Material { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; } = true;
}

public class AdminBulkImportJobDto
{
    public Guid JobId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public int TotalRows { get; set; }
    public int ProcessedRows { get; set; }
    public int SuccessCount { get; set; }
    public int ErrorCount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ErrorCsv { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
}

public class AdminWarehouseDto
{
    public int WarehouseId { get; set; }
    [Required, MaxLength(30)]
    public string WarehouseCode { get; set; } = string.Empty;
    [Required, MaxLength(120)]
    public string WarehouseName { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? State { get; set; }
    public bool IsStore { get; set; }
    public bool IsActive { get; set; } = true;
}

public class AdminProductStockDto
{
    public long ProductId { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string? CategoryName { get; set; }
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public int AvailableQty { get; set; }
    public int ReservedQty { get; set; }
    public int DamagedQty { get; set; }
    public int TotalQty { get; set; }
    public int MinStockLevel { get; set; }
}

public class AdminStockEntryRequest
{
    public long ProductId { get; set; }
    public int WarehouseId { get; set; }
    public string MovementType { get; set; } = "Entry";
    public int QuantityDelta { get; set; }
    public int? MinStockLevel { get; set; }
    [Required, MaxLength(250)]
    public string Reason { get; set; } = string.Empty;
}

public class AdminStockTransferRequest
{
    public long ProductId { get; set; }
    public int FromWarehouseId { get; set; }
    public int ToWarehouseId { get; set; }
    [Range(1, 100000)]
    public int Quantity { get; set; }
    public string? Reason { get; set; }
}

public class AdminOrderHistoryDto
{
    public long HistoryId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class AdminOrderDetailDto
{
    public long OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public long CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string? CustomerMobile { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal ShippingAmount { get; set; }
    public decimal DeliveryCharges { get; set; }
    public decimal TotalAmount { get; set; }
    public string CurrencyCode { get; set; } = "INR";
    public string OrderStatus { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string DeliveryType { get; set; } = "Standard";
    public string DeliveryStatus { get; set; } = string.Empty;
    public long? DeliveryPartnerId { get; set; }
    public string? DeliveryPartnerName { get; set; }
    public string? ShippingAddressJson { get; set; }
    public string? InternalNotes { get; set; }
    public string? CancelReason { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public List<AdminOrderItemDto> Items { get; set; } = new();
    public List<AdminOrderHistoryDto> Timeline { get; set; } = new();
}

public class AdminOrderNoteRequest
{
    [Required]
    public string Note { get; set; } = string.Empty;
}

public class AdminOrderCancelRequest
{
    [Required, MaxLength(300)]
    public string Reason { get; set; } = string.Empty;
}

public class AdminInitiateRefundRequest
{
    public decimal? Amount { get; set; }
    [Required, MaxLength(300)]
    public string Reason { get; set; } = string.Empty;
}

public class AdminCustomerAddressDto
{
    public long AddressId { get; set; }
    public string AddressType { get; set; } = "Home";
    public string ContactName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string CompleteAddress { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Pincode { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
}

public class AdminCustomerDetailDto
{
    public long CustomerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? MobileNumber { get; set; }
    public bool IsActive { get; set; }
    public string? SupportNotes { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public int TotalOrders { get; set; }
    public decimal TotalPurchases { get; set; }
    public List<AdminCustomerAddressDto> Addresses { get; set; } = new();
    public List<AdminFitOrderDto> Orders { get; set; } = new();
    public List<AdminPaymentTransactionDto> Payments { get; set; } = new();
    public List<AdminProductReviewDto> Reviews { get; set; } = new();
}

public class AdminUpdateCustomerRequest
{
    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;
    [MaxLength(20)]
    public string? MobileNumber { get; set; }
    public bool IsActive { get; set; } = true;
    public string? SupportNotes { get; set; }
}

public class AdminPromotionDto
{
    public int PromotionId { get; set; }
    [Required, MaxLength(160)]
    public string Title { get; set; } = string.Empty;
    public string PromoType { get; set; } = "FlashSale";
    public decimal DiscountPercent { get; set; }
    public DateTime StartDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? EndDateUtc { get; set; }
    public bool IsActive { get; set; } = true;
}

public class AdminProductFlagsRequest
{
    public bool IsFeatured { get; set; }
    public bool IsTrending { get; set; }
    public bool IsNewArrival { get; set; }
}

public class StorefrontOffersDto
{
    public List<AdminPromotionDto> Promotions { get; set; } = new();
    public List<AdminCouponDto> Coupons { get; set; } = new();
}

public class ValidateCouponRequest
{
    public string Code { get; set; } = string.Empty;
    public decimal OrderAmount { get; set; }
}

public class ValidateCouponResponseDto
{
    public bool Valid { get; set; }
    public string Code { get; set; } = string.Empty;
    public decimal DiscountAmount { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class AdminCmsSectionDto
{
    public int SectionId { get; set; }
    public string SectionKey { get; set; } = string.Empty;
    [Required, MaxLength(160)]
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string SectionType { get; set; } = "Carousel";
    public int DisplayOrder { get; set; }
    public bool IsEnabled { get; set; } = true;
}

public class AdminCmsBannerDto
{
    public int BannerId { get; set; }
    [Required, MaxLength(160)]
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    [Required, MaxLength(500)]
    public string DesktopImageUrl { get; set; } = string.Empty;
    public string? MobileImageUrl { get; set; }
    public string? CtaText { get; set; }
    public string? TargetUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class AdminCmsPageDto
{
    public int PageId { get; set; }
    [Required, MaxLength(100)]
    public string Slug { get; set; } = string.Empty;
    [Required, MaxLength(160)]
    public string Title { get; set; } = string.Empty;
    public string ContentHtml { get; set; } = string.Empty;
    public string? SeoTitle { get; set; }
    public string? SeoDescription { get; set; }
    public bool IsPublished { get; set; } = true;
}

public class AdminCmsMenuDto
{
    public int MenuId { get; set; }
    public string Location { get; set; } = "Header";
    [Required, MaxLength(80)]
    public string Label { get; set; } = string.Empty;
    [Required, MaxLength(300)]
    public string Url { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
