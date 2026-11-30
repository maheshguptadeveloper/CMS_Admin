using System;
using System.Collections.Generic;

namespace CMS_Admin.Models
{
    public class DashboardKpisDto
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int TotalBusinesses { get; set; }
        public int ActiveBusinesses { get; set; }
        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
        public int TotalCategories { get; set; }
        public int TotalEvents { get; set; }
        public int TotalNews { get; set; }
        public int TotalBanners { get; set; }
        public int TotalAlbums { get; set; }
        public int TotalMedia { get; set; }
        public int TotalPages { get; set; }
        public int TotalEnquiries { get; set; }
        public int NewEnquiries { get; set; }
        public int InProgressEnquiries { get; set; }
        public int ResolvedEnquiries { get; set; }
    }

    public class DashboardEnquiryItemDto
    {
        public long EnquiryId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? MobileNumber { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string EnquiryType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public DateTime DateCreated { get; set; }
    }

    public class DashboardEventItemDto
    {
        public long EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime? EventDate { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public string Image { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class DashboardProductItemDto
    {
        public long ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int StockQuantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool IsFeatured { get; set; }
        public bool IsActive { get; set; }
    }

    public class DashboardBusinessItemDto
    {
        public long BusinessId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Area { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsVerified { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsActive { get; set; }
        public string LogoUrl { get; set; } = string.Empty;
    }

    public class DashboardSummaryDto
    {
        public DashboardKpisDto Kpis { get; set; } = new DashboardKpisDto();
        public List<DashboardEnquiryItemDto> RecentEnquiries { get; set; } = new List<DashboardEnquiryItemDto>();
        public List<DashboardEventItemDto> RecentEvents { get; set; } = new List<DashboardEventItemDto>();
        public List<DashboardProductItemDto> RecentProducts { get; set; } = new List<DashboardProductItemDto>();
        public List<DashboardBusinessItemDto> RecentBusinesses { get; set; } = new List<DashboardBusinessItemDto>();
    }
}
