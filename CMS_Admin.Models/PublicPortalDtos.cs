using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models
{
    // ==========================================
    // 1. PUBLIC MENU DTOs
    // ==========================================
    public class PublicMenuDto
    {
        public int MenuId { get; set; }
        public string TitleEn { get; set; } = string.Empty;
        public string TitleHi { get; set; } = string.Empty;
        public string RouteOrUrl { get; set; } = string.Empty;
        public int? ParentMenuId { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public bool IsPublished { get; set; } = true;
        public string Target { get; set; } = "_self";
        public bool IsSystem { get; set; }
        public string ModuleType { get; set; } = "CUSTOM";
        public string? Icon { get; set; }
        public int? PageId { get; set; }
        public string? MappedPageTitle { get; set; }
        public string? MappedPageSlug { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
        public List<PublicMenuDto> Children { get; set; } = new List<PublicMenuDto>();
    }

    public class CreatePublicMenuRequest
    {
        [Required(ErrorMessage = "Title in English is required.")]
        [StringLength(100)]
        public string TitleEn { get; set; } = string.Empty;

        [Required(ErrorMessage = "Title in Hindi is required.")]
        [StringLength(100)]
        public string TitleHi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Route or URL is required.")]
        [StringLength(250)]
        public string RouteOrUrl { get; set; } = string.Empty;

        public int? ParentMenuId { get; set; }
        public int DisplayOrder { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public bool IsPublished { get; set; } = true;
        public string Target { get; set; } = "_self";
        public bool IsSystem { get; set; } = false;
        public string ModuleType { get; set; } = "CUSTOM";
        public string? Icon { get; set; }
        public int? PageId { get; set; }
    }

    public class UpdatePublicMenuRequest : CreatePublicMenuRequest
    {
    }

    // ==========================================
    // 2. EXPLORE ITEM DTOs
    // ==========================================
    public class ExploreItemDto
    {
        public int ExploreId { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string TitleEn { get; set; } = string.Empty;
        public string? TitleHi { get; set; }
        public string CategoryLabelEn { get; set; } = string.Empty;
        public string? CategoryLabelHi { get; set; }
        public string LocationEn { get; set; } = string.Empty;
        public string? LocationHi { get; set; }
        public string SummaryEn { get; set; } = string.Empty;
        public string? SummaryHi { get; set; }
        public string? HistoryEn { get; set; }
        public string? HistoryHi { get; set; }
        public string Image { get; set; } = string.Empty;
        public string? OfficialLink { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
    }

    public class CreateExploreItemRequest
    {
        [Required]
        [StringLength(100)]
        public string Slug { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string TitleEn { get; set; } = string.Empty;

        [StringLength(200)]
        public string? TitleHi { get; set; }

        [Required]
        [StringLength(100)]
        public string CategoryLabelEn { get; set; } = string.Empty;

        [StringLength(100)]
        public string? CategoryLabelHi { get; set; }

        [Required]
        [StringLength(250)]
        public string LocationEn { get; set; } = string.Empty;

        [StringLength(250)]
        public string? LocationHi { get; set; }

        [Required]
        [StringLength(1000)]
        public string SummaryEn { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? SummaryHi { get; set; }

        public string? HistoryEn { get; set; }
        public string? HistoryHi { get; set; }

        [Required]
        [StringLength(500)]
        public string Image { get; set; } = string.Empty;

        [StringLength(500)]
        public string? OfficialLink { get; set; }

        public int DisplayOrder { get; set; } = 0;
        public bool IsActive { get; set; } = true;
    }

    public class UpdateExploreItemRequest : CreateExploreItemRequest
    {
    }

    // ==========================================
    // 3. TRANSPORT DTOs
    // ==========================================
    public class TransportDto
    {
        public int TransportId { get; set; }
        public string Category { get; set; } = string.Empty;
        public string CategoryLabelEn { get; set; } = string.Empty;
        public string? CategoryLabelHi { get; set; }
        public string TitleEn { get; set; } = string.Empty;
        public string? TitleHi { get; set; }
        public string? BadgeEn { get; set; }
        public string? BadgeHi { get; set; }
        public string Icon { get; set; } = "🚆";
        public string SummaryEn { get; set; } = string.Empty;
        public string? SummaryHi { get; set; }
        public string DetailsEnJson { get; set; } = "[]";
        public string? DetailsHiJson { get; set; }
        public List<string> DetailsEn { get; set; } = new List<string>();
        public List<string> DetailsHi { get; set; } = new List<string>();
        public string? MapLink { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
    }

    public class CreateTransportRequest
    {
        [Required]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string CategoryLabelEn { get; set; } = string.Empty;

        [StringLength(100)]
        public string? CategoryLabelHi { get; set; }

        [Required]
        [StringLength(200)]
        public string TitleEn { get; set; } = string.Empty;

        [StringLength(200)]
        public string? TitleHi { get; set; }

        [StringLength(100)]
        public string? BadgeEn { get; set; }

        [StringLength(100)]
        public string? BadgeHi { get; set; }

        [StringLength(50)]
        public string Icon { get; set; } = "🚆";

        [Required]
        [StringLength(1000)]
        public string SummaryEn { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? SummaryHi { get; set; }

        public string DetailsEnJson { get; set; } = "[]";
        public string? DetailsHiJson { get; set; }

        public List<string>? DetailsEn { get; set; }
        public List<string>? DetailsHi { get; set; }

        [StringLength(500)]
        public string? MapLink { get; set; }

        public int DisplayOrder { get; set; } = 0;
        public bool IsActive { get; set; } = true;
    }

    public class UpdateTransportRequest : CreateTransportRequest
    {
    }

    // ==========================================
    // 4. CITY SETTING DTOs
    // ==========================================
    public class CitySettingDto
    {
        public string SettingKey { get; set; } = string.Empty;
        public string SettingValueEn { get; set; } = string.Empty;
        public string? SettingValueHi { get; set; }
        public string Category { get; set; } = "General";
        public DateTime LastUpdated { get; set; }
    }

    public class UpdateCitySettingRequest
    {
        [Required]
        public string SettingKey { get; set; } = string.Empty;

        [Required]
        public string SettingValueEn { get; set; } = string.Empty;

        public string? SettingValueHi { get; set; }

        public string Category { get; set; } = "General";
    }

    // ==========================================
    // 5. HOME SECTION DTOs
    // ==========================================
    public class HomeSectionDto
    {
        public int SectionId { get; set; }
        public string SectionCode { get; set; } = string.Empty;
        public string TitleEn { get; set; } = string.Empty;
        public string? TitleHi { get; set; }
        public string? SubtitleEn { get; set; }
        public string? SubtitleHi { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public bool IsPublished { get; set; }
        public string? CustomConfigJson { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
    }

    public class UpdateHomeSectionRequest
    {
        [Required]
        public int SectionId { get; set; }

        [Required]
        [StringLength(200)]
        public string TitleEn { get; set; } = string.Empty;

        [StringLength(200)]
        public string? TitleHi { get; set; }

        [StringLength(500)]
        public string? SubtitleEn { get; set; }

        [StringLength(500)]
        public string? SubtitleHi { get; set; }

        public int DisplayOrder { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public bool IsPublished { get; set; } = true;
        public string? CustomConfigJson { get; set; }
    }
}
