using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.DAL.Repositories.FitGraph;

public interface IFitGraphAdminDal
{
    List<AdminFitProductDto> GetProducts(string? search, int? categoryId, int? brandId);
    long UpsertProduct(AdminUpsertProductRequest request);
    bool SetProductActive(long productId, bool isActive);
    bool SetProductPublished(long productId, bool isPublished);

    List<AdminProductImageDto> GetProductImages(long productId);
    long AddProductImage(long productId, string imageUrl, string? altText, bool isPrimary, string imageSource);
    bool SetPrimaryProductImage(long productId, long imageId);
    bool DeleteProductImage(long productId, long imageId);

    List<AdminProductVariantDto> GetProductVariants(long productId);
    long UpsertProductVariant(AdminProductVariantDto request);
    bool DeleteProductVariant(long productId, long variantId);

    Guid CreateBulkImportJob(string fileName, int totalRows, string? createdBy);
    void ProcessBulkImportRows(Guid jobId, List<(int RowNo, string SKU, string ProductName, string CategoryName, string? BrandName, decimal Price, decimal? CompareAtPrice, int StockQuantity, string? ShortDescription, bool IsPublished)> rows);
    AdminBulkImportJobDto? GetBulkImportJob(Guid jobId);
    List<AdminBulkImportJobDto> GetBulkImportHistory();

    List<AdminWarehouseDto> GetWarehouses();
    int UpsertWarehouse(AdminWarehouseDto request);
    List<AdminProductStockDto> GetProductStockDetails(int? warehouseId, string? search);
    bool RecordStockEntry(AdminStockEntryRequest request, string? createdBy);
    (bool Success, string Message) TransferStock(AdminStockTransferRequest request, string? createdBy);

    AdminCategoriesAndBrandsDto GetCategoriesAndBrands();
    int UpsertCategory(AdminUpsertCategoryRequest request);
    int UpsertBrand(AdminUpsertBrandRequest request);

    List<AdminFitOrderDto> GetOrders(string? search, string? orderStatus);
    List<AdminOrderItemDto> GetOrderItems(long orderId);
    AdminOrderDetailDto? GetOrderDetail(long orderId);
    bool UpdateOrderStatus(long orderId, string orderStatus, string? updatedBy = null);
    bool SaveOrderNote(long orderId, string note);
    bool CancelOrderWithReason(long orderId, string reason, string? updatedBy);
    (bool Success, string Message) InitiateOrderRefund(long orderId, decimal? amount, string reason, string? updatedBy);

    List<AdminFitCustomerDto> GetCustomers();
    AdminCustomerDetailDto? GetCustomerDetail(long customerId);
    bool UpdateCustomer(long customerId, AdminUpdateCustomerRequest request);
    bool SetCustomerActive(long customerId, bool isActive);

    List<AdminInventoryTransactionDto> GetInventoryTransactions();
    bool AdjustProductStock(long productId, int deltaQuantity, string reason, string? createdBy);

    List<AdminPaymentTransactionDto> GetPaymentTransactions();
    List<AdminPaymentRefundDto> GetPaymentRefunds();
    bool UpdateRefundStatus(long refundId, string status);

    List<AdminCouponDto> GetCoupons();
    int UpsertCoupon(AdminCouponDto request);
    bool SetCouponActive(int couponId, bool isActive);

    List<AdminProductReviewDto> GetReviews();
    bool SetReviewApproved(long reviewId, bool isApproved);
    List<AdminPromotionDto> GetPromotions();
    int UpsertPromotion(AdminPromotionDto request);
    bool SetPromotionActive(int promotionId, bool isActive);
    bool SetProductFlags(long productId, AdminProductFlagsRequest request);

    List<AdminCmsSectionDto> GetCmsSections();
    int UpsertCmsSection(AdminCmsSectionDto request);
    bool DeleteCmsSection(int id);
    List<AdminCmsBannerDto> GetCmsBanners();
    int UpsertCmsBanner(AdminCmsBannerDto request);
    bool DeleteCmsBanner(int id);
    List<AdminCmsPageDto> GetCmsPages();
    int UpsertCmsPage(AdminCmsPageDto request);
    bool DeleteCmsPage(int id);
    List<AdminCmsMenuDto> GetCmsMenus();
    int UpsertCmsMenu(AdminCmsMenuDto request);
    bool DeleteCmsMenu(int id);

    List<AdminNotificationTemplateDto> GetNotificationTemplates();
    bool UpsertNotificationTemplate(AdminNotificationTemplateDto request);

    List<AdminFeatureSettingDto> GetFeatureSettings();
    AdminFeatureSettingDto UpsertFeatureSetting(string settingKey, string settingValue);
    AdminDashboardDto GetDashboardMetrics(DateTime fromUtc, DateTime toUtc, string rangeLabel);
}
