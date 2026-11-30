using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public class BannerDal : IBannerDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public BannerDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<BannerListItemDto> GetAllBanners(string? searchText, string? status)
        {
            var list = new List<BannerListItemDto>();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Banner_GetAll", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@SearchText", SqlDbType.NVarChar, 100).Value = (object?)searchText ?? DBNull.Value;
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = (object?)status ?? DBNull.Value;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new BannerListItemDto
                {
                    BannerId = reader.GetInt64(reader.GetOrdinal("BannerId")),
                    CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                    SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                    Image = reader.GetString(reader.GetOrdinal("Image")),
                    ButtonText = reader.IsDBNull(reader.GetOrdinal("ButtonText")) ? null : reader.GetString(reader.GetOrdinal("ButtonText")),
                    ButtonLink = reader.IsDBNull(reader.GetOrdinal("ButtonLink")) ? null : reader.GetString(reader.GetOrdinal("ButtonLink")),
                    StartDate = reader.IsDBNull(reader.GetOrdinal("StartDate")) ? null : reader.GetDateTime(reader.GetOrdinal("StartDate")),
                    EndDate = reader.IsDBNull(reader.GetOrdinal("EndDate")) ? null : reader.GetDateTime(reader.GetOrdinal("EndDate")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    SortOrder = reader.GetInt32(reader.GetOrdinal("SortOrder")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                    Id = reader.GetString(reader.GetOrdinal("Id"))
                });
            }

            return list;
        }

        public BannerDetailDto? GetBannerById(long bannerId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Banner_GetById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@BannerId", SqlDbType.BigInt).Value = bannerId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new BannerDetailDto
            {
                BannerId = reader.GetInt64(reader.GetOrdinal("BannerId")),
                CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                Image = reader.GetString(reader.GetOrdinal("Image")),
                ButtonText = reader.IsDBNull(reader.GetOrdinal("ButtonText")) ? null : reader.GetString(reader.GetOrdinal("ButtonText")),
                ButtonLink = reader.IsDBNull(reader.GetOrdinal("ButtonLink")) ? null : reader.GetString(reader.GetOrdinal("ButtonLink")),
                StartDate = reader.IsDBNull(reader.GetOrdinal("StartDate")) ? null : reader.GetDateTime(reader.GetOrdinal("StartDate")),
                EndDate = reader.IsDBNull(reader.GetOrdinal("EndDate")) ? null : reader.GetDateTime(reader.GetOrdinal("EndDate")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                SortOrder = reader.GetInt32(reader.GetOrdinal("SortOrder")),
                DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                CreatedBy = reader.GetString(reader.GetOrdinal("CreatedBy")),
                UpdatedBy = reader.IsDBNull(reader.GetOrdinal("UpdatedBy")) ? null : reader.GetString(reader.GetOrdinal("UpdatedBy")),
                Id = reader.GetString(reader.GetOrdinal("Id"))
            };
        }

        public long CreateBanner(CreateBannerRequest request, string ipAddress, string createdBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Banner_Create", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@CompanyId", SqlDbType.BigInt).Value = 1;
            cmd.Parameters.Add("@SiteId", SqlDbType.Int).Value = 1;
            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = request.Title.Trim();
            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = (object?)request.Description?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Image", SqlDbType.NVarChar, 500).Value = request.Image.Trim();
            cmd.Parameters.Add("@ButtonText", SqlDbType.NVarChar, 100).Value = (object?)request.ButtonText?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@ButtonLink", SqlDbType.NVarChar, 500).Value = (object?)request.ButtonLink?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@StartDate", SqlDbType.DateTime2).Value = (object?)request.StartDate ?? DBNull.Value;
            cmd.Parameters.Add("@EndDate", SqlDbType.DateTime2).Value = (object?)request.EndDate ?? DBNull.Value;
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = request.IsActive;
            cmd.Parameters.Add("@SortOrder", SqlDbType.Int).Value = request.SortOrder;
            cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 64).Value = ipAddress;
            cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 128).Value = createdBy;

            conn.Open();
            var result = cmd.ExecuteScalar();
            return Convert.ToInt64(result);
        }

        public bool UpdateBanner(long bannerId, UpdateBannerRequest request, string ipAddress, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Banner_Update", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@BannerId", SqlDbType.BigInt).Value = bannerId;
            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = request.Title.Trim();
            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = (object?)request.Description?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Image", SqlDbType.NVarChar, 500).Value = (object?)request.Image?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@ButtonText", SqlDbType.NVarChar, 100).Value = (object?)request.ButtonText?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@ButtonLink", SqlDbType.NVarChar, 500).Value = (object?)request.ButtonLink?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@StartDate", SqlDbType.DateTime2).Value = (object?)request.StartDate ?? DBNull.Value;
            cmd.Parameters.Add("@EndDate", SqlDbType.DateTime2).Value = (object?)request.EndDate ?? DBNull.Value;
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = request.IsActive;
            cmd.Parameters.Add("@SortOrder", SqlDbType.Int).Value = request.SortOrder;
            cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 64).Value = ipAddress;
            cmd.Parameters.Add("@UpdatedBy", SqlDbType.NVarChar, 128).Value = updatedBy;

            conn.Open();
            var result = cmd.ExecuteScalar();
            return result != null && Convert.ToInt32(result) > 0;
        }

        public bool DeleteBanner(long bannerId, string deletedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Banner_Delete", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@BannerId", SqlDbType.BigInt).Value = bannerId;
            cmd.Parameters.Add("@DeletedBy", SqlDbType.NVarChar, 128).Value = deletedBy;

            conn.Open();
            var result = cmd.ExecuteScalar();
            return result != null && Convert.ToInt32(result) > 0;
        }

        public bool? ToggleBannerStatus(long bannerId, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Banner_ToggleStatus", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@BannerId", SqlDbType.BigInt).Value = bannerId;
            cmd.Parameters.Add("@UpdatedBy", SqlDbType.NVarChar, 128).Value = updatedBy;

            conn.Open();
            var result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToBoolean(result) : null;
        }
    }
}
