using System.Data;
using Microsoft.Data.SqlClient;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.DAL.Repositories.FitGraph;

public class MyProductsDal : IMyProductsDal
{
    private readonly IDbConnectionFactory _connectionFactory;

    public MyProductsDal(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public (List<MyOwnedProductDto> Products, int MaintenanceDueCount) GetAllOwnedProducts(long customerId)
    {
        var list = new List<MyOwnedProductDto>();
        int maintenanceDueCount = 0;

        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.use_MyProducts_GetAll", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;

        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new MyOwnedProductDto
            {
                CustomerOwnedProductId = reader.GetInt64(reader.GetOrdinal("CustomerOwnedProductId")),
                CustomerId = reader.GetInt64(reader.GetOrdinal("CustomerId")),
                ProductId = GetNullableInt64(reader, "ProductId"),
                ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                BrandName = GetNullableString(reader, "BrandName"),
                CategoryName = GetNullableString(reader, "CategoryName"),
                CustomModel = GetNullableString(reader, "CustomModel"),
                SKU = GetNullableString(reader, "SKU"),
                PrimaryImageUrl = GetNullableString(reader, "PrimaryImageUrl"),
                SerialNumber = GetNullableString(reader, "SerialNumber"),
                PurchaseDate = GetNullableDateTime(reader, "PurchaseDate"),
                PurchaseSource = GetNullableString(reader, "PurchaseSource"),
                PurchasePrice = GetNullableDecimal(reader, "PurchasePrice"),
                WarrantyEndDate = GetNullableDateTime(reader, "WarrantyEndDate"),
                WarrantyProvider = GetNullableString(reader, "WarrantyProvider"),
                WarrantyDurationMonths = GetNullableInt32(reader, "WarrantyDurationMonths"),
                OwnershipStatus = reader.GetString(reader.GetOrdinal("OwnershipStatus")),
                ConditionStatus = GetNullableString(reader, "ConditionStatus") ?? "Good",
                Notes = GetNullableString(reader, "Notes"),
                IsManualEntry = reader.GetBoolean(reader.GetOrdinal("IsManualEntry")),
                CreatedAtUtc = reader.GetDateTime(reader.GetOrdinal("CreatedAtUtc")),
                WarrantyStatus = GetNullableString(reader, "WarrantyStatus") ?? "Unknown"
            });
        }

        if (reader.NextResult() && reader.Read())
        {
            maintenanceDueCount = reader.GetInt32(reader.GetOrdinal("MaintenanceDueCount"));
        }

        return (list, maintenanceDueCount);
    }

    public long RegisterOwnedProduct(long customerId, RegisterMyProductRequest request)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.use_MyProducts_Register", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;
        cmd.Parameters.Add("@ProductId", SqlDbType.BigInt).Value = (object?)request.ProductId ?? DBNull.Value;
        cmd.Parameters.Add("@CustomProductName", SqlDbType.NVarChar, 200).Value = (object?)request.CustomProductName ?? DBNull.Value;
        cmd.Parameters.Add("@CustomBrand", SqlDbType.NVarChar, 120).Value = (object?)request.CustomBrand ?? DBNull.Value;
        cmd.Parameters.Add("@CustomCategory", SqlDbType.NVarChar, 120).Value = (object?)request.CustomCategory ?? DBNull.Value;
        cmd.Parameters.Add("@CustomModel", SqlDbType.NVarChar, 150).Value = (object?)request.CustomModel ?? DBNull.Value;
        cmd.Parameters.Add("@SerialNumber", SqlDbType.NVarChar, 100).Value = (object?)request.SerialNumber ?? DBNull.Value;
        cmd.Parameters.Add("@PurchaseDate", SqlDbType.Date).Value = (object?)request.PurchaseDate?.Date ?? DBNull.Value;
        cmd.Parameters.Add("@PurchaseSource", SqlDbType.NVarChar, 120).Value = (object?)request.PurchaseSource ?? DBNull.Value;
        var priceParam = cmd.Parameters.Add("@PurchasePrice", SqlDbType.Decimal);
        priceParam.Precision = 12;
        priceParam.Scale = 2;
        priceParam.Value = (object?)request.PurchasePrice ?? DBNull.Value;
        cmd.Parameters.Add("@WarrantyEndDate", SqlDbType.Date).Value = (object?)request.WarrantyEndDate?.Date ?? DBNull.Value;
        cmd.Parameters.Add("@WarrantyProvider", SqlDbType.NVarChar, 150).Value = (object?)request.WarrantyProvider ?? DBNull.Value;
        cmd.Parameters.Add("@WarrantyDurationMonths", SqlDbType.Int).Value = (object?)request.WarrantyDurationMonths ?? DBNull.Value;
        cmd.Parameters.Add("@ConditionStatus", SqlDbType.NVarChar, 40).Value = (object?)request.ConditionStatus ?? DBNull.Value;
        cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value = (object?)request.Notes ?? DBNull.Value;

        conn.Open();
        var result = cmd.ExecuteScalar();
        return result != null && result != DBNull.Value ? Convert.ToInt64(result) : 0;
    }

    public bool UpdateOwnedProduct(long ownedProductId, long customerId, UpdateMyProductRequest request)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.use_MyProducts_Update", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@CustomerOwnedProductId", SqlDbType.BigInt).Value = ownedProductId;
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;
        cmd.Parameters.Add("@CustomModel", SqlDbType.NVarChar, 150).Value = (object?)request.CustomModel ?? DBNull.Value;
        cmd.Parameters.Add("@SerialNumber", SqlDbType.NVarChar, 100).Value = (object?)request.SerialNumber ?? DBNull.Value;
        cmd.Parameters.Add("@PurchaseDate", SqlDbType.Date).Value = (object?)request.PurchaseDate?.Date ?? DBNull.Value;
        cmd.Parameters.Add("@PurchaseSource", SqlDbType.NVarChar, 120).Value = (object?)request.PurchaseSource ?? DBNull.Value;
        var priceParam = cmd.Parameters.Add("@PurchasePrice", SqlDbType.Decimal);
        priceParam.Precision = 12;
        priceParam.Scale = 2;
        priceParam.Value = (object?)request.PurchasePrice ?? DBNull.Value;
        cmd.Parameters.Add("@WarrantyEndDate", SqlDbType.Date).Value = (object?)request.WarrantyEndDate?.Date ?? DBNull.Value;
        cmd.Parameters.Add("@WarrantyProvider", SqlDbType.NVarChar, 150).Value = (object?)request.WarrantyProvider ?? DBNull.Value;
        cmd.Parameters.Add("@WarrantyDurationMonths", SqlDbType.Int).Value = (object?)request.WarrantyDurationMonths ?? DBNull.Value;
        cmd.Parameters.Add("@ConditionStatus", SqlDbType.NVarChar, 40).Value = (object?)request.ConditionStatus ?? DBNull.Value;
        cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value = (object?)request.Notes ?? DBNull.Value;

        conn.Open();
        var result = cmd.ExecuteScalar();
        return result != null && result != DBNull.Value && Convert.ToInt32(result) > 0;
    }

    public bool DeleteOwnedProduct(long ownedProductId, long customerId)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.use_Compat_DeleteOwnedProduct", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@CustomerOwnedProductId", SqlDbType.BigInt).Value = ownedProductId;
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;

        conn.Open();
        var result = cmd.ExecuteScalar();
        return result != null && result != DBNull.Value && Convert.ToInt32(result) > 0;
    }

    public List<MyProductMaintenanceDto> GetMaintenance(long ownedProductId, long customerId)
    {
        var list = new List<MyProductMaintenanceDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.use_MyProducts_GetMaintenance", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@CustomerOwnedProductId", SqlDbType.BigInt).Value = ownedProductId;
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;

        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new MyProductMaintenanceDto
            {
                MaintenanceId = reader.GetInt64(reader.GetOrdinal("MaintenanceId")),
                CustomerOwnedProductId = reader.GetInt64(reader.GetOrdinal("CustomerOwnedProductId")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                Notes = GetNullableString(reader, "Notes"),
                DueDate = GetNullableDateTime(reader, "DueDate"),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                CompletedAtUtc = GetNullableDateTime(reader, "CompletedAtUtc"),
                CreatedAtUtc = reader.GetDateTime(reader.GetOrdinal("CreatedAtUtc"))
            });
        }
        return list;
    }

    public long AddMaintenance(long ownedProductId, long customerId, AddMaintenanceRequest request)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.use_MyProducts_AddMaintenance", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@CustomerOwnedProductId", SqlDbType.BigInt).Value = ownedProductId;
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;
        cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = request.Title;
        cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value = (object?)request.Notes ?? DBNull.Value;
        cmd.Parameters.Add("@DueDate", SqlDbType.Date).Value = (object?)request.DueDate?.Date ?? DBNull.Value;

        conn.Open();
        var result = cmd.ExecuteScalar();
        return result != null && result != DBNull.Value ? Convert.ToInt64(result) : 0;
    }

    public bool UpdateMaintenanceStatus(long maintenanceId, long customerId, string status)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.use_MyProducts_UpdateMaintenanceStatus", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@MaintenanceId", SqlDbType.BigInt).Value = maintenanceId;
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;
        cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = status;

        conn.Open();
        var result = cmd.ExecuteScalar();
        return result != null && result != DBNull.Value && Convert.ToInt32(result) > 0;
    }

    public List<MyProductServiceRecordDto> GetServiceHistory(long ownedProductId, long customerId)
    {
        var list = new List<MyProductServiceRecordDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.use_MyProducts_GetServiceHistory", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@CustomerOwnedProductId", SqlDbType.BigInt).Value = ownedProductId;
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;

        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new MyProductServiceRecordDto
            {
                ServiceHistoryId = reader.GetInt64(reader.GetOrdinal("ServiceHistoryId")),
                CustomerOwnedProductId = reader.GetInt64(reader.GetOrdinal("CustomerOwnedProductId")),
                ServiceDate = reader.GetDateTime(reader.GetOrdinal("ServiceDate")),
                ServiceProvider = GetNullableString(reader, "ServiceProvider"),
                IssueDescription = reader.GetString(reader.GetOrdinal("IssueDescription")),
                RepairDetails = GetNullableString(reader, "RepairDetails"),
                Cost = GetNullableDecimal(reader, "Cost"),
                Notes = GetNullableString(reader, "Notes"),
                CreatedAtUtc = reader.GetDateTime(reader.GetOrdinal("CreatedAtUtc"))
            });
        }
        return list;
    }

    public long AddServiceRecord(long ownedProductId, long customerId, AddServiceRecordRequest request)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.use_MyProducts_AddServiceRecord", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@CustomerOwnedProductId", SqlDbType.BigInt).Value = ownedProductId;
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;
        cmd.Parameters.Add("@ServiceDate", SqlDbType.Date).Value = request.ServiceDate.Date;
        cmd.Parameters.Add("@ServiceProvider", SqlDbType.NVarChar, 150).Value = (object?)request.ServiceProvider ?? DBNull.Value;
        cmd.Parameters.Add("@IssueDescription", SqlDbType.NVarChar, 500).Value = request.IssueDescription;
        cmd.Parameters.Add("@RepairDetails", SqlDbType.NVarChar, 1000).Value = (object?)request.RepairDetails ?? DBNull.Value;
        var costParam = cmd.Parameters.Add("@Cost", SqlDbType.Decimal);
        costParam.Precision = 12;
        costParam.Scale = 2;
        costParam.Value = (object?)request.Cost ?? DBNull.Value;
        cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value = (object?)request.Notes ?? DBNull.Value;

        conn.Open();
        var result = cmd.ExecuteScalar();
        return result != null && result != DBNull.Value ? Convert.ToInt64(result) : 0;
    }

    public List<MyProductDocumentDto> GetDocuments(long ownedProductId, long customerId)
    {
        var list = new List<MyProductDocumentDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.use_MyProducts_GetDocuments", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@CustomerOwnedProductId", SqlDbType.BigInt).Value = ownedProductId;
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;

        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(ReadDocument(reader));
        }
        return list;
    }

    public long AddDocument(long ownedProductId, long customerId, string documentType, string originalFileName, string storedFileName, string contentType, long fileSizeBytes)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.use_MyProducts_AddDocument", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@CustomerOwnedProductId", SqlDbType.BigInt).Value = ownedProductId;
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;
        cmd.Parameters.Add("@DocumentType", SqlDbType.NVarChar, 60).Value = documentType;
        cmd.Parameters.Add("@OriginalFileName", SqlDbType.NVarChar, 255).Value = originalFileName;
        cmd.Parameters.Add("@StoredFileName", SqlDbType.NVarChar, 255).Value = storedFileName;
        cmd.Parameters.Add("@ContentType", SqlDbType.NVarChar, 120).Value = contentType;
        cmd.Parameters.Add("@FileSizeBytes", SqlDbType.BigInt).Value = fileSizeBytes;

        conn.Open();
        var result = cmd.ExecuteScalar();
        return result != null && result != DBNull.Value ? Convert.ToInt64(result) : 0;
    }

    public MyProductDocumentDto? GetDocumentById(long documentId, long customerId)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.use_MyProducts_GetDocumentById", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@DocumentId", SqlDbType.BigInt).Value = documentId;
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;

        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? ReadDocument(reader) : null;
    }

    public bool DeleteDocument(long documentId, long customerId)
    {
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.use_MyProducts_DeleteDocument", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@DocumentId", SqlDbType.BigInt).Value = documentId;
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;

        conn.Open();
        var result = cmd.ExecuteScalar();
        return result != null && result != DBNull.Value && Convert.ToInt32(result) > 0;
    }

    public List<MyProductActivityDto> GetActivity(long customerId, long? ownedProductId = null)
    {
        var list = new List<MyProductActivityDto>();
        using var conn = _connectionFactory.CreateConnection();
        using var cmd = new SqlCommand("fit.use_MyProducts_GetActivity", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;
        cmd.Parameters.Add("@CustomerOwnedProductId", SqlDbType.BigInt).Value = (object?)ownedProductId ?? DBNull.Value;

        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new MyProductActivityDto
            {
                ActivityId = reader.GetInt64(reader.GetOrdinal("ActivityId")),
                CustomerId = customerId,
                CustomerOwnedProductId = GetNullableInt64(reader, "CustomerOwnedProductId"),
                ProductName = null,
                ActivityType = reader.GetString(reader.GetOrdinal("ActivityType")),
                Description = reader.GetString(reader.GetOrdinal("Description")),
                CreatedAtUtc = reader.GetDateTime(reader.GetOrdinal("CreatedAtUtc"))
            });
        }
        return list;
    }

    private static MyProductDocumentDto ReadDocument(SqlDataReader reader) => new()
    {
        DocumentId = reader.GetInt64(reader.GetOrdinal("DocumentId")),
        CustomerOwnedProductId = reader.GetInt64(reader.GetOrdinal("CustomerOwnedProductId")),
        DocumentType = reader.GetString(reader.GetOrdinal("DocumentType")),
        OriginalFileName = reader.GetString(reader.GetOrdinal("OriginalFileName")),
        StoredFileName = reader.GetString(reader.GetOrdinal("StoredFileName")),
        ContentType = reader.GetString(reader.GetOrdinal("ContentType")),
        FileSizeBytes = reader.GetInt64(reader.GetOrdinal("FileSizeBytes")),
        UploadedAtUtc = reader.GetDateTime(reader.GetOrdinal("UploadedAtUtc"))
    };

    private static string? GetNullableString(SqlDataReader r, string col)
    {
        var ord = r.GetOrdinal(col);
        return r.IsDBNull(ord) ? null : r.GetString(ord);
    }

    private static long? GetNullableInt64(SqlDataReader r, string col)
    {
        var ord = r.GetOrdinal(col);
        return r.IsDBNull(ord) ? null : r.GetInt64(ord);
    }

    private static int? GetNullableInt32(SqlDataReader r, string col)
    {
        var ord = r.GetOrdinal(col);
        return r.IsDBNull(ord) ? null : Convert.ToInt32(r.GetValue(ord));
    }

    private static decimal? GetNullableDecimal(SqlDataReader r, string col)
    {
        var ord = r.GetOrdinal(col);
        return r.IsDBNull(ord) ? null : r.GetDecimal(ord);
    }

    private static DateTime? GetNullableDateTime(SqlDataReader r, string col)
    {
        var ord = r.GetOrdinal(col);
        return r.IsDBNull(ord) ? null : r.GetDateTime(ord);
    }
}
