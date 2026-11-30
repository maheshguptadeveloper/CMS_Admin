using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models
{
    public class MediaCategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryCode { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
    }

    public class MediaListItemDto
    {
        public long MediaId { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = "Image";
        public string FileUrl { get; set; } = string.Empty;
        public string? Thumbnail { get; set; }
        public string? FileSize { get; set; }
        public string? AltText { get; set; }
        public int CategoryId { get; set; }
        public string Category { get; set; } = string.Empty;
        public string UploadedBy { get; set; } = "Admin";
        public DateTime UploadDate { get; set; }
        public string Status { get; set; } = "Active";
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string Id { get; set; } = string.Empty;
    }

    public class MediaDetailDto : MediaListItemDto
    {
        public string CreatedBy { get; set; } = string.Empty;
        public string? UpdatedBy { get; set; }
    }

    public class CreateMediaRequest
    {
        [Required(ErrorMessage = "File name is required.")]
        public string FileName { get; set; } = string.Empty;

        public string FileType { get; set; } = "Image";

        [Required(ErrorMessage = "File URL or content is required.")]
        public string FileUrl { get; set; } = string.Empty;

        public string? Thumbnail { get; set; }

        public string? FileSize { get; set; }

        public string? AltText { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        public int CategoryId { get; set; }

        public string UploadedBy { get; set; } = "Admin";

        public string Status { get; set; } = "Active";
    }

    public class UpdateMediaRequest
    {
        [Required(ErrorMessage = "File name is required.")]
        public string FileName { get; set; } = string.Empty;

        public string FileType { get; set; } = "Image";

        public string? FileUrl { get; set; }

        public string? Thumbnail { get; set; }

        public string? FileSize { get; set; }

        public string? AltText { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        public int CategoryId { get; set; }

        public string Status { get; set; } = "Active";
    }
}
