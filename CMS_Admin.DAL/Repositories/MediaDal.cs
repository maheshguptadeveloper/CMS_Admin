using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public class MediaDal : IMediaDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public MediaDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<MediaCategoryDto> GetAllCategories()
        {
            var list = new List<MediaCategoryDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_MediaCategory_GetAll", conn) { CommandType = CommandType.StoredProcedure };
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new MediaCategoryDto
                {
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    CategoryName = reader.GetString(reader.GetOrdinal("CategoryName")),
                    CategoryCode = reader.GetString(reader.GetOrdinal("CategoryCode")),
                    DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder"))
                });
            }
            return list;
        }

        public List<MediaListItemDto> GetAllMedia(string? searchText, string? fileType, string? category, string? status)
        {
            var list = new List<MediaListItemDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Media_GetAll", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@SearchText", SqlDbType.NVarChar, 100) { Value = (object?)searchText ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@FileType", SqlDbType.NVarChar, 50) { Value = (object?)fileType ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Category", SqlDbType.NVarChar, 100) { Value = (object?)category ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = (object?)status ?? DBNull.Value });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new MediaListItemDto
                {
                    MediaId = reader.GetInt64(reader.GetOrdinal("MediaId")),
                    CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                    SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                    FileName = reader.GetString(reader.GetOrdinal("FileName")),
                    FileType = reader.GetString(reader.GetOrdinal("FileType")),
                    FileUrl = reader.GetString(reader.GetOrdinal("FileUrl")),
                    Thumbnail = reader.IsDBNull(reader.GetOrdinal("Thumbnail")) ? null : reader.GetString(reader.GetOrdinal("Thumbnail")),
                    FileSize = reader.IsDBNull(reader.GetOrdinal("FileSize")) ? null : reader.GetString(reader.GetOrdinal("FileSize")),
                    AltText = reader.IsDBNull(reader.GetOrdinal("AltText")) ? null : reader.GetString(reader.GetOrdinal("AltText")),
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? "Other" : reader.GetString(reader.GetOrdinal("Category")),
                    UploadedBy = reader.GetString(reader.GetOrdinal("UploadedBy")),
                    UploadDate = reader.GetDateTime(reader.GetOrdinal("UploadDate")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                    Id = reader.GetString(reader.GetOrdinal("Id"))
                });
            }
            return list;
        }

        public MediaDetailDto? GetMediaById(long mediaId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Media_GetById", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add(new SqlParameter("@MediaId", SqlDbType.BigInt) { Value = mediaId });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new MediaDetailDto
                {
                    MediaId = reader.GetInt64(reader.GetOrdinal("MediaId")),
                    CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                    SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                    FileName = reader.GetString(reader.GetOrdinal("FileName")),
                    FileType = reader.GetString(reader.GetOrdinal("FileType")),
                    FileUrl = reader.GetString(reader.GetOrdinal("FileUrl")),
                    Thumbnail = reader.IsDBNull(reader.GetOrdinal("Thumbnail")) ? null : reader.GetString(reader.GetOrdinal("Thumbnail")),
                    FileSize = reader.IsDBNull(reader.GetOrdinal("FileSize")) ? null : reader.GetString(reader.GetOrdinal("FileSize")),
                    AltText = reader.IsDBNull(reader.GetOrdinal("AltText")) ? null : reader.GetString(reader.GetOrdinal("AltText")),
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? "Other" : reader.GetString(reader.GetOrdinal("Category")),
                    UploadedBy = reader.GetString(reader.GetOrdinal("UploadedBy")),
                    UploadDate = reader.GetDateTime(reader.GetOrdinal("UploadDate")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                    CreatedBy = reader.IsDBNull(reader.GetOrdinal("CreatedBy")) ? "ADMIN" : reader.GetString(reader.GetOrdinal("CreatedBy")),
                    UpdatedBy = reader.IsDBNull(reader.GetOrdinal("UpdatedBy")) ? null : reader.GetString(reader.GetOrdinal("UpdatedBy")),
                    Id = reader.GetString(reader.GetOrdinal("Id"))
                };
            }
            return null;
        }

        public long CreateMedia(CreateMediaRequest request, string ipAddress, string createdBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Media_Create", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@CompanyId", SqlDbType.BigInt) { Value = 1 });
            cmd.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.Int) { Value = 1 });
            cmd.Parameters.Add(new SqlParameter("@FileName", SqlDbType.NVarChar, 250) { Value = request.FileName.Trim() });
            cmd.Parameters.Add(new SqlParameter("@FileType", SqlDbType.NVarChar, 50) { Value = request.FileType });
            cmd.Parameters.Add(new SqlParameter("@FileUrl", SqlDbType.NVarChar, 500) { Value = request.FileUrl });
            cmd.Parameters.Add(new SqlParameter("@Thumbnail", SqlDbType.NVarChar, 500) { Value = (object?)request.Thumbnail ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@FileSize", SqlDbType.NVarChar, 50) { Value = (object?)request.FileSize ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@AltText", SqlDbType.NVarChar, 250) { Value = (object?)request.AltText ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@CategoryId", SqlDbType.Int) { Value = request.CategoryId });
            cmd.Parameters.Add(new SqlParameter("@UploadedBy", SqlDbType.NVarChar, 100) { Value = request.UploadedBy });
            cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = request.Status });
            cmd.Parameters.Add(new SqlParameter("@IPAddress", SqlDbType.NVarChar, 64) { Value = ipAddress });
            cmd.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.NVarChar, 128) { Value = createdBy });

            conn.Open();
            return Convert.ToInt64(cmd.ExecuteScalar());
        }

        public bool UpdateMedia(long mediaId, UpdateMediaRequest request, string ipAddress, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Media_Update", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@MediaId", SqlDbType.BigInt) { Value = mediaId });
            cmd.Parameters.Add(new SqlParameter("@FileName", SqlDbType.NVarChar, 250) { Value = request.FileName.Trim() });
            cmd.Parameters.Add(new SqlParameter("@FileType", SqlDbType.NVarChar, 50) { Value = request.FileType });
            cmd.Parameters.Add(new SqlParameter("@FileUrl", SqlDbType.NVarChar, 500) { Value = (object?)request.FileUrl ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Thumbnail", SqlDbType.NVarChar, 500) { Value = (object?)request.Thumbnail ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@FileSize", SqlDbType.NVarChar, 50) { Value = (object?)request.FileSize ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@AltText", SqlDbType.NVarChar, 250) { Value = (object?)request.AltText ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@CategoryId", SqlDbType.Int) { Value = request.CategoryId });
            cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = request.Status });
            cmd.Parameters.Add(new SqlParameter("@IPAddress", SqlDbType.NVarChar, 64) { Value = ipAddress });
            cmd.Parameters.Add(new SqlParameter("@UpdatedBy", SqlDbType.NVarChar, 128) { Value = updatedBy });

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool DeleteMedia(long mediaId, string deletedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Media_Delete", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add(new SqlParameter("@MediaId", SqlDbType.BigInt) { Value = mediaId });
            cmd.Parameters.Add(new SqlParameter("@DeletedBy", SqlDbType.NVarChar, 128) { Value = deletedBy });
            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public (bool Success, bool IsActive, string Status) ToggleStatus(long mediaId, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Media_ToggleStatus", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add(new SqlParameter("@MediaId", SqlDbType.BigInt) { Value = mediaId });
            cmd.Parameters.Add(new SqlParameter("@UpdatedBy", SqlDbType.NVarChar, 128) { Value = updatedBy });
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return (true, reader.GetBoolean(reader.GetOrdinal("IsActive")), reader.GetString(reader.GetOrdinal("Status")));
            }
            return (false, false, "Unknown");
        }
    }
}
