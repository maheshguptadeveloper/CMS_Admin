using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public class DashboardDal : IDashboardDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public DashboardDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public DashboardSummaryDto GetSummary()
        {
            var summary = new DashboardSummaryDto();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Dashboard_GetSummary", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var reader = cmd.ExecuteReader();

            // 1. KPI Counts
            if (reader.Read())
            {
                summary.Kpis = new DashboardKpisDto
                {
                    TotalUsers = reader.GetInt32(reader.GetOrdinal("TotalUsers")),
                    ActiveUsers = reader.GetInt32(reader.GetOrdinal("ActiveUsers")),
                    TotalBusinesses = reader.GetInt32(reader.GetOrdinal("TotalBusinesses")),
                    ActiveBusinesses = reader.GetInt32(reader.GetOrdinal("ActiveBusinesses")),
                    TotalProducts = reader.GetInt32(reader.GetOrdinal("TotalProducts")),
                    ActiveProducts = reader.GetInt32(reader.GetOrdinal("ActiveProducts")),
                    TotalCategories = reader.GetInt32(reader.GetOrdinal("TotalCategories")),
                    TotalEvents = reader.GetInt32(reader.GetOrdinal("TotalEvents")),
                    TotalNews = reader.GetInt32(reader.GetOrdinal("TotalNews")),
                    TotalBanners = reader.GetInt32(reader.GetOrdinal("TotalBanners")),
                    TotalAlbums = reader.GetInt32(reader.GetOrdinal("TotalAlbums")),
                    TotalMedia = reader.GetInt32(reader.GetOrdinal("TotalMedia")),
                    TotalPages = reader.GetInt32(reader.GetOrdinal("TotalPages")),
                    TotalEnquiries = reader.GetInt32(reader.GetOrdinal("TotalEnquiries")),
                    NewEnquiries = reader.GetInt32(reader.GetOrdinal("NewEnquiries")),
                    InProgressEnquiries = reader.GetInt32(reader.GetOrdinal("InProgressEnquiries")),
                    ResolvedEnquiries = reader.GetInt32(reader.GetOrdinal("ResolvedEnquiries"))
                };
            }

            // 2. Recent Enquiries
            if (reader.NextResult())
            {
                while (reader.Read())
                {
                    summary.RecentEnquiries.Add(new DashboardEnquiryItemDto
                    {
                        EnquiryId = reader.GetInt64(reader.GetOrdinal("EnquiryId")),
                        FullName = reader.GetString(reader.GetOrdinal("FullName")),
                        Email = reader.GetString(reader.GetOrdinal("Email")),
                        MobileNumber = reader.IsDBNull(reader.GetOrdinal("MobileNumber")) ? null : reader.GetString(reader.GetOrdinal("MobileNumber")),
                        Subject = reader.GetString(reader.GetOrdinal("Subject")),
                        Message = reader.GetString(reader.GetOrdinal("Message")),
                        EnquiryType = reader.GetString(reader.GetOrdinal("EnquiryType")),
                        Status = reader.GetString(reader.GetOrdinal("Status")),
                        Priority = reader.GetString(reader.GetOrdinal("Priority")),
                        DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated"))
                    });
                }
            }

            // 3. Recent Events
            if (reader.NextResult())
            {
                while (reader.Read())
                {
                    summary.RecentEvents.Add(new DashboardEventItemDto
                    {
                        EventId = reader.GetInt64(reader.GetOrdinal("EventId")),
                        Title = reader.GetString(reader.GetOrdinal("Title")),
                        Location = reader.GetString(reader.GetOrdinal("Location")),
                        EventDate = reader.IsDBNull(reader.GetOrdinal("EventDate")) ? null : reader.GetDateTime(reader.GetOrdinal("EventDate")),
                        StartTime = reader.IsDBNull(reader.GetOrdinal("StartTime")) ? null : reader.GetString(reader.GetOrdinal("StartTime")),
                        EndTime = reader.IsDBNull(reader.GetOrdinal("EndTime")) ? null : reader.GetString(reader.GetOrdinal("EndTime")),
                        Image = reader.GetString(reader.GetOrdinal("Image")),
                        Status = reader.GetString(reader.GetOrdinal("Status")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                    });
                }
            }

            // 4. Recent Products
            if (reader.NextResult())
            {
                while (reader.Read())
                {
                    summary.RecentProducts.Add(new DashboardProductItemDto
                    {
                        ProductId = reader.GetInt64(reader.GetOrdinal("ProductId")),
                        ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                        ProductCode = reader.GetString(reader.GetOrdinal("ProductCode")),
                        CategoryName = reader.GetString(reader.GetOrdinal("CategoryName")),
                        Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                        DiscountPrice = reader.IsDBNull(reader.GetOrdinal("DiscountPrice")) ? null : reader.GetDecimal(reader.GetOrdinal("DiscountPrice")),
                        StockQuantity = reader.GetInt32(reader.GetOrdinal("StockQuantity")),
                        Unit = reader.GetString(reader.GetOrdinal("Unit")),
                        ImageUrl = reader.GetString(reader.GetOrdinal("ImageUrl")),
                        Status = reader.GetString(reader.GetOrdinal("Status")),
                        IsFeatured = reader.GetBoolean(reader.GetOrdinal("IsFeatured")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                    });
                }
            }

            // 5. Recent Businesses
            if (reader.NextResult())
            {
                while (reader.Read())
                {
                    summary.RecentBusinesses.Add(new DashboardBusinessItemDto
                    {
                        BusinessId = reader.GetInt64(reader.GetOrdinal("BusinessId")),
                        BusinessName = reader.GetString(reader.GetOrdinal("BusinessName")),
                        CategoryName = reader.GetString(reader.GetOrdinal("CategoryName")),
                        Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                        Area = reader.IsDBNull(reader.GetOrdinal("Area")) ? null : reader.GetString(reader.GetOrdinal("Area")),
                        Status = reader.GetString(reader.GetOrdinal("Status")),
                        IsVerified = reader.GetBoolean(reader.GetOrdinal("IsVerified")),
                        IsFeatured = reader.GetBoolean(reader.GetOrdinal("IsFeatured")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                        LogoUrl = reader.GetString(reader.GetOrdinal("LogoUrl"))
                    });
                }
            }

            return summary;
        }
    }
}
