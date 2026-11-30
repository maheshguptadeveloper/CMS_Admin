using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models
{
    public class PageListItemDto
    {
        public long PageId { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Language { get; set; } = "English";
        public string Author { get; set; } = "Admin";
        public DateTime PublishDate { get; set; }
        public string Status { get; set; } = "Draft";
        public bool Featured { get; set; }
        public string? CoverImage { get; set; }
        public string? BannerImage { get; set; }
        public string? MetaTitle { get; set; }
        public string? MetaDescription { get; set; }
        public string? MetaKeywords { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string Id { get; set; } = string.Empty;
    }

    public class PageDetailDto : PageListItemDto
    {
        public string CreatedBy { get; set; } = string.Empty;
        public string? UpdatedBy { get; set; }
    }

    public class CreatePageRequest
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(250, MinimumLength = 2, ErrorMessage = "Title must be between 2 and 250 characters.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Slug cannot exceed 250 characters.")]
        public string? Slug { get; set; }

        [Required(ErrorMessage = "Summary is required.")]
        [StringLength(1000, ErrorMessage = "Summary cannot exceed 1000 characters.")]
        public string Summary { get; set; } = string.Empty;

        [Required(ErrorMessage = "Content is required.")]
        public string Content { get; set; } = string.Empty;

        public string Language { get; set; } = "English";

        public string Author { get; set; } = "Admin";

        [Required(ErrorMessage = "Publish date is required.")]
        public DateTime PublishDate { get; set; }

        public string Status { get; set; } = "Draft";

        public bool Featured { get; set; }

        public string? CoverImage { get; set; }

        public string? BannerImage { get; set; }

        [StringLength(250)]
        public string? MetaTitle { get; set; }

        [StringLength(500)]
        public string? MetaDescription { get; set; }

        [StringLength(500)]
        public string? MetaKeywords { get; set; }
    }

    public class UpdatePageRequest : CreatePageRequest
    {
    }
}
