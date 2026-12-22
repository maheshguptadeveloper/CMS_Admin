using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.DAL.Repositories.FitGraph;

public interface IMyProductsDal
{
    (List<MyOwnedProductDto> Products, int MaintenanceDueCount) GetAllOwnedProducts(long customerId);
    long RegisterOwnedProduct(long customerId, RegisterMyProductRequest request);
    bool UpdateOwnedProduct(long ownedProductId, long customerId, UpdateMyProductRequest request);
    bool DeleteOwnedProduct(long ownedProductId, long customerId);

    List<MyProductMaintenanceDto> GetMaintenance(long ownedProductId, long customerId);
    long AddMaintenance(long ownedProductId, long customerId, AddMaintenanceRequest request);
    bool UpdateMaintenanceStatus(long maintenanceId, long customerId, string status);

    List<MyProductServiceRecordDto> GetServiceHistory(long ownedProductId, long customerId);
    long AddServiceRecord(long ownedProductId, long customerId, AddServiceRecordRequest request);

    List<MyProductDocumentDto> GetDocuments(long ownedProductId, long customerId);
    long AddDocument(long ownedProductId, long customerId, string documentType, string originalFileName, string storedFileName, string contentType, long fileSizeBytes);
    MyProductDocumentDto? GetDocumentById(long documentId, long customerId);
    bool DeleteDocument(long documentId, long customerId);

    List<MyProductActivityDto> GetActivity(long customerId, long? ownedProductId = null);
}
