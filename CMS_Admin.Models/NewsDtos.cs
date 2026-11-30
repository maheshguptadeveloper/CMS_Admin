using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models
{
    public class NewsCategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryCode { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
    }

    public class NewsListItemDto
    {
        public long NewsId { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Language { get; set; } = "English";
        public string Author { get; set; } = "Admin";
        public DateTime PublishDate { get; set; }
        public string Status { get; set; } = "Draft";
        public bool Featured { get; set; }
        public string? Image { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string Id { get; set; } = string.Empty;
    }

    public class NewsDetailDto : NewsListItemDto
    {
        public string CreatedBy { get; set; } = string.Empty;
        public string? UpdatedBy { get; set; }
    }

    public class CreateNewsRequest
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(250, MinimumLength = 2, ErrorMessage = "Title must be between 2 and 250 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Summary is required.")]
        [StringLength(1000, ErrorMessage = "Summary cannot exceed 1000 characters.")]
        public string Summary { get; set; } = string.Empty;

        [Required(ErrorMessage = "Content is required.")]
        public string Content { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        public int CategoryId { get; set; }

        public string Language { get; set; } = "English";

        public string Author { get; set; } = "Admin";

        [Required(ErrorMessage = "Publish date is required.")]
        public DateTime PublishDate { get; set; }

        public string Status { get; set; } = "Draft";

        public bool Featured { get; set; }

        public string? Image { get; set; }
    }

    public class UpdateNewsRequest : CreateNewsRequest
    {
    }
}
