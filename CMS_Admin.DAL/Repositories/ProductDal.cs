using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public class ProductDal : IProductDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public ProductDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<ProductListItemDto> GetAllProducts(string? searchText, int? categoryId, string? status)
        {
            var list = new List<ProductListItemDto>();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Product_GetAll", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@SearchText", SqlDbType.NVarChar, 100).Value = (object?)searchText ?? DBNull.Value;
            cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = (object?)categoryId ?? DBNull.Value;
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = (object?)status ?? DBNull.Value;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ProductListItemDto
                {
                    ProductId = reader.GetInt64(reader.GetOrdinal("ProductId")),
                    CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                    SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                    ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                    ProductCode = reader.GetString(reader.GetOrdinal("ProductCode")),
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    CategoryName = reader.IsDBNull(reader.GetOrdinal("CategoryName")) ? null : reader.GetString(reader.GetOrdinal("CategoryName")),
                    BusinessId = reader.IsDBNull(reader.GetOrdinal("BusinessId")) ? null : reader.GetInt64(reader.GetOrdinal("BusinessId")),
                    BusinessName = reader.IsDBNull(reader.GetOrdinal("BusinessName")) ? null : reader.GetString(reader.GetOrdinal("BusinessName")),
                    ShortDescription = reader.IsDBNull(reader.GetOrdinal("ShortDescription")) ? null : reader.GetString(reader.GetOrdinal("ShortDescription")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                    Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                    DiscountPrice = reader.IsDBNull(reader.GetOrdinal("DiscountPrice")) ? null : reader.GetDecimal(reader.GetOrdinal("DiscountPrice")),
                    StockQuantity = reader.GetInt32(reader.GetOrdinal("StockQuantity")),
                    Unit = reader.GetString(reader.GetOrdinal("Unit")),
                    ImageUrl = reader.IsDBNull(reader.GetOrdinal("ImageUrl")) ? null : reader.GetString(reader.GetOrdinal("ImageUrl")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    IsFeatured = reader.GetBoolean(reader.GetOrdinal("IsFeatured")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                    Id = reader.GetString(reader.GetOrdinal("Id"))
                });
            }

            return list;
        }

        public ProductDetailDto? GetProductById(long productId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Product_GetById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@ProductId", SqlDbType.BigInt).Value = productId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new ProductDetailDto
            {
                ProductId = reader.GetInt64(reader.GetOrdinal("ProductId")),
                CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                ProductCode = reader.GetString(reader.GetOrdinal("ProductCode")),
                CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                CategoryName = reader.IsDBNull(reader.GetOrdinal("CategoryName")) ? null : reader.GetString(reader.GetOrdinal("CategoryName")),
                BusinessId = reader.IsDBNull(reader.GetOrdinal("BusinessId")) ? null : reader.GetInt64(reader.GetOrdinal("BusinessId")),
                BusinessName = reader.IsDBNull(reader.GetOrdinal("BusinessName")) ? null : reader.GetString(reader.GetOrdinal("BusinessName")),
                ShortDescription = reader.IsDBNull(reader.GetOrdinal("ShortDescription")) ? null : reader.GetString(reader.GetOrdinal("ShortDescription")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                DiscountPrice = reader.IsDBNull(reader.GetOrdinal("DiscountPrice")) ? null : reader.GetDecimal(reader.GetOrdinal("DiscountPrice")),
                StockQuantity = reader.GetInt32(reader.GetOrdinal("StockQuantity")),
                Unit = reader.GetString(reader.GetOrdinal("Unit")),
                ImageUrl = reader.IsDBNull(reader.GetOrdinal("ImageUrl")) ? null : reader.GetString(reader.GetOrdinal("ImageUrl")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                IsFeatured = reader.GetBoolean(reader.GetOrdinal("IsFeatured")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                CreatedBy = reader.GetString(reader.GetOrdinal("CreatedBy")),
                UpdatedBy = reader.IsDBNull(reader.GetOrdinal("UpdatedBy")) ? null : reader.GetString(reader.GetOrdinal("UpdatedBy")),
                Id = reader.GetString(reader.GetOrdinal("Id"))
            };
        }

        public long CreateProduct(CreateProductRequest request, string ipAddress, string createdBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Product_Create", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@CompanyId", SqlDbType.BigInt).Value = 1;
            cmd.Parameters.Add("@SiteId", SqlDbType.Int).Value = 1;
            cmd.Parameters.Add("@ProductName", SqlDbType.NVarChar, 200).Value = request.ProductName.Trim();
            cmd.Parameters.Add("@ProductCode", SqlDbType.NVarChar, 60).Value = request.ProductCode.Trim();
            cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = request.CategoryId;
            cmd.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 100).Value = (object?)request.CategoryName?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@BusinessId", SqlDbType.BigInt).Value = (object?)request.BusinessId ?? DBNull.Value;
            cmd.Parameters.Add("@BusinessName", SqlDbType.NVarChar, 200).Value = (object?)request.BusinessName?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@ShortDescription", SqlDbType.NVarChar, 500).Value = (object?)request.ShortDescription?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, -1).Value = (object?)request.Description?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = request.Price;
            cmd.Parameters.Add("@DiscountPrice", SqlDbType.Decimal).Value = (object?)request.DiscountPrice ?? DBNull.Value;
            cmd.Parameters.Add("@StockQuantity", SqlDbType.Int).Value = request.StockQuantity;
            cmd.Parameters.Add("@Unit", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(request.Unit) ? "Piece" : request.Unit.Trim();
            cmd.Parameters.Add("@ImageUrl", SqlDbType.NVarChar, 500).Value = (object?)request.ImageUrl?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = request.Status;
            cmd.Parameters.Add("@IsFeatured", SqlDbType.Bit).Value = request.IsFeatured;
            cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 64).Value = ipAddress;
            cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 128).Value = createdBy;

            var newIdParam = cmd.Parameters.Add("@NewProductId", SqlDbType.BigInt);
            newIdParam.Direction = ParameterDirection.Output;

            conn.Open();
            cmd.ExecuteNonQuery();
            return Convert.ToInt64(newIdParam.Value);
        }

        public bool UpdateProduct(long productId, UpdateProductRequest request, string ipAddress, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Product_Update", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@ProductId", SqlDbType.BigInt).Value = productId;
            cmd.Parameters.Add("@ProductName", SqlDbType.NVarChar, 200).Value = request.ProductName.Trim();
            cmd.Parameters.Add("@ProductCode", SqlDbType.NVarChar, 60).Value = request.ProductCode.Trim();
            cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = request.CategoryId;
            cmd.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 100).Value = (object?)request.CategoryName?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@BusinessId", SqlDbType.BigInt).Value = (object?)request.BusinessId ?? DBNull.Value;
            cmd.Parameters.Add("@BusinessName", SqlDbType.NVarChar, 200).Value = (object?)request.BusinessName?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@ShortDescription", SqlDbType.NVarChar, 500).Value = (object?)request.ShortDescription?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, -1).Value = (object?)request.Description?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = request.Price;
            cmd.Parameters.Add("@DiscountPrice", SqlDbType.Decimal).Value = (object?)request.DiscountPrice ?? DBNull.Value;
            cmd.Parameters.Add("@StockQuantity", SqlDbType.Int).Value = request.StockQuantity;
            cmd.Parameters.Add("@Unit", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(request.Unit) ? "Piece" : request.Unit.Trim();
            cmd.Parameters.Add("@ImageUrl", SqlDbType.NVarChar, 500).Value = (object?)request.ImageUrl?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = request.Status;
            cmd.Parameters.Add("@IsFeatured", SqlDbType.Bit).Value = request.IsFeatured;
            cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 64).Value = ipAddress;
            cmd.Parameters.Add("@UpdatedBy", SqlDbType.NVarChar, 128).Value = updatedBy;

            var rowsParam = cmd.Parameters.Add("@RowsAffected", SqlDbType.Int);
            rowsParam.Direction = ParameterDirection.Output;

            conn.Open();
            cmd.ExecuteNonQuery();
            return Convert.ToInt32(rowsParam.Value) > 0;
        }

        public bool DeleteProduct(long productId, string deletedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Product_Delete", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@ProductId", SqlDbType.BigInt).Value = productId;
            cmd.Parameters.Add("@DeletedBy", SqlDbType.NVarChar, 128).Value = deletedBy;

            var rowsParam = cmd.Parameters.Add("@RowsAffected", SqlDbType.Int);
            rowsParam.Direction = ParameterDirection.Output;

            conn.Open();
            cmd.ExecuteNonQuery();
            return Convert.ToInt32(rowsParam.Value) > 0;
        }

        public bool? ToggleProductStatus(long productId, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Product_ToggleStatus", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@ProductId", SqlDbType.BigInt).Value = productId;
            cmd.Parameters.Add("@UpdatedBy", SqlDbType.NVarChar, 128).Value = updatedBy;

            var statusParam = cmd.Parameters.Add("@NewStatus", SqlDbType.NVarChar, 50);
            statusParam.Direction = ParameterDirection.Output;

            var activeParam = cmd.Parameters.Add("@NewIsActive", SqlDbType.Bit);
            activeParam.Direction = ParameterDirection.Output;

            conn.Open();
            cmd.ExecuteNonQuery();
            return activeParam.Value != DBNull.Value ? Convert.ToBoolean(activeParam.Value) : null;
        }
    }
}
