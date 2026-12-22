using CMS_Admin.DAL.Repositories.FitGraph;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.BAL.Services.FitGraph;

public class FitGraphAdminService : IFitGraphAdminService
{
    private readonly IFitGraphAdminDal _dal;

    public FitGraphAdminService(IFitGraphAdminDal dal)
    {
        _dal = dal;
    }

    public List<AdminFitProductDto> GetProducts(string? search, int? categoryId, int? brandId)
        => _dal.GetProducts(search, categoryId, brandId);

    public long UpsertProduct(AdminUpsertProductRequest request)
        => _dal.UpsertProduct(request);

    public bool SetProductActive(long productId, bool isActive)
        => _dal.SetProductActive(productId, isActive);

    public bool SetProductPublished(long productId, bool isPublished)
        => _dal.SetProductPublished(productId, isPublished);

    public List<AdminProductImageDto> GetProductImages(long productId)
        => _dal.GetProductImages(productId);

    public long AddProductImage(long productId, string imageUrl, string? altText, bool isPrimary, string imageSource)
        => _dal.AddProductImage(productId, imageUrl, altText, isPrimary, imageSource);

    public bool SetPrimaryProductImage(long productId, long imageId)
        => _dal.SetPrimaryProductImage(productId, imageId);

    public bool DeleteProductImage(long productId, long imageId)
        => _dal.DeleteProductImage(productId, imageId);

    public List<AdminProductVariantDto> GetProductVariants(long productId)
        => _dal.GetProductVariants(productId);

    public long UpsertProductVariant(AdminProductVariantDto request)
        => _dal.UpsertProductVariant(request);

    public bool DeleteProductVariant(long productId, long variantId)
        => _dal.DeleteProductVariant(productId, variantId);

    public Guid StartBulkImport(string fileName, string csvContent, string? createdBy)
    {
        var parsed = new List<(int RowNo, string SKU, string ProductName, string CategoryName, string? BrandName, decimal Price, decimal? CompareAtPrice, int StockQuantity, string? ShortDescription, bool IsPublished)>();
        var lines = csvContent.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        for (var i = 1; i < lines.Length; i++)
        {
            var cols = lines[i].Split(',');
            if (cols.Length < 4) continue;
            decimal.TryParse(cols.ElementAtOrDefault(4)?.Trim('"'), out var price);
            decimal? mrp = decimal.TryParse(cols.ElementAtOrDefault(5)?.Trim('"'), out var m) ? m : null;
            int.TryParse(cols.ElementAtOrDefault(6)?.Trim('"'), out var stock);
            var pubRaw = cols.ElementAtOrDefault(8)?.Trim('"');
            var pub = string.IsNullOrWhiteSpace(pubRaw) || pubRaw == "1" || pubRaw.Equals("true", StringComparison.OrdinalIgnoreCase);
            parsed.Add((
                i + 1,
                cols[0].Trim().Trim('"'),
                cols[1].Trim().Trim('"'),
                cols.ElementAtOrDefault(2)?.Trim().Trim('"') ?? "",
                cols.ElementAtOrDefault(3)?.Trim().Trim('"'),
                price,
                mrp,
                stock,
                cols.ElementAtOrDefault(7)?.Trim().Trim('"'),
                pub
            ));
        }
        var jobId = _dal.CreateBulkImportJob(fileName, parsed.Count, createdBy);
        _ = Task.Run(() => _dal.ProcessBulkImportRows(jobId, parsed));
        return jobId;
    }

    public AdminBulkImportJobDto? GetBulkImportJob(Guid jobId)
        => _dal.GetBulkImportJob(jobId);

    public List<AdminBulkImportJobDto> GetBulkImportHistory()
        => _dal.GetBulkImportHistory();

    public List<AdminWarehouseDto> GetWarehouses()
        => _dal.GetWarehouses();

    public int UpsertWarehouse(AdminWarehouseDto request)
        => _dal.UpsertWarehouse(request);

    public List<AdminProductStockDto> GetProductStockDetails(int? warehouseId, string? search)
        => _dal.GetProductStockDetails(warehouseId, search);

    public bool RecordStockEntry(AdminStockEntryRequest request, string? createdBy)
        => _dal.RecordStockEntry(request, createdBy);

    public (bool Success, string Message) TransferStock(AdminStockTransferRequest request, string? createdBy)
        => _dal.TransferStock(request, createdBy);

    public AdminCategoriesAndBrandsDto GetCategoriesAndBrands()
        => _dal.GetCategoriesAndBrands();

    public int UpsertCategory(AdminUpsertCategoryRequest request)
        => _dal.UpsertCategory(request);

    public int UpsertBrand(AdminUpsertBrandRequest request)
        => _dal.UpsertBrand(request);

    public List<AdminFitOrderDto> GetOrders(string? search, string? orderStatus)
        => _dal.GetOrders(search, orderStatus);

    public List<AdminOrderItemDto> GetOrderItems(long orderId)
        => _dal.GetOrderItems(orderId);

    public AdminOrderDetailDto? GetOrderDetail(long orderId)
        => _dal.GetOrderDetail(orderId);

    public bool UpdateOrderStatus(long orderId, string orderStatus, string? updatedBy = null)
        => _dal.UpdateOrderStatus(orderId, orderStatus, updatedBy);

    public bool SaveOrderNote(long orderId, string note)
        => _dal.SaveOrderNote(orderId, note);

    public bool CancelOrderWithReason(long orderId, string reason, string? updatedBy)
        => _dal.CancelOrderWithReason(orderId, reason, updatedBy);

    public (bool Success, string Message) InitiateOrderRefund(long orderId, decimal? amount, string reason, string? updatedBy)
        => _dal.InitiateOrderRefund(orderId, amount, reason, updatedBy);

    public List<AdminFitCustomerDto> GetCustomers()
        => _dal.GetCustomers();

    public AdminCustomerDetailDto? GetCustomerDetail(long customerId)
        => _dal.GetCustomerDetail(customerId);

    public bool UpdateCustomer(long customerId, AdminUpdateCustomerRequest request)
        => _dal.UpdateCustomer(customerId, request);

    public bool SetCustomerActive(long customerId, bool isActive)
        => _dal.SetCustomerActive(customerId, isActive);

    public List<AdminInventoryTransactionDto> GetInventoryTransactions()
        => _dal.GetInventoryTransactions();

    public bool AdjustProductStock(long productId, int deltaQuantity, string reason, string? createdBy)
        => _dal.AdjustProductStock(productId, deltaQuantity, reason, createdBy);

    public List<AdminPaymentTransactionDto> GetPaymentTransactions()
        => _dal.GetPaymentTransactions();

    public List<AdminPaymentRefundDto> GetPaymentRefunds()
        => _dal.GetPaymentRefunds();

    public bool UpdateRefundStatus(long refundId, string status)
        => _dal.UpdateRefundStatus(refundId, status);

    public List<AdminCouponDto> GetCoupons()
        => _dal.GetCoupons();

    public int UpsertCoupon(AdminCouponDto request)
        => _dal.UpsertCoupon(request);

    public bool SetCouponActive(int couponId, bool isActive)
        => _dal.SetCouponActive(couponId, isActive);

    public List<AdminProductReviewDto> GetReviews()
        => _dal.GetReviews();

    public bool SetReviewApproved(long reviewId, bool isApproved)
        => _dal.SetReviewApproved(reviewId, isApproved);

    public List<AdminPromotionDto> GetPromotions()
        => _dal.GetPromotions();

    public int UpsertPromotion(AdminPromotionDto request)
        => _dal.UpsertPromotion(request);

    public bool SetPromotionActive(int promotionId, bool isActive)
        => _dal.SetPromotionActive(promotionId, isActive);

    public bool SetProductFlags(long productId, AdminProductFlagsRequest request)
        => _dal.SetProductFlags(productId, request);

    public List<AdminCmsSectionDto> GetCmsSections() => _dal.GetCmsSections();
    public int UpsertCmsSection(AdminCmsSectionDto request) => _dal.UpsertCmsSection(request);
    public bool DeleteCmsSection(int id) => _dal.DeleteCmsSection(id);
    public List<AdminCmsBannerDto> GetCmsBanners() => _dal.GetCmsBanners();
    public int UpsertCmsBanner(AdminCmsBannerDto request) => _dal.UpsertCmsBanner(request);
    public bool DeleteCmsBanner(int id) => _dal.DeleteCmsBanner(id);
    public List<AdminCmsPageDto> GetCmsPages() => _dal.GetCmsPages();
    public int UpsertCmsPage(AdminCmsPageDto request) => _dal.UpsertCmsPage(request);
    public bool DeleteCmsPage(int id) => _dal.DeleteCmsPage(id);
    public List<AdminCmsMenuDto> GetCmsMenus() => _dal.GetCmsMenus();
    public int UpsertCmsMenu(AdminCmsMenuDto request) => _dal.UpsertCmsMenu(request);
    public bool DeleteCmsMenu(int id) => _dal.DeleteCmsMenu(id);

    public List<AdminNotificationTemplateDto> GetNotificationTemplates()
        => _dal.GetNotificationTemplates();

    public bool UpsertNotificationTemplate(AdminNotificationTemplateDto request)
        => _dal.UpsertNotificationTemplate(request);

    public List<AdminFeatureSettingDto> GetFeatureSettings()
        => _dal.GetFeatureSettings();

    public AdminFeatureSettingDto UpsertFeatureSetting(string settingKey, string settingValue)
        => _dal.UpsertFeatureSetting(settingKey, settingValue);

    public AdminDashboardDto GetDashboard(string? range, DateTime? fromUtc, DateTime? toUtc)
    {
        var now = DateTime.UtcNow;
        var today = now.Date;
        DateTime start;
        DateTime end = now.AddDays(1);
        string label;

        switch ((range ?? "last30days").Trim().ToLowerInvariant())
        {
            case "today":
                start = today;
                end = today.AddDays(1);
                label = "Today";
                break;
            case "yesterday":
                start = today.AddDays(-1);
                end = today;
                label = "Yesterday";
                break;
            case "last7days":
                start = today.AddDays(-6);
                label = "Last 7 Days";
                break;
            case "thismonth":
                start = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
                label = "This Month";
                break;
            case "previousmonth":
                var prev = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(-1);
                start = prev;
                end = prev.AddMonths(1);
                label = "Previous Month";
                break;
            case "custom":
                start = fromUtc ?? today.AddDays(-29);
                end = (toUtc ?? today).AddDays(1);
                label = $"{start:dd MMM} – {end.AddDays(-1):dd MMM}";
                break;
            default:
                start = today.AddDays(-29);
                label = "Last 30 Days";
                break;
        }

        return _dal.GetDashboardMetrics(start, end, label);
    }
}
