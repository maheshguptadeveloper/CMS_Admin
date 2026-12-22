using CMS_Admin.BAL.Services.FitGraph;
using CMS_Admin.Models;
using CMS_Admin.Models.FitGraph;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS_Admin.Controllers.FitGraph;

[ApiController]
[Route("api/fitgraph/admin")]
[Authorize]
public class FitGraphAdminController : ControllerBase
{
    private readonly IFitGraphAdminService _service;
    private readonly IWebHostEnvironment _env;

    public FitGraphAdminController(IFitGraphAdminService service, IWebHostEnvironment env)
    {
        _service = service;
        _env = env;
    }

    private bool IsCmsAdmin()
    {
        var userType = User.FindFirst("UserType")?.Value;
        return User.Identity?.IsAuthenticated == true
            && !string.Equals(userType, "Customer", StringComparison.OrdinalIgnoreCase);
    }

    [HttpGet("products")]
    public ActionResult<ApiResponse<List<AdminFitProductDto>>> GetProducts([FromQuery] string? search = null, [FromQuery] int? categoryId = null, [FromQuery] int? brandId = null)
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<AdminFitProductDto>> { Success = true, Data = _service.GetProducts(search, categoryId, brandId) });
    }

    [HttpPost("products")]
    public ActionResult<ApiResponse<object>> UpsertProduct([FromBody] AdminUpsertProductRequest request)
    {
        if (!IsCmsAdmin()) return Forbid();
        var id = _service.UpsertProduct(request);
        return Ok(new ApiResponse<object> { Success = true, Message = "Product saved to FitGraph database.", Data = new { productId = id } });
    }

    [HttpPatch("products/{productId:long}/active")]
    public ActionResult<ApiResponse<object>> SetProductActive(long productId, [FromQuery] bool isActive)
    {
        if (!IsCmsAdmin()) return Forbid();
        var ok = _service.SetProductActive(productId, isActive);
        if (!ok) return NotFound(new ApiResponse<object> { Success = false, Message = "Product not found.", StatusCode = 404 });
        return Ok(new ApiResponse<object> { Success = true, Message = "Product status updated." });
    }

    [HttpPatch("products/{productId:long}/publish")]
    public ActionResult<ApiResponse<object>> SetProductPublished(long productId, [FromQuery] bool isPublished)
    {
        if (!IsCmsAdmin()) return Forbid();
        var ok = _service.SetProductPublished(productId, isPublished);
        if (!ok) return NotFound(new ApiResponse<object> { Success = false, Message = "Product not found.", StatusCode = 404 });
        return Ok(new ApiResponse<object> { Success = true, Message = isPublished ? "Product published to storefront." : "Product unpublished from storefront." });
    }

    [HttpGet("products/{productId:long}/images")]
    public ActionResult<ApiResponse<List<AdminProductImageDto>>> GetProductImages(long productId)
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<AdminProductImageDto>> { Success = true, Data = _service.GetProductImages(productId) });
    }

    [HttpPost("products/{productId:long}/images/upload")]
    [RequestSizeLimit(25_000_000)]
    public async Task<ActionResult<ApiResponse<List<AdminProductImageDto>>>> UploadProductImages(long productId, [FromForm] List<IFormFile> files)
    {
        if (!IsCmsAdmin()) return Forbid();
        if (files == null || files.Count == 0)
            return BadRequest(new ApiResponse<object> { Success = false, Message = "No image files uploaded.", StatusCode = 400 });

        var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
        var webRoot = string.IsNullOrWhiteSpace(_env.WebRootPath)
            ? Path.Combine(_env.ContentRootPath, "wwwroot")
            : _env.WebRootPath;
        var dir = Path.Combine(webRoot, "uploads", "products", productId.ToString());
        Directory.CreateDirectory(dir);

        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        foreach (var file in files)
        {
            if (file.Length <= 0) continue;
            var ext = Path.GetExtension(file.FileName);
            if (!allowed.Contains(ext)) continue;

            var safeName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
            var fullPath = Path.Combine(dir, safeName);
            await using (var fs = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(fs);
            }
            var url = $"{baseUrl}/uploads/products/{productId}/{safeName}";
            _service.AddProductImage(productId, url, Path.GetFileNameWithoutExtension(file.FileName), false, "AdminUpload");
        }

        return Ok(new ApiResponse<List<AdminProductImageDto>>
        {
            Success = true,
            Message = "Images uploaded successfully.",
            Data = _service.GetProductImages(productId)
        });
    }

    [HttpPost("products/{productId:long}/images/url")]
    public ActionResult<ApiResponse<List<AdminProductImageDto>>> AddProductImageByUrl(long productId, [FromBody] AdminAddProductImageUrlRequest request)
    {
        if (!IsCmsAdmin()) return Forbid();
        _service.AddProductImage(productId, request.ImageUrl.Trim(), request.AltText, request.IsPrimary, "AdminUrl");
        return Ok(new ApiResponse<List<AdminProductImageDto>>
        {
            Success = true,
            Message = "Image added.",
            Data = _service.GetProductImages(productId)
        });
    }

    [HttpPatch("products/{productId:long}/images/{imageId:long}/primary")]
    public ActionResult<ApiResponse<List<AdminProductImageDto>>> SetPrimaryProductImage(long productId, long imageId)
    {
        if (!IsCmsAdmin()) return Forbid();
        _service.SetPrimaryProductImage(productId, imageId);
        return Ok(new ApiResponse<List<AdminProductImageDto>> { Success = true, Data = _service.GetProductImages(productId) });
    }

    [HttpDelete("products/{productId:long}/images/{imageId:long}")]
    public ActionResult<ApiResponse<List<AdminProductImageDto>>> DeleteProductImage(long productId, long imageId)
    {
        if (!IsCmsAdmin()) return Forbid();
        _service.DeleteProductImage(productId, imageId);
        return Ok(new ApiResponse<List<AdminProductImageDto>> { Success = true, Data = _service.GetProductImages(productId) });
    }

    [HttpGet("products/{productId:long}/variants")]
    public ActionResult<ApiResponse<List<AdminProductVariantDto>>> GetProductVariants(long productId)
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<AdminProductVariantDto>> { Success = true, Data = _service.GetProductVariants(productId) });
    }

    [HttpPost("products/{productId:long}/variants")]
    public ActionResult<ApiResponse<List<AdminProductVariantDto>>> UpsertProductVariant(long productId, [FromBody] AdminProductVariantDto request)
    {
        if (!IsCmsAdmin()) return Forbid();
        request.ProductId = productId;
        _service.UpsertProductVariant(request);
        return Ok(new ApiResponse<List<AdminProductVariantDto>> { Success = true, Message = "Variant saved.", Data = _service.GetProductVariants(productId) });
    }

    [HttpDelete("products/{productId:long}/variants/{variantId:long}")]
    public ActionResult<ApiResponse<List<AdminProductVariantDto>>> DeleteProductVariant(long productId, long variantId)
    {
        if (!IsCmsAdmin()) return Forbid();
        _service.DeleteProductVariant(productId, variantId);
        return Ok(new ApiResponse<List<AdminProductVariantDto>> { Success = true, Data = _service.GetProductVariants(productId) });
    }

    [HttpPost("products/bulk-import")]
    [RequestSizeLimit(30_000_000)]
    public async Task<ActionResult<ApiResponse<object>>> StartBulkImport(IFormFile file)
    {
        if (!IsCmsAdmin()) return Forbid();
        if (file == null || file.Length == 0)
            return BadRequest(new ApiResponse<object> { Success = false, Message = "Please select a CSV file.", StatusCode = 400 });

        using var reader = new StreamReader(file.OpenReadStream());
        var csv = await reader.ReadToEndAsync();
        var user = User.Identity?.Name ?? "Admin";
        var jobId = _service.StartBulkImport(file.FileName, csv, user);
        return Ok(new ApiResponse<object> { Success = true, Message = "Bulk import started in background.", Data = new { jobId } });
    }

    [HttpGet("products/bulk-import/{jobId:guid}")]
    public ActionResult<ApiResponse<AdminBulkImportJobDto>> GetBulkImportJob(Guid jobId)
    {
        if (!IsCmsAdmin()) return Forbid();
        var job = _service.GetBulkImportJob(jobId);
        if (job == null) return NotFound(new ApiResponse<object> { Success = false, Message = "Import job not found.", StatusCode = 404 });
        return Ok(new ApiResponse<AdminBulkImportJobDto> { Success = true, Data = job });
    }

    [HttpGet("products/bulk-import")]
    public ActionResult<ApiResponse<List<AdminBulkImportJobDto>>> GetBulkImportHistory()
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<AdminBulkImportJobDto>> { Success = true, Data = _service.GetBulkImportHistory() });
    }

    [HttpGet("taxonomy")]
    public ActionResult<ApiResponse<AdminCategoriesAndBrandsDto>> GetTaxonomy()
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<AdminCategoriesAndBrandsDto> { Success = true, Data = _service.GetCategoriesAndBrands() });
    }

    [HttpPost("categories")]
    public ActionResult<ApiResponse<object>> UpsertCategory([FromBody] AdminUpsertCategoryRequest request)
    {
        if (!IsCmsAdmin()) return Forbid();
        var id = _service.UpsertCategory(request);
        return Ok(new ApiResponse<object> { Success = true, Message = "Category saved.", Data = new { categoryId = id } });
    }

    [HttpPost("brands")]
    public ActionResult<ApiResponse<object>> UpsertBrand([FromBody] AdminUpsertBrandRequest request)
    {
        if (!IsCmsAdmin()) return Forbid();
        var id = _service.UpsertBrand(request);
        return Ok(new ApiResponse<object> { Success = true, Message = "Brand saved.", Data = new { brandId = id } });
    }

    [HttpGet("orders")]
    public ActionResult<ApiResponse<List<AdminFitOrderDto>>> GetOrders([FromQuery] string? search = null, [FromQuery] string? status = null)
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<AdminFitOrderDto>> { Success = true, Data = _service.GetOrders(search, status) });
    }

    [HttpPatch("orders/{orderId:long}/status")]
    public ActionResult<ApiResponse<object>> UpdateOrderStatus(long orderId, [FromQuery] string status)
    {
        if (!IsCmsAdmin()) return Forbid();
        var user = User.Identity?.Name ?? "Admin";
        var ok = _service.UpdateOrderStatus(orderId, status, user);
        if (!ok) return NotFound(new ApiResponse<object> { Success = false, Message = "Order not found.", StatusCode = 404 });
        return Ok(new ApiResponse<object> { Success = true, Message = "Order status updated." });
    }

    [HttpGet("orders/{orderId:long}/detail")]
    public ActionResult<ApiResponse<AdminOrderDetailDto>> GetOrderDetail(long orderId)
    {
        if (!IsCmsAdmin()) return Forbid();
        var detail = _service.GetOrderDetail(orderId);
        if (detail == null) return NotFound(new ApiResponse<object> { Success = false, Message = "Order not found.", StatusCode = 404 });
        return Ok(new ApiResponse<AdminOrderDetailDto> { Success = true, Data = detail });
    }

    [HttpPost("orders/{orderId:long}/note")]
    public ActionResult<ApiResponse<object>> SaveOrderNote(long orderId, [FromBody] AdminOrderNoteRequest request)
    {
        if (!IsCmsAdmin()) return Forbid();
        var ok = _service.SaveOrderNote(orderId, request.Note);
        if (!ok) return NotFound(new ApiResponse<object> { Success = false, Message = "Order not found.", StatusCode = 404 });
        return Ok(new ApiResponse<object> { Success = true, Message = "Internal note saved." });
    }

    [HttpPost("orders/{orderId:long}/cancel")]
    public ActionResult<ApiResponse<object>> CancelOrder(long orderId, [FromBody] AdminOrderCancelRequest request)
    {
        if (!IsCmsAdmin()) return Forbid();
        var user = User.Identity?.Name ?? "Admin";
        var ok = _service.CancelOrderWithReason(orderId, request.Reason, user);
        if (!ok) return BadRequest(new ApiResponse<object> { Success = false, Message = "Order cannot be cancelled or was not found.", StatusCode = 400 });
        return Ok(new ApiResponse<object> { Success = true, Message = "Order cancelled and stock restored." });
    }

    [HttpPost("orders/{orderId:long}/refund")]
    public ActionResult<ApiResponse<object>> InitiateOrderRefund(long orderId, [FromBody] AdminInitiateRefundRequest request)
    {
        if (!IsCmsAdmin()) return Forbid();
        var user = User.Identity?.Name ?? "Admin";
        var (ok, msg) = _service.InitiateOrderRefund(orderId, request.Amount, request.Reason, user);
        if (!ok) return BadRequest(new ApiResponse<object> { Success = false, Message = msg, StatusCode = 400 });
        return Ok(new ApiResponse<object> { Success = true, Message = msg });
    }

    [HttpGet("customers")]
    public ActionResult<ApiResponse<List<AdminFitCustomerDto>>> GetCustomers()
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<AdminFitCustomerDto>> { Success = true, Data = _service.GetCustomers() });
    }

    [HttpGet("customers/{customerId:long}/detail")]
    public ActionResult<ApiResponse<AdminCustomerDetailDto>> GetCustomerDetail(long customerId)
    {
        if (!IsCmsAdmin()) return Forbid();
        var detail = _service.GetCustomerDetail(customerId);
        if (detail == null) return NotFound(new ApiResponse<object> { Success = false, Message = "Customer not found.", StatusCode = 404 });
        return Ok(new ApiResponse<AdminCustomerDetailDto> { Success = true, Data = detail });
    }

    [HttpPut("customers/{customerId:long}")]
    public ActionResult<ApiResponse<object>> UpdateCustomer(long customerId, [FromBody] AdminUpdateCustomerRequest request)
    {
        if (!IsCmsAdmin()) return Forbid();
        var ok = _service.UpdateCustomer(customerId, request);
        if (!ok) return NotFound(new ApiResponse<object> { Success = false, Message = "Customer not found.", StatusCode = 404 });
        return Ok(new ApiResponse<object> { Success = true, Message = "Customer updated." });
    }

    [HttpGet("settings")]
    public ActionResult<ApiResponse<List<AdminFeatureSettingDto>>> GetFeatureSettings()
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<AdminFeatureSettingDto>> { Success = true, Data = _service.GetFeatureSettings() });
    }

    [HttpPut("settings")]
    public ActionResult<ApiResponse<AdminFeatureSettingDto>> UpsertFeatureSetting([FromBody] AdminUpsertFeatureSettingRequest request)
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<AdminFeatureSettingDto> { Success = true, Message = "Setting saved.", Data = _service.UpsertFeatureSetting(request.SettingKey, request.SettingValue) });
    }

    [HttpGet("orders/{orderId:long}/items")]
    public ActionResult<ApiResponse<List<AdminOrderItemDto>>> GetOrderItems(long orderId)
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<AdminOrderItemDto>> { Success = true, Data = _service.GetOrderItems(orderId) });
    }

    [HttpPatch("customers/{customerId:long}/active")]
    public ActionResult<ApiResponse<object>> SetCustomerActive(long customerId, [FromQuery] bool isActive)
    {
        if (!IsCmsAdmin()) return Forbid();
        var ok = _service.SetCustomerActive(customerId, isActive);
        if (!ok) return NotFound(new ApiResponse<object> { Success = false, Message = "Customer not found.", StatusCode = 404 });
        return Ok(new ApiResponse<object> { Success = true, Message = "Customer status updated." });
    }

    [HttpGet("inventory/transactions")]
    public ActionResult<ApiResponse<List<AdminInventoryTransactionDto>>> GetInventoryTransactions()
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<AdminInventoryTransactionDto>> { Success = true, Data = _service.GetInventoryTransactions() });
    }

    [HttpPost("inventory/adjust")]
    public ActionResult<ApiResponse<object>> AdjustProductStock([FromBody] AdminAdjustStockRequest request)
    {
        if (!IsCmsAdmin()) return Forbid();
        var user = User.Identity?.Name ?? "Admin";
        var ok = _service.AdjustProductStock(request.ProductId, request.DeltaQuantity, request.Reason, user);
        if (!ok) return NotFound(new ApiResponse<object> { Success = false, Message = "Product not found.", StatusCode = 404 });
        return Ok(new ApiResponse<object> { Success = true, Message = "Stock adjusted successfully." });
    }

    [HttpGet("inventory/warehouses")]
    public ActionResult<ApiResponse<List<AdminWarehouseDto>>> GetWarehouses()
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<AdminWarehouseDto>> { Success = true, Data = _service.GetWarehouses() });
    }

    [HttpPost("inventory/warehouses")]
    public ActionResult<ApiResponse<object>> UpsertWarehouse([FromBody] AdminWarehouseDto request)
    {
        if (!IsCmsAdmin()) return Forbid();
        var id = _service.UpsertWarehouse(request);
        return Ok(new ApiResponse<object> { Success = true, Message = "Warehouse saved.", Data = new { warehouseId = id } });
    }

    [HttpGet("inventory/stock")]
    public ActionResult<ApiResponse<List<AdminProductStockDto>>> GetProductStockDetails([FromQuery] int? warehouseId = null, [FromQuery] string? search = null)
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<AdminProductStockDto>> { Success = true, Data = _service.GetProductStockDetails(warehouseId, search) });
    }

    [HttpPost("inventory/entry")]
    public ActionResult<ApiResponse<object>> RecordStockEntry([FromBody] AdminStockEntryRequest request)
    {
        if (!IsCmsAdmin()) return Forbid();
        var user = User.Identity?.Name ?? "Admin";
        _service.RecordStockEntry(request, user);
        return Ok(new ApiResponse<object> { Success = true, Message = "Stock entry recorded." });
    }

    [HttpPost("inventory/transfer")]
    public ActionResult<ApiResponse<object>> TransferStock([FromBody] AdminStockTransferRequest request)
    {
        if (!IsCmsAdmin()) return Forbid();
        var user = User.Identity?.Name ?? "Admin";
        var (ok, msg) = _service.TransferStock(request, user);
        if (!ok) return BadRequest(new ApiResponse<object> { Success = false, Message = msg, StatusCode = 400 });
        return Ok(new ApiResponse<object> { Success = true, Message = msg });
    }

    [HttpGet("payments")]
    public ActionResult<ApiResponse<List<AdminPaymentTransactionDto>>> GetPaymentTransactions()
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<AdminPaymentTransactionDto>> { Success = true, Data = _service.GetPaymentTransactions() });
    }

    [HttpGet("refunds")]
    public ActionResult<ApiResponse<List<AdminPaymentRefundDto>>> GetPaymentRefunds()
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<AdminPaymentRefundDto>> { Success = true, Data = _service.GetPaymentRefunds() });
    }

    [HttpPatch("refunds/{refundId:long}/status")]
    public ActionResult<ApiResponse<object>> UpdateRefundStatus(long refundId, [FromQuery] string status)
    {
        if (!IsCmsAdmin()) return Forbid();
        var ok = _service.UpdateRefundStatus(refundId, status);
        if (!ok) return NotFound(new ApiResponse<object> { Success = false, Message = "Refund not found.", StatusCode = 404 });
        return Ok(new ApiResponse<object> { Success = true, Message = "Refund status updated." });
    }

    [HttpGet("coupons")]
    public ActionResult<ApiResponse<List<AdminCouponDto>>> GetCoupons()
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<AdminCouponDto>> { Success = true, Data = _service.GetCoupons() });
    }

    [HttpPost("coupons")]
    public ActionResult<ApiResponse<object>> UpsertCoupon([FromBody] AdminCouponDto request)
    {
        if (!IsCmsAdmin()) return Forbid();
        var id = _service.UpsertCoupon(request);
        return Ok(new ApiResponse<object> { Success = true, Message = "Coupon saved.", Data = new { couponId = id } });
    }

    [HttpPatch("coupons/{couponId:int}/active")]
    public ActionResult<ApiResponse<object>> SetCouponActive(int couponId, [FromQuery] bool isActive)
    {
        if (!IsCmsAdmin()) return Forbid();
        var ok = _service.SetCouponActive(couponId, isActive);
        if (!ok) return NotFound(new ApiResponse<object> { Success = false, Message = "Coupon not found.", StatusCode = 404 });
        return Ok(new ApiResponse<object> { Success = true, Message = "Coupon status updated." });
    }

    [HttpGet("reviews")]
    public ActionResult<ApiResponse<List<AdminProductReviewDto>>> GetReviews()
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<AdminProductReviewDto>> { Success = true, Data = _service.GetReviews() });
    }

    [HttpPatch("reviews/{reviewId:long}/approve")]
    public ActionResult<ApiResponse<object>> SetReviewApproved(long reviewId, [FromQuery] bool isApproved)
    {
        if (!IsCmsAdmin()) return Forbid();
        var ok = _service.SetReviewApproved(reviewId, isApproved);
        if (!ok) return NotFound(new ApiResponse<object> { Success = false, Message = "Review not found.", StatusCode = 404 });
        return Ok(new ApiResponse<object> { Success = true, Message = "Review status updated." });
    }

    [HttpGet("promotions")]
    public ActionResult<ApiResponse<List<AdminPromotionDto>>> GetPromotions()
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<AdminPromotionDto>> { Success = true, Data = _service.GetPromotions() });
    }

    [HttpPost("promotions")]
    public ActionResult<ApiResponse<object>> UpsertPromotion([FromBody] AdminPromotionDto request)
    {
        if (!IsCmsAdmin()) return Forbid();
        var id = _service.UpsertPromotion(request);
        return Ok(new ApiResponse<object> { Success = true, Message = "Promotion saved.", Data = new { promotionId = id } });
    }

    [HttpPatch("promotions/{promotionId:int}/active")]
    public ActionResult<ApiResponse<object>> SetPromotionActive(int promotionId, [FromQuery] bool isActive)
    {
        if (!IsCmsAdmin()) return Forbid();
        var ok = _service.SetPromotionActive(promotionId, isActive);
        if (!ok) return NotFound(new ApiResponse<object> { Success = false, Message = "Promotion not found.", StatusCode = 404 });
        return Ok(new ApiResponse<object> { Success = true, Message = "Promotion status updated." });
    }

    [HttpPatch("products/{productId:long}/flags")]
    public ActionResult<ApiResponse<object>> SetProductFlags(long productId, [FromBody] AdminProductFlagsRequest request)
    {
        if (!IsCmsAdmin()) return Forbid();
        var ok = _service.SetProductFlags(productId, request);
        if (!ok) return NotFound(new ApiResponse<object> { Success = false, Message = "Product not found.", StatusCode = 404 });
        return Ok(new ApiResponse<object> { Success = true, Message = "Product merchandising flags updated." });
    }

    [HttpGet("cms/sections")]
    public ActionResult<ApiResponse<List<AdminCmsSectionDto>>> GetCmsSections() => !IsCmsAdmin() ? Forbid() : Ok(new ApiResponse<List<AdminCmsSectionDto>> { Success = true, Data = _service.GetCmsSections() });
    [HttpPost("cms/sections")]
    public ActionResult<ApiResponse<object>> UpsertCmsSection([FromBody] AdminCmsSectionDto req) => !IsCmsAdmin() ? Forbid() : Ok(new ApiResponse<object> { Success = true, Message = "Section saved.", Data = new { id = _service.UpsertCmsSection(req) } });
    [HttpDelete("cms/sections/{id:int}")]
    public ActionResult<ApiResponse<object>> DeleteCmsSection(int id) => !IsCmsAdmin() ? Forbid() : Ok(new ApiResponse<object> { Success = _service.DeleteCmsSection(id), Message = "Section deleted." });

    [HttpGet("cms/banners")]
    public ActionResult<ApiResponse<List<AdminCmsBannerDto>>> GetCmsBanners() => !IsCmsAdmin() ? Forbid() : Ok(new ApiResponse<List<AdminCmsBannerDto>> { Success = true, Data = _service.GetCmsBanners() });
    [HttpPost("cms/banners")]
    public ActionResult<ApiResponse<object>> UpsertCmsBanner([FromBody] AdminCmsBannerDto req) => !IsCmsAdmin() ? Forbid() : Ok(new ApiResponse<object> { Success = true, Message = "Banner saved.", Data = new { id = _service.UpsertCmsBanner(req) } });
    [HttpDelete("cms/banners/{id:int}")]
    public ActionResult<ApiResponse<object>> DeleteCmsBanner(int id) => !IsCmsAdmin() ? Forbid() : Ok(new ApiResponse<object> { Success = _service.DeleteCmsBanner(id), Message = "Banner deleted." });

    [HttpGet("cms/pages")]
    public ActionResult<ApiResponse<List<AdminCmsPageDto>>> GetCmsPages() => !IsCmsAdmin() ? Forbid() : Ok(new ApiResponse<List<AdminCmsPageDto>> { Success = true, Data = _service.GetCmsPages() });
    [HttpPost("cms/pages")]
    public ActionResult<ApiResponse<object>> UpsertCmsPage([FromBody] AdminCmsPageDto req) => !IsCmsAdmin() ? Forbid() : Ok(new ApiResponse<object> { Success = true, Message = "Page saved.", Data = new { id = _service.UpsertCmsPage(req) } });
    [HttpDelete("cms/pages/{id:int}")]
    public ActionResult<ApiResponse<object>> DeleteCmsPage(int id) => !IsCmsAdmin() ? Forbid() : Ok(new ApiResponse<object> { Success = _service.DeleteCmsPage(id), Message = "Page unpublished." });

    [HttpGet("cms/menus")]
    public ActionResult<ApiResponse<List<AdminCmsMenuDto>>> GetCmsMenus() => !IsCmsAdmin() ? Forbid() : Ok(new ApiResponse<List<AdminCmsMenuDto>> { Success = true, Data = _service.GetCmsMenus() });
    [HttpPost("cms/menus")]
    public ActionResult<ApiResponse<object>> UpsertCmsMenu([FromBody] AdminCmsMenuDto req) => !IsCmsAdmin() ? Forbid() : Ok(new ApiResponse<object> { Success = true, Message = "Menu saved.", Data = new { id = _service.UpsertCmsMenu(req) } });
    [HttpDelete("cms/menus/{id:int}")]
    public ActionResult<ApiResponse<object>> DeleteCmsMenu(int id) => !IsCmsAdmin() ? Forbid() : Ok(new ApiResponse<object> { Success = _service.DeleteCmsMenu(id), Message = "Menu deleted." });

    [HttpGet("notifications")]
    public ActionResult<ApiResponse<List<AdminNotificationTemplateDto>>> GetNotificationTemplates()
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<List<AdminNotificationTemplateDto>> { Success = true, Data = _service.GetNotificationTemplates() });
    }

    [HttpPut("notifications")]
    public ActionResult<ApiResponse<object>> UpsertNotificationTemplate([FromBody] AdminNotificationTemplateDto request)
    {
        if (!IsCmsAdmin()) return Forbid();
        var ok = _service.UpsertNotificationTemplate(request);
        if (!ok) return NotFound(new ApiResponse<object> { Success = false, Message = "Template not found.", StatusCode = 404 });
        return Ok(new ApiResponse<object> { Success = true, Message = "Notification template saved." });
    }

    [HttpGet("dashboard")]
    public ActionResult<ApiResponse<AdminDashboardDto>> GetDashboard(
        [FromQuery] string? range = "last30days",
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null)
    {
        if (!IsCmsAdmin()) return Forbid();
        return Ok(new ApiResponse<AdminDashboardDto>
        {
            Success = true,
            Data = _service.GetDashboard(range, from, to)
        });
    }
}
