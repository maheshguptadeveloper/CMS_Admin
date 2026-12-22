using CMS_Admin.Models.FitGraph;
using Microsoft.AspNetCore.Http;

namespace CMS_Admin.BAL.Services.FitGraph;

public interface IMyProductsService
{
    MyProductsDashboardDto GetDashboard(long customerId);
    MyOwnedProductDetailDto? GetProductDetail(long ownedProductId, long customerId);
    long RegisterOwnedProduct(long customerId, RegisterMyProductRequest request);
    bool UpdateOwnedProduct(long ownedProductId, long customerId, UpdateMyProductRequest request);
    bool DeleteOwnedProduct(long ownedProductId, long customerId);

    List<MyProductMaintenanceDto> GetMaintenance(long ownedProductId, long customerId);
    long AddMaintenance(long ownedProductId, long customerId, AddMaintenanceRequest request);
    bool UpdateMaintenanceStatus(long maintenanceId, long customerId, string status);

    List<MyProductServiceRecordDto> GetServiceHistory(long ownedProductId, long customerId);
    long AddServiceRecord(long ownedProductId, long customerId, AddServiceRecordRequest request);

    List<MyProductDocumentDto> GetDocuments(long ownedProductId, long customerId);
    Task<MyProductDocumentDto?> UploadDocumentAsync(long ownedProductId, long customerId, string documentType, IFormFile file, string contentRootPath);
    Task<MyProductDocumentDownloadDto?> DownloadDocumentAsync(long documentId, long customerId, string contentRootPath);
    bool DeleteDocument(long documentId, long customerId, string contentRootPath);

    List<MyProductActivityDto> GetActivity(long customerId, long? ownedProductId = null);
    Task<AskMyProductsResponseDto> AskAboutMyProductsAsync(long customerId, AskMyProductsRequest request, CancellationToken ct = default);
    List<MyProductUpgradeDto> GetUpgradeRecommendations(long customerId, long? ownedProductId = null);
}
