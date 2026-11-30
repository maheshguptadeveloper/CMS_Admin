using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models
{
    public class BannerListItemDto
    {
        public long BannerId { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Image { get; set; } = string.Empty;
        public string? ButtonText { get; set; }
        public string? ButtonLink { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }
        public int SortOrder { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string Id { get; set; } = string.Empty;
    }

    public class BannerDetailDto
    {
        public long BannerId { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Image { get; set; } = string.Empty;
        public string? ButtonText { get; set; }
        public string? ButtonLink { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }
        public int SortOrder { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string? UpdatedBy { get; set; }
        public string Id { get; set; } = string.Empty;
    }

    public class CreateBannerRequest
    {
        [Required(ErrorMessage = "Banner title is required.")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Title must be between 2 and 200 characters.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Banner image is required.")]
        public string Image { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Button text cannot exceed 100 characters.")]
        public string? ButtonText { get; set; }

        [StringLength(500, ErrorMessage = "Button link cannot exceed 500 characters.")]
        public string? ButtonLink { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; } = true;

        public int SortOrder { get; set; } = 1;
    }

    public class UpdateBannerRequest
    {
        [Required(ErrorMessage = "Banner title is required.")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Title must be between 2 and 200 characters.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Banner image is required.")]
        public string Image { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Button text cannot exceed 100 characters.")]
        public string? ButtonText { get; set; }

        [StringLength(500, ErrorMessage = "Button link cannot exceed 500 characters.")]
        public string? ButtonLink { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; } = true;

        public int SortOrder { get; set; } = 1;
    }
}
