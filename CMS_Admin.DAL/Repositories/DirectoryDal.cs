using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public class DirectoryDal : IDirectoryDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public DirectoryDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<DirectoryListItemDto> GetAllDirectories(string? searchText, int? categoryId, string? status)
        {
            var list = new List<DirectoryListItemDto>();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Directory_GetAll", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@SearchText", SqlDbType.NVarChar, 100).Value = (object?)searchText ?? DBNull.Value;
            cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = (object?)categoryId ?? DBNull.Value;
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = (object?)status ?? DBNull.Value;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new DirectoryListItemDto
                {
                    BusinessId = reader.GetInt64(reader.GetOrdinal("BusinessId")),
                    CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                    SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                    BusinessName = reader.GetString(reader.GetOrdinal("BusinessName")),
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    CategoryName = reader.IsDBNull(reader.GetOrdinal("CategoryName")) ? string.Empty : reader.GetString(reader.GetOrdinal("CategoryName")),
                    ContactPerson = reader.IsDBNull(reader.GetOrdinal("ContactPerson")) ? null : reader.GetString(reader.GetOrdinal("ContactPerson")),
                    Phone = reader.GetString(reader.GetOrdinal("Phone")),
                    Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                    Website = reader.IsDBNull(reader.GetOrdinal("Website")) ? null : reader.GetString(reader.GetOrdinal("Website")),
                    Address = reader.GetString(reader.GetOrdinal("Address")),
                    Area = reader.GetString(reader.GetOrdinal("Area")),
                    Pincode = reader.IsDBNull(reader.GetOrdinal("Pincode")) ? null : reader.GetString(reader.GetOrdinal("Pincode")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                    OpeningHours = reader.IsDBNull(reader.GetOrdinal("OpeningHours")) ? null : reader.GetString(reader.GetOrdinal("OpeningHours")),
                    LogoUrl = reader.IsDBNull(reader.GetOrdinal("LogoUrl")) ? null : reader.GetString(reader.GetOrdinal("LogoUrl")),
                    BannerUrl = reader.IsDBNull(reader.GetOrdinal("BannerUrl")) ? null : reader.GetString(reader.GetOrdinal("BannerUrl")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    IsVerified = reader.GetBoolean(reader.GetOrdinal("IsVerified")),
                    IsFeatured = reader.GetBoolean(reader.GetOrdinal("IsFeatured")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                    Id = reader.GetString(reader.GetOrdinal("Id"))
                });
            }

            return list;
        }

        public DirectoryDetailDto? GetDirectoryById(long businessId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Directory_GetById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@BusinessId", SqlDbType.BigInt).Value = businessId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new DirectoryDetailDto
            {
                BusinessId = reader.GetInt64(reader.GetOrdinal("BusinessId")),
                CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                BusinessName = reader.GetString(reader.GetOrdinal("BusinessName")),
                CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                CategoryName = reader.IsDBNull(reader.GetOrdinal("CategoryName")) ? string.Empty : reader.GetString(reader.GetOrdinal("CategoryName")),
                ContactPerson = reader.IsDBNull(reader.GetOrdinal("ContactPerson")) ? null : reader.GetString(reader.GetOrdinal("ContactPerson")),
                Phone = reader.GetString(reader.GetOrdinal("Phone")),
                Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                Website = reader.IsDBNull(reader.GetOrdinal("Website")) ? null : reader.GetString(reader.GetOrdinal("Website")),
                Address = reader.GetString(reader.GetOrdinal("Address")),
                Area = reader.GetString(reader.GetOrdinal("Area")),
                Pincode = reader.IsDBNull(reader.GetOrdinal("Pincode")) ? null : reader.GetString(reader.GetOrdinal("Pincode")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                OpeningHours = reader.IsDBNull(reader.GetOrdinal("OpeningHours")) ? null : reader.GetString(reader.GetOrdinal("OpeningHours")),
                LogoUrl = reader.IsDBNull(reader.GetOrdinal("LogoUrl")) ? null : reader.GetString(reader.GetOrdinal("LogoUrl")),
                BannerUrl = reader.IsDBNull(reader.GetOrdinal("BannerUrl")) ? null : reader.GetString(reader.GetOrdinal("BannerUrl")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                IsVerified = reader.GetBoolean(reader.GetOrdinal("IsVerified")),
                IsFeatured = reader.GetBoolean(reader.GetOrdinal("IsFeatured")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                CreatedBy = reader.GetString(reader.GetOrdinal("CreatedBy")),
                UpdatedBy = reader.IsDBNull(reader.GetOrdinal("UpdatedBy")) ? null : reader.GetString(reader.GetOrdinal("UpdatedBy")),
                Id = reader.GetString(reader.GetOrdinal("Id"))
            };
        }

        public long CreateDirectory(CreateDirectoryRequest request, string ipAddress, string createdBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Directory_Create", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@CompanyId", SqlDbType.BigInt).Value = 1;
            cmd.Parameters.Add("@SiteId", SqlDbType.Int).Value = 1;
            cmd.Parameters.Add("@BusinessName", SqlDbType.NVarChar, 200).Value = request.BusinessName.Trim();
            cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = request.CategoryId;
            cmd.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 100).Value = (object?)request.CategoryName?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@ContactPerson", SqlDbType.NVarChar, 120).Value = (object?)request.ContactPerson?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 30).Value = request.Phone.Trim();
            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (object?)request.Email?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Website", SqlDbType.NVarChar, 200).Value = (object?)request.Website?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 500).Value = request.Address.Trim();
            cmd.Parameters.Add("@Area", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(request.Area) ? "Anand Nagar" : request.Area.Trim();
            cmd.Parameters.Add("@Pincode", SqlDbType.NVarChar, 20).Value = (object?)request.Pincode?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, -1).Value = (object?)request.Description?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@OpeningHours", SqlDbType.NVarChar, 150).Value = (object?)request.OpeningHours?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@LogoUrl", SqlDbType.NVarChar, 500).Value = (object?)request.LogoUrl?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@BannerUrl", SqlDbType.NVarChar, 500).Value = (object?)request.BannerUrl?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = request.Status;
            cmd.Parameters.Add("@IsVerified", SqlDbType.Bit).Value = request.IsVerified;
            cmd.Parameters.Add("@IsFeatured", SqlDbType.Bit).Value = request.IsFeatured;
            cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 64).Value = ipAddress;
            cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 128).Value = createdBy;

            var newIdParam = cmd.Parameters.Add("@NewBusinessId", SqlDbType.BigInt);
            newIdParam.Direction = ParameterDirection.Output;

            conn.Open();
            cmd.ExecuteNonQuery();
            return Convert.ToInt64(newIdParam.Value);
        }

        public bool UpdateDirectory(long businessId, UpdateDirectoryRequest request, string ipAddress, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Directory_Update", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@BusinessId", SqlDbType.BigInt).Value = businessId;
            cmd.Parameters.Add("@BusinessName", SqlDbType.NVarChar, 200).Value = request.BusinessName.Trim();
            cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = request.CategoryId;
            cmd.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 100).Value = (object?)request.CategoryName?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@ContactPerson", SqlDbType.NVarChar, 120).Value = (object?)request.ContactPerson?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 30).Value = request.Phone.Trim();
            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (object?)request.Email?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Website", SqlDbType.NVarChar, 200).Value = (object?)request.Website?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 500).Value = request.Address.Trim();
            cmd.Parameters.Add("@Area", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(request.Area) ? "Anand Nagar" : request.Area.Trim();
            cmd.Parameters.Add("@Pincode", SqlDbType.NVarChar, 20).Value = (object?)request.Pincode?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, -1).Value = (object?)request.Description?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@OpeningHours", SqlDbType.NVarChar, 150).Value = (object?)request.OpeningHours?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@LogoUrl", SqlDbType.NVarChar, 500).Value = (object?)request.LogoUrl?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@BannerUrl", SqlDbType.NVarChar, 500).Value = (object?)request.BannerUrl?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = request.Status;
            cmd.Parameters.Add("@IsVerified", SqlDbType.Bit).Value = request.IsVerified;
            cmd.Parameters.Add("@IsFeatured", SqlDbType.Bit).Value = request.IsFeatured;
            cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 64).Value = ipAddress;
            cmd.Parameters.Add("@UpdatedBy", SqlDbType.NVarChar, 128).Value = updatedBy;

            var rowsParam = cmd.Parameters.Add("@RowsAffected", SqlDbType.Int);
            rowsParam.Direction = ParameterDirection.Output;

            conn.Open();
            cmd.ExecuteNonQuery();
            return Convert.ToInt32(rowsParam.Value) > 0;
        }

        public bool DeleteDirectory(long businessId, string deletedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Directory_Delete", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@BusinessId", SqlDbType.BigInt).Value = businessId;
            cmd.Parameters.Add("@DeletedBy", SqlDbType.NVarChar, 128).Value = deletedBy;

            var rowsParam = cmd.Parameters.Add("@RowsAffected", SqlDbType.Int);
            rowsParam.Direction = ParameterDirection.Output;

            conn.Open();
            cmd.ExecuteNonQuery();
            return Convert.ToInt32(rowsParam.Value) > 0;
        }

        public bool? ToggleDirectoryStatus(long businessId, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Directory_ToggleStatus", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@BusinessId", SqlDbType.BigInt).Value = businessId;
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
