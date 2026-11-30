using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public class AlbumDal : IAlbumDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public AlbumDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<AlbumListItemDto> GetAllAlbums(string? searchText, string? language, string? status)
        {
            var list = new List<AlbumListItemDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Album_GetAll", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@SearchText", SqlDbType.NVarChar, 100) { Value = (object?)searchText ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Language", SqlDbType.NVarChar, 50) { Value = (object?)language ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = (object?)status ?? DBNull.Value });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new AlbumListItemDto
                {
                    AlbumId = reader.GetInt64(reader.GetOrdinal("AlbumId")),
                    CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                    SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    Slug = reader.GetString(reader.GetOrdinal("Slug")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                    Language = reader.GetString(reader.GetOrdinal("Language")),
                    CoverImage = reader.IsDBNull(reader.GetOrdinal("CoverImage")) ? null : reader.GetString(reader.GetOrdinal("CoverImage")),
                    PhotoCount = reader.GetInt32(reader.GetOrdinal("PhotoCount")),
                    PublishDate = reader.GetDateTime(reader.GetOrdinal("PublishDate")),
                    Author = reader.GetString(reader.GetOrdinal("Author")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    Featured = reader.GetBoolean(reader.GetOrdinal("Featured")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                    Id = reader.GetString(reader.GetOrdinal("Id"))
                });
            }
            return list;
        }

        public AlbumDetailDto? GetAlbumById(long albumId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Album_GetById", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add(new SqlParameter("@AlbumId", SqlDbType.BigInt) { Value = albumId });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new AlbumDetailDto
                {
                    AlbumId = reader.GetInt64(reader.GetOrdinal("AlbumId")),
                    CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                    SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    Slug = reader.GetString(reader.GetOrdinal("Slug")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                    Language = reader.GetString(reader.GetOrdinal("Language")),
                    CoverImage = reader.IsDBNull(reader.GetOrdinal("CoverImage")) ? null : reader.GetString(reader.GetOrdinal("CoverImage")),
                    PhotoCount = reader.GetInt32(reader.GetOrdinal("PhotoCount")),
                    PublishDate = reader.GetDateTime(reader.GetOrdinal("PublishDate")),
                    Author = reader.GetString(reader.GetOrdinal("Author")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    Featured = reader.GetBoolean(reader.GetOrdinal("Featured")),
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

        public long CreateAlbum(CreateAlbumRequest request, string ipAddress, string createdBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Album_Create", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@CompanyId", SqlDbType.BigInt) { Value = 1 });
            cmd.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.Int) { Value = 1 });
            cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 250) { Value = request.Title.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Slug", SqlDbType.NVarChar, 250) { Value = (object?)request.Slug?.Trim() ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Description", SqlDbType.NVarChar) { Value = (object?)request.Description ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Language", SqlDbType.NVarChar, 50) { Value = request.Language });
            cmd.Parameters.Add(new SqlParameter("@CoverImage", SqlDbType.NVarChar, 500) { Value = (object?)request.CoverImage ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@PhotoCount", SqlDbType.Int) { Value = request.PhotoCount });
            cmd.Parameters.Add(new SqlParameter("@PublishDate", SqlDbType.Date) { Value = request.PublishDate.Date });
            cmd.Parameters.Add(new SqlParameter("@Author", SqlDbType.NVarChar, 100) { Value = request.Author });
            cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = request.Status });
            cmd.Parameters.Add(new SqlParameter("@Featured", SqlDbType.Bit) { Value = request.Featured });
            cmd.Parameters.Add(new SqlParameter("@IPAddress", SqlDbType.NVarChar, 64) { Value = ipAddress });
            cmd.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.NVarChar, 128) { Value = createdBy });

            conn.Open();
            return Convert.ToInt64(cmd.ExecuteScalar());
        }

        public bool UpdateAlbum(long albumId, UpdateAlbumRequest request, string ipAddress, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Album_Update", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@AlbumId", SqlDbType.BigInt) { Value = albumId });
            cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 250) { Value = request.Title.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Slug", SqlDbType.NVarChar, 250) { Value = (object?)request.Slug?.Trim() ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Description", SqlDbType.NVarChar) { Value = (object?)request.Description ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Language", SqlDbType.NVarChar, 50) { Value = request.Language });
            cmd.Parameters.Add(new SqlParameter("@CoverImage", SqlDbType.NVarChar, 500) { Value = (object?)request.CoverImage ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@PhotoCount", SqlDbType.Int) { Value = request.PhotoCount });
            cmd.Parameters.Add(new SqlParameter("@PublishDate", SqlDbType.Date) { Value = request.PublishDate.Date });
            cmd.Parameters.Add(new SqlParameter("@Author", SqlDbType.NVarChar, 100) { Value = request.Author });
            cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = request.Status });
            cmd.Parameters.Add(new SqlParameter("@Featured", SqlDbType.Bit) { Value = request.Featured });
            cmd.Parameters.Add(new SqlParameter("@IPAddress", SqlDbType.NVarChar, 64) { Value = ipAddress });
            cmd.Parameters.Add(new SqlParameter("@UpdatedBy", SqlDbType.NVarChar, 128) { Value = updatedBy });

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool DeleteAlbum(long albumId, string deletedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Album_Delete", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add(new SqlParameter("@AlbumId", SqlDbType.BigInt) { Value = albumId });
            cmd.Parameters.Add(new SqlParameter("@DeletedBy", SqlDbType.NVarChar, 128) { Value = deletedBy });
            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public (bool Success, bool IsActive, string Status) ToggleStatus(long albumId, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Album_ToggleStatus", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add(new SqlParameter("@AlbumId", SqlDbType.BigInt) { Value = albumId });
            cmd.Parameters.Add(new SqlParameter("@UpdatedBy", SqlDbType.NVarChar, 128) { Value = updatedBy });
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return (true, reader.GetBoolean(reader.GetOrdinal("IsActive")), reader.GetString(reader.GetOrdinal("Status")));
            }
            return (false, false, "Unknown");
        }

        public (bool Success, bool Featured) ToggleFeatured(long albumId, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Album_ToggleFeatured", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add(new SqlParameter("@AlbumId", SqlDbType.BigInt) { Value = albumId });
            cmd.Parameters.Add(new SqlParameter("@UpdatedBy", SqlDbType.NVarChar, 128) { Value = updatedBy });
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return (true, reader.GetBoolean(reader.GetOrdinal("Featured")));
            }
            return (false, false);
        }
    }
}
