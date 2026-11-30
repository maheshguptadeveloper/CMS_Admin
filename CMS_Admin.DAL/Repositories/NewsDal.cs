using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public class NewsDal : INewsDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public NewsDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<NewsCategoryDto> GetAllCategories()
        {
            var list = new List<NewsCategoryDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_NewsCategory_GetAll", conn) { CommandType = CommandType.StoredProcedure };
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new NewsCategoryDto
                {
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    CategoryName = reader.GetString(reader.GetOrdinal("CategoryName")),
                    CategoryCode = reader.GetString(reader.GetOrdinal("CategoryCode")),
                    DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder"))
                });
            }
            return list;
        }

        public List<NewsListItemDto> GetAllNews(string? searchText, string? category, string? language, string? status)
        {
            var list = new List<NewsListItemDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_News_GetAll", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@SearchText", SqlDbType.NVarChar, 100) { Value = (object?)searchText ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Category", SqlDbType.NVarChar, 100) { Value = (object?)category ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Language", SqlDbType.NVarChar, 50) { Value = (object?)language ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = (object?)status ?? DBNull.Value });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new NewsListItemDto
                {
                    NewsId = reader.GetInt64(reader.GetOrdinal("NewsId")),
                    CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                    SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    Summary = reader.GetString(reader.GetOrdinal("Summary")),
                    Content = reader.GetString(reader.GetOrdinal("Content")),
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? "Other" : reader.GetString(reader.GetOrdinal("Category")),
                    Language = reader.GetString(reader.GetOrdinal("Language")),
                    Author = reader.GetString(reader.GetOrdinal("Author")),
                    PublishDate = reader.GetDateTime(reader.GetOrdinal("PublishDate")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    Featured = reader.GetBoolean(reader.GetOrdinal("Featured")),
                    Image = reader.IsDBNull(reader.GetOrdinal("Image")) ? null : reader.GetString(reader.GetOrdinal("Image")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                    Id = reader.GetString(reader.GetOrdinal("Id"))
                });
            }
            return list;
        }

        public NewsDetailDto? GetNewsById(long newsId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_News_GetById", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add(new SqlParameter("@NewsId", SqlDbType.BigInt) { Value = newsId });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new NewsDetailDto
                {
                    NewsId = reader.GetInt64(reader.GetOrdinal("NewsId")),
                    CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                    SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    Summary = reader.GetString(reader.GetOrdinal("Summary")),
                    Content = reader.GetString(reader.GetOrdinal("Content")),
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? "Other" : reader.GetString(reader.GetOrdinal("Category")),
                    Language = reader.GetString(reader.GetOrdinal("Language")),
                    Author = reader.GetString(reader.GetOrdinal("Author")),
                    PublishDate = reader.GetDateTime(reader.GetOrdinal("PublishDate")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    Featured = reader.GetBoolean(reader.GetOrdinal("Featured")),
                    Image = reader.IsDBNull(reader.GetOrdinal("Image")) ? null : reader.GetString(reader.GetOrdinal("Image")),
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

        public long CreateNews(CreateNewsRequest request, string ipAddress, string createdBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_News_Create", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@CompanyId", SqlDbType.BigInt) { Value = 1 });
            cmd.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.Int) { Value = 1 });
            cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 250) { Value = request.Title.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Summary", SqlDbType.NVarChar, 1000) { Value = request.Summary.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Content", SqlDbType.NVarChar) { Value = request.Content });
            cmd.Parameters.Add(new SqlParameter("@CategoryId", SqlDbType.Int) { Value = request.CategoryId });
            cmd.Parameters.Add(new SqlParameter("@Language", SqlDbType.NVarChar, 50) { Value = request.Language });
            cmd.Parameters.Add(new SqlParameter("@Author", SqlDbType.NVarChar, 100) { Value = request.Author });
            cmd.Parameters.Add(new SqlParameter("@PublishDate", SqlDbType.Date) { Value = request.PublishDate.Date });
            cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = request.Status });
            cmd.Parameters.Add(new SqlParameter("@Featured", SqlDbType.Bit) { Value = request.Featured });
            cmd.Parameters.Add(new SqlParameter("@Image", SqlDbType.NVarChar, 500) { Value = (object?)request.Image ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@IPAddress", SqlDbType.NVarChar, 64) { Value = ipAddress });
            cmd.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.NVarChar, 128) { Value = createdBy });

            conn.Open();
            var res = cmd.ExecuteScalar();
            return Convert.ToInt64(res);
        }

        public bool UpdateNews(long newsId, UpdateNewsRequest request, string ipAddress, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_News_Update", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@NewsId", SqlDbType.BigInt) { Value = newsId });
            cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 250) { Value = request.Title.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Summary", SqlDbType.NVarChar, 1000) { Value = request.Summary.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Content", SqlDbType.NVarChar) { Value = request.Content });
            cmd.Parameters.Add(new SqlParameter("@CategoryId", SqlDbType.Int) { Value = request.CategoryId });
            cmd.Parameters.Add(new SqlParameter("@Language", SqlDbType.NVarChar, 50) { Value = request.Language });
            cmd.Parameters.Add(new SqlParameter("@Author", SqlDbType.NVarChar, 100) { Value = request.Author });
            cmd.Parameters.Add(new SqlParameter("@PublishDate", SqlDbType.Date) { Value = request.PublishDate.Date });
            cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = request.Status });
            cmd.Parameters.Add(new SqlParameter("@Featured", SqlDbType.Bit) { Value = request.Featured });
            cmd.Parameters.Add(new SqlParameter("@Image", SqlDbType.NVarChar, 500) { Value = (object?)request.Image ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@IPAddress", SqlDbType.NVarChar, 64) { Value = ipAddress });
            cmd.Parameters.Add(new SqlParameter("@UpdatedBy", SqlDbType.NVarChar, 128) { Value = updatedBy });

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool DeleteNews(long newsId, string deletedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_News_Delete", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add(new SqlParameter("@NewsId", SqlDbType.BigInt) { Value = newsId });
            cmd.Parameters.Add(new SqlParameter("@DeletedBy", SqlDbType.NVarChar, 128) { Value = deletedBy });
            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public (bool Success, bool IsActive, string Status) ToggleStatus(long newsId, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_News_ToggleStatus", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add(new SqlParameter("@NewsId", SqlDbType.BigInt) { Value = newsId });
            cmd.Parameters.Add(new SqlParameter("@UpdatedBy", SqlDbType.NVarChar, 128) { Value = updatedBy });
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return (true, reader.GetBoolean(reader.GetOrdinal("IsActive")), reader.GetString(reader.GetOrdinal("Status")));
            }
            return (false, false, "Unknown");
        }

        public (bool Success, bool Featured) ToggleFeatured(long newsId, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_News_ToggleFeatured", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add(new SqlParameter("@NewsId", SqlDbType.BigInt) { Value = newsId });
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
