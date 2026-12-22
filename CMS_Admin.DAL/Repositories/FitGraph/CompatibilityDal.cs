using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.DAL.Repositories.FitGraph
{
    public class CompatibilityDal : ICompatibilityDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public CompatibilityDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<CompatibilityConnectionTypeDto> GetConnectionTypes()
        {
            var list = new List<CompatibilityConnectionTypeDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Compat_GetConnectionTypes", conn) { CommandType = CommandType.StoredProcedure };
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new CompatibilityConnectionTypeDto
                {
                    ConnectionTypeId = reader.GetInt32(reader.GetOrdinal("ConnectionTypeId")),
                    ConnectionCode = reader.GetString(reader.GetOrdinal("ConnectionCode")),
                    DisplayName = reader.GetString(reader.GetOrdinal("DisplayName")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description"))
                });
            }
            return list;
        }

        public List<CustomerOwnedProductDto> GetOwnedProducts(long customerId)
        {
            var list = new List<CustomerOwnedProductDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Compat_GetOwnedProducts", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new CustomerOwnedProductDto
                {
                    CustomerOwnedProductId = reader.GetInt64(reader.GetOrdinal("CustomerOwnedProductId")),
                    CustomerId = reader.GetInt64(reader.GetOrdinal("CustomerId")),
                    ProductId = reader.IsDBNull(reader.GetOrdinal("ProductId")) ? null : reader.GetInt64(reader.GetOrdinal("ProductId")),
                    ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                    BrandName = reader.GetString(reader.GetOrdinal("BrandName")),
                    CategoryName = reader.GetString(reader.GetOrdinal("CategoryName")),
                    Sku = reader.IsDBNull(reader.GetOrdinal("SKU")) ? null : reader.GetString(reader.GetOrdinal("SKU")),
                    PrimaryImageUrl = reader.IsDBNull(reader.GetOrdinal("PrimaryImageUrl")) ? null : reader.GetString(reader.GetOrdinal("PrimaryImageUrl")),
                    SerialNumber = reader.IsDBNull(reader.GetOrdinal("SerialNumber")) ? null : reader.GetString(reader.GetOrdinal("SerialNumber")),
                    PurchaseDate = reader.IsDBNull(reader.GetOrdinal("PurchaseDate")) ? null : reader.GetDateTime(reader.GetOrdinal("PurchaseDate")),
                    WarrantyEndDate = reader.IsDBNull(reader.GetOrdinal("WarrantyEndDate")) ? null : reader.GetDateTime(reader.GetOrdinal("WarrantyEndDate")),
                    OwnershipStatus = reader.GetString(reader.GetOrdinal("OwnershipStatus")),
                    Notes = reader.IsDBNull(reader.GetOrdinal("Notes")) ? null : reader.GetString(reader.GetOrdinal("Notes")),
                    IsManualEntry = reader.GetBoolean(reader.GetOrdinal("IsManualEntry")),
                    CreatedAtUtc = reader.GetDateTime(reader.GetOrdinal("CreatedAtUtc"))
                });
            }
            return list;
        }

        public long RegisterOwnedProduct(long customerId, RegisterOwnedProductRequest request)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Compat_RegisterOwnedProduct", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;
            cmd.Parameters.Add("@ProductId", SqlDbType.BigInt).Value = (object?)request.ProductId ?? DBNull.Value;
            cmd.Parameters.Add("@CustomProductName", SqlDbType.NVarChar, 250).Value = (object?)request.CustomProductName ?? DBNull.Value;
            cmd.Parameters.Add("@CustomBrand", SqlDbType.NVarChar, 160).Value = (object?)request.CustomBrand ?? DBNull.Value;
            cmd.Parameters.Add("@CustomCategory", SqlDbType.NVarChar, 160).Value = (object?)request.CustomCategory ?? DBNull.Value;
            cmd.Parameters.Add("@SerialNumber", SqlDbType.NVarChar, 120).Value = (object?)request.SerialNumber ?? DBNull.Value;
            cmd.Parameters.Add("@PurchaseDate", SqlDbType.Date).Value = (object?)request.PurchaseDate ?? DBNull.Value;
            cmd.Parameters.Add("@WarrantyEndDate", SqlDbType.Date).Value = (object?)request.WarrantyEndDate ?? DBNull.Value;
            cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value = (object?)request.Notes ?? DBNull.Value;

            conn.Open();
            var res = cmd.ExecuteScalar();
            return res != null && res != DBNull.Value ? Convert.ToInt64(res) : 0;
        }

        public bool DeleteOwnedProduct(long ownedProductId, long customerId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Compat_DeleteOwnedProduct", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@CustomerOwnedProductId", SqlDbType.BigInt).Value = ownedProductId;
            cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;

            conn.Open();
            var res = cmd.ExecuteScalar();
            return res != null && res != DBNull.Value && Convert.ToInt32(res) > 0;
        }

        public void SaveHistory(long? customerId, long? ownedProductId, long? productAId, long productBId, string productAName, string productBName, string? connectionType, string status, string summary)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Compat_SaveHistory", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = (object?)customerId ?? DBNull.Value;
            cmd.Parameters.Add("@OwnedProductId", SqlDbType.BigInt).Value = (object?)ownedProductId ?? DBNull.Value;
            cmd.Parameters.Add("@ProductAId", SqlDbType.BigInt).Value = (object?)productAId ?? DBNull.Value;
            cmd.Parameters.Add("@ProductBId", SqlDbType.BigInt).Value = productBId;
            cmd.Parameters.Add("@ProductAName", SqlDbType.NVarChar, 250).Value = productAName;
            cmd.Parameters.Add("@ProductBName", SqlDbType.NVarChar, 250).Value = productBName;
            cmd.Parameters.Add("@ConnectionType", SqlDbType.NVarChar, 160).Value = (object?)connectionType ?? DBNull.Value;
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 40).Value = status;
            cmd.Parameters.Add("@Summary", SqlDbType.NVarChar, 1000).Value = summary;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public List<CompatibilityHistoryDto> GetHistory(long customerId)
        {
            var list = new List<CompatibilityHistoryDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Compat_GetHistory", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new CompatibilityHistoryDto
                {
                    CompatibilityCheckHistoryId = reader.GetInt64(reader.GetOrdinal("CompatibilityCheckHistoryId")),
                    OwnedProductId = reader.IsDBNull(reader.GetOrdinal("OwnedProductId")) ? null : reader.GetInt64(reader.GetOrdinal("OwnedProductId")),
                    ProductAId = reader.IsDBNull(reader.GetOrdinal("ProductAId")) ? null : reader.GetInt64(reader.GetOrdinal("ProductAId")),
                    ProductBId = reader.GetInt64(reader.GetOrdinal("ProductBId")),
                    ProductAName = reader.GetString(reader.GetOrdinal("ProductAName")),
                    ProductBName = reader.GetString(reader.GetOrdinal("ProductBName")),
                    ConnectionType = reader.IsDBNull(reader.GetOrdinal("ConnectionType")) ? null : reader.GetString(reader.GetOrdinal("ConnectionType")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    Summary = reader.GetString(reader.GetOrdinal("Summary")),
                    CheckedAtUtc = reader.GetDateTime(reader.GetOrdinal("CheckedAtUtc"))
                });
            }
            return list;
        }

        public List<CompatibleProductRecommendationDto> FindVerifiedCompatible(long productId)
        {
            var list = new List<CompatibleProductRecommendationDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Compat_FindVerifiedCompatible", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@ProductId", SqlDbType.BigInt).Value = productId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new CompatibleProductRecommendationDto
                {
                    ProductId = reader.GetInt64(reader.GetOrdinal("ProductId")),
                    Sku = reader.GetString(reader.GetOrdinal("SKU")),
                    ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                    Slug = reader.GetString(reader.GetOrdinal("Slug")),
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    CategoryName = reader.GetString(reader.GetOrdinal("CategoryName")),
                    BrandId = reader.IsDBNull(reader.GetOrdinal("BrandId")) ? null : reader.GetInt32(reader.GetOrdinal("BrandId")),
                    BrandName = reader.IsDBNull(reader.GetOrdinal("BrandName")) ? null : reader.GetString(reader.GetOrdinal("BrandName")),
                    ShortDescription = reader.IsDBNull(reader.GetOrdinal("ShortDescription")) ? null : reader.GetString(reader.GetOrdinal("ShortDescription")),
                    Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                    CompareAtPrice = reader.IsDBNull(reader.GetOrdinal("CompareAtPrice")) ? null : reader.GetDecimal(reader.GetOrdinal("CompareAtPrice")),
                    CurrencyCode = reader.GetString(reader.GetOrdinal("CurrencyCode")),
                    StockQuantity = reader.GetInt32(reader.GetOrdinal("StockQuantity")),
                    IsVerified = reader.GetBoolean(reader.GetOrdinal("IsVerified")),
                    WarrantyMonths = reader.IsDBNull(reader.GetOrdinal("WarrantyMonths")) ? null : reader.GetInt16(reader.GetOrdinal("WarrantyMonths")),
                    PrimaryImageUrl = reader.IsDBNull(reader.GetOrdinal("PrimaryImageUrl")) ? null : reader.GetString(reader.GetOrdinal("PrimaryImageUrl")),
                    CompatibilityType = reader.GetString(reader.GetOrdinal("CompatibilityType")),
                    EvidenceNote = reader.IsDBNull(reader.GetOrdinal("EvidenceNote")) ? string.Empty : reader.GetString(reader.GetOrdinal("EvidenceNote")),
                    RuleVerified = reader.GetBoolean(reader.GetOrdinal("RuleVerified"))
                });
            }
            return list;
        }
    }
}
