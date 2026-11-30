using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public class CategoryDal : ICategoryDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public CategoryDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<CategoryListItemDto> GetAllCategories(string? searchText, string? moduleType, string? status)
        {
            var list = new List<CategoryListItemDto>();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Category_GetAll", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@SearchText", SqlDbType.NVarChar, 100).Value = (object?)searchText ?? DBNull.Value;
            cmd.Parameters.Add("@ModuleType", SqlDbType.NVarChar, 50).Value = (object?)moduleType ?? DBNull.Value;
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = (object?)status ?? DBNull.Value;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new CategoryListItemDto
                {
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                    SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                    CategoryName = reader.GetString(reader.GetOrdinal("CategoryName")),
                    CategoryCode = reader.GetString(reader.GetOrdinal("CategoryCode")),
                    ModuleType = reader.GetString(reader.GetOrdinal("ModuleType")),
                    ParentCategoryId = reader.IsDBNull(reader.GetOrdinal("ParentCategoryId")) ? null : reader.GetInt32(reader.GetOrdinal("ParentCategoryId")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                    Icon = reader.IsDBNull(reader.GetOrdinal("Icon")) ? null : reader.GetString(reader.GetOrdinal("Icon")),
                    ImageUrl = reader.IsDBNull(reader.GetOrdinal("ImageUrl")) ? null : reader.GetString(reader.GetOrdinal("ImageUrl")),
                    DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                    Id = reader.GetString(reader.GetOrdinal("Id"))
                });
            }

            return list;
        }

        public CategoryDetailDto? GetCategoryById(int categoryId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Category_GetById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = categoryId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new CategoryDetailDto
            {
                CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                CategoryName = reader.GetString(reader.GetOrdinal("CategoryName")),
                CategoryCode = reader.GetString(reader.GetOrdinal("CategoryCode")),
                ModuleType = reader.GetString(reader.GetOrdinal("ModuleType")),
                ParentCategoryId = reader.IsDBNull(reader.GetOrdinal("ParentCategoryId")) ? null : reader.GetInt32(reader.GetOrdinal("ParentCategoryId")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                Icon = reader.IsDBNull(reader.GetOrdinal("Icon")) ? null : reader.GetString(reader.GetOrdinal("Icon")),
                ImageUrl = reader.IsDBNull(reader.GetOrdinal("ImageUrl")) ? null : reader.GetString(reader.GetOrdinal("ImageUrl")),
                DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                CreatedBy = reader.GetString(reader.GetOrdinal("CreatedBy")),
                UpdatedBy = reader.IsDBNull(reader.GetOrdinal("UpdatedBy")) ? null : reader.GetString(reader.GetOrdinal("UpdatedBy")),
                Id = reader.GetString(reader.GetOrdinal("Id"))
            };
        }

        public int CreateCategory(CreateCategoryRequest request, string ipAddress, string createdBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Category_Create", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@CompanyId", SqlDbType.BigInt).Value = 1;
            cmd.Parameters.Add("@SiteId", SqlDbType.Int).Value = 1;
            cmd.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 120).Value = request.CategoryName.Trim();
            cmd.Parameters.Add("@CategoryCode", SqlDbType.NVarChar, 60).Value = request.CategoryCode.Trim();
            cmd.Parameters.Add("@ModuleType", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(request.ModuleType) ? "General" : request.ModuleType.Trim();
            cmd.Parameters.Add("@ParentCategoryId", SqlDbType.Int).Value = (object?)request.ParentCategoryId ?? DBNull.Value;
            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = (object?)request.Description?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Icon", SqlDbType.NVarChar, 100).Value = (object?)request.Icon?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@ImageUrl", SqlDbType.NVarChar, 500).Value = (object?)request.ImageUrl?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@DisplayOrder", SqlDbType.Int).Value = request.DisplayOrder;
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = request.Status;
            cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 64).Value = ipAddress;
            cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 128).Value = createdBy;

            var newIdParam = cmd.Parameters.Add("@NewCategoryId", SqlDbType.Int);
            newIdParam.Direction = ParameterDirection.Output;

            conn.Open();
            cmd.ExecuteNonQuery();
            return Convert.ToInt32(newIdParam.Value);
        }

        public bool UpdateCategory(int categoryId, UpdateCategoryRequest request, string ipAddress, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Category_Update", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = categoryId;
            cmd.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 120).Value = request.CategoryName.Trim();
            cmd.Parameters.Add("@CategoryCode", SqlDbType.NVarChar, 60).Value = request.CategoryCode.Trim();
            cmd.Parameters.Add("@ModuleType", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(request.ModuleType) ? "General" : request.ModuleType.Trim();
            cmd.Parameters.Add("@ParentCategoryId", SqlDbType.Int).Value = (object?)request.ParentCategoryId ?? DBNull.Value;
            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = (object?)request.Description?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Icon", SqlDbType.NVarChar, 100).Value = (object?)request.Icon?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@ImageUrl", SqlDbType.NVarChar, 500).Value = (object?)request.ImageUrl?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@DisplayOrder", SqlDbType.Int).Value = request.DisplayOrder;
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = request.Status;
            cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 64).Value = ipAddress;
            cmd.Parameters.Add("@UpdatedBy", SqlDbType.NVarChar, 128).Value = updatedBy;

            var rowsParam = cmd.Parameters.Add("@RowsAffected", SqlDbType.Int);
            rowsParam.Direction = ParameterDirection.Output;

            conn.Open();
            cmd.ExecuteNonQuery();
            return Convert.ToInt32(rowsParam.Value) > 0;
        }

        public bool DeleteCategory(int categoryId, string deletedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Category_Delete", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = categoryId;
            cmd.Parameters.Add("@DeletedBy", SqlDbType.NVarChar, 128).Value = deletedBy;

            var rowsParam = cmd.Parameters.Add("@RowsAffected", SqlDbType.Int);
            rowsParam.Direction = ParameterDirection.Output;

            conn.Open();
            cmd.ExecuteNonQuery();
            return Convert.ToInt32(rowsParam.Value) > 0;
        }

        public bool? ToggleCategoryStatus(int categoryId, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Category_ToggleStatus", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = categoryId;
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
