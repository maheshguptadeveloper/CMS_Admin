using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public class PageDal : IPageDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public PageDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<PageListItemDto> GetAllPages(string? searchText, string? language, string? status)
        {
            var list = new List<PageListItemDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Page_GetAll", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@SearchText", SqlDbType.NVarChar, 100) { Value = (object?)searchText ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Language", SqlDbType.NVarChar, 50) { Value = (object?)language ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = (object?)status ?? DBNull.Value });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new PageListItemDto
                {
                    PageId = reader.GetInt64(reader.GetOrdinal("PageId")),
                    CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                    SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    Slug = reader.GetString(reader.GetOrdinal("Slug")),
                    Summary = reader.GetString(reader.GetOrdinal("Summary")),
                    Content = reader.GetString(reader.GetOrdinal("Content")),
                    Language = reader.GetString(reader.GetOrdinal("Language")),
                    Author = reader.GetString(reader.GetOrdinal("Author")),
                    PublishDate = reader.GetDateTime(reader.GetOrdinal("PublishDate")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    Featured = reader.GetBoolean(reader.GetOrdinal("Featured")),
                    CoverImage = reader.IsDBNull(reader.GetOrdinal("CoverImage")) ? null : reader.GetString(reader.GetOrdinal("CoverImage")),
                    BannerImage = reader.IsDBNull(reader.GetOrdinal("BannerImage")) ? null : reader.GetString(reader.GetOrdinal("BannerImage")),
                    MetaTitle = reader.IsDBNull(reader.GetOrdinal("MetaTitle")) ? null : reader.GetString(reader.GetOrdinal("MetaTitle")),
                    MetaDescription = reader.IsDBNull(reader.GetOrdinal("MetaDescription")) ? null : reader.GetString(reader.GetOrdinal("MetaDescription")),
                    MetaKeywords = reader.IsDBNull(reader.GetOrdinal("MetaKeywords")) ? null : reader.GetString(reader.GetOrdinal("MetaKeywords")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                    Id = reader.GetString(reader.GetOrdinal("Id"))
                });
            }
            return list;
        }

        public PageDetailDto? GetPageById(long pageId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Page_GetById", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add(new SqlParameter("@PageId", SqlDbType.BigInt) { Value = pageId });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new PageDetailDto
                {
                    PageId = reader.GetInt64(reader.GetOrdinal("PageId")),
                    CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                    SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    Slug = reader.GetString(reader.GetOrdinal("Slug")),
                    Summary = reader.GetString(reader.GetOrdinal("Summary")),
                    Content = reader.GetString(reader.GetOrdinal("Content")),
                    Language = reader.GetString(reader.GetOrdinal("Language")),
                    Author = reader.GetString(reader.GetOrdinal("Author")),
                    PublishDate = reader.GetDateTime(reader.GetOrdinal("PublishDate")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    Featured = reader.GetBoolean(reader.GetOrdinal("Featured")),
                    CoverImage = reader.IsDBNull(reader.GetOrdinal("CoverImage")) ? null : reader.GetString(reader.GetOrdinal("CoverImage")),
                    BannerImage = reader.IsDBNull(reader.GetOrdinal("BannerImage")) ? null : reader.GetString(reader.GetOrdinal("BannerImage")),
                    MetaTitle = reader.IsDBNull(reader.GetOrdinal("MetaTitle")) ? null : reader.GetString(reader.GetOrdinal("MetaTitle")),
                    MetaDescription = reader.IsDBNull(reader.GetOrdinal("MetaDescription")) ? null : reader.GetString(reader.GetOrdinal("MetaDescription")),
                    MetaKeywords = reader.IsDBNull(reader.GetOrdinal("MetaKeywords")) ? null : reader.GetString(reader.GetOrdinal("MetaKeywords")),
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

        public long CreatePage(CreatePageRequest request, string ipAddress, string createdBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Page_Create", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@CompanyId", SqlDbType.BigInt) { Value = 1 });
            cmd.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.Int) { Value = 1 });
            cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 250) { Value = request.Title.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Slug", SqlDbType.NVarChar, 250) { Value = (object?)request.Slug?.Trim() ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Summary", SqlDbType.NVarChar, 1000) { Value = request.Summary.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Content", SqlDbType.NVarChar) { Value = request.Content });
            cmd.Parameters.Add(new SqlParameter("@Language", SqlDbType.NVarChar, 50) { Value = request.Language });
            cmd.Parameters.Add(new SqlParameter("@Author", SqlDbType.NVarChar, 100) { Value = request.Author });
            cmd.Parameters.Add(new SqlParameter("@PublishDate", SqlDbType.Date) { Value = request.PublishDate.Date });
            cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = request.Status });
            cmd.Parameters.Add(new SqlParameter("@Featured", SqlDbType.Bit) { Value = request.Featured });
            cmd.Parameters.Add(new SqlParameter("@CoverImage", SqlDbType.NVarChar, 500) { Value = (object?)request.CoverImage ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@BannerImage", SqlDbType.NVarChar, 500) { Value = (object?)request.BannerImage ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@MetaTitle", SqlDbType.NVarChar, 250) { Value = (object?)request.MetaTitle ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@MetaDescription", SqlDbType.NVarChar, 500) { Value = (object?)request.MetaDescription ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@MetaKeywords", SqlDbType.NVarChar, 500) { Value = (object?)request.MetaKeywords ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@IPAddress", SqlDbType.NVarChar, 64) { Value = ipAddress });
            cmd.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.NVarChar, 128) { Value = createdBy });

            conn.Open();
            return Convert.ToInt64(cmd.ExecuteScalar());
        }

        public bool UpdatePage(long pageId, UpdatePageRequest request, string ipAddress, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Page_Update", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@PageId", SqlDbType.BigInt) { Value = pageId });
            cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 250) { Value = request.Title.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Slug", SqlDbType.NVarChar, 250) { Value = (object?)request.Slug?.Trim() ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Summary", SqlDbType.NVarChar, 1000) { Value = request.Summary.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Content", SqlDbType.NVarChar) { Value = request.Content });
            cmd.Parameters.Add(new SqlParameter("@Language", SqlDbType.NVarChar, 50) { Value = request.Language });
            cmd.Parameters.Add(new SqlParameter("@Author", SqlDbType.NVarChar, 100) { Value = request.Author });
            cmd.Parameters.Add(new SqlParameter("@PublishDate", SqlDbType.Date) { Value = request.PublishDate.Date });
            cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = request.Status });
            cmd.Parameters.Add(new SqlParameter("@Featured", SqlDbType.Bit) { Value = request.Featured });
            cmd.Parameters.Add(new SqlParameter("@CoverImage", SqlDbType.NVarChar, 500) { Value = (object?)request.CoverImage ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@BannerImage", SqlDbType.NVarChar, 500) { Value = (object?)request.BannerImage ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@MetaTitle", SqlDbType.NVarChar, 250) { Value = (object?)request.MetaTitle ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@MetaDescription", SqlDbType.NVarChar, 500) { Value = (object?)request.MetaDescription ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@MetaKeywords", SqlDbType.NVarChar, 500) { Value = (object?)request.MetaKeywords ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@IPAddress", SqlDbType.NVarChar, 64) { Value = ipAddress });
            cmd.Parameters.Add(new SqlParameter("@UpdatedBy", SqlDbType.NVarChar, 128) { Value = updatedBy });

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool DeletePage(long pageId, string deletedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Page_Delete", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add(new SqlParameter("@PageId", SqlDbType.BigInt) { Value = pageId });
            cmd.Parameters.Add(new SqlParameter("@DeletedBy", SqlDbType.NVarChar, 128) { Value = deletedBy });
            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public (bool Success, bool IsActive, string Status) ToggleStatus(long pageId, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Page_ToggleStatus", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add(new SqlParameter("@PageId", SqlDbType.BigInt) { Value = pageId });
            cmd.Parameters.Add(new SqlParameter("@UpdatedBy", SqlDbType.NVarChar, 128) { Value = updatedBy });
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return (true, reader.GetBoolean(reader.GetOrdinal("IsActive")), reader.GetString(reader.GetOrdinal("Status")));
            }
            return (false, false, "Unknown");
        }

        public (bool Success, bool Featured) ToggleFeatured(long pageId, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_Page_ToggleFeatured", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add(new SqlParameter("@PageId", SqlDbType.BigInt) { Value = pageId });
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
