using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models
{
    public class AlbumListItemDto
    {
        public long AlbumId { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Language { get; set; } = "English";
        public string? CoverImage { get; set; }
        public int PhotoCount { get; set; }
        public DateTime PublishDate { get; set; }
        public string Author { get; set; } = "Admin";
        public string Status { get; set; } = "Draft";
        public bool Featured { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string Id { get; set; } = string.Empty;
    }

    public class AlbumDetailDto : AlbumListItemDto
    {
        public string CreatedBy { get; set; } = string.Empty;
        public string? UpdatedBy { get; set; }
    }

    public class CreateAlbumRequest
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(250, MinimumLength = 2, ErrorMessage = "Title must be between 2 and 250 characters.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Slug cannot exceed 250 characters.")]
        public string? Slug { get; set; }

        public string? Description { get; set; }

        public string Language { get; set; } = "English";

        public string? CoverImage { get; set; }

        public int PhotoCount { get; set; } = 0;

        [Required(ErrorMessage = "Publish date is required.")]
        public DateTime PublishDate { get; set; }

        public string Author { get; set; } = "Admin";

        public string Status { get; set; } = "Draft";

        public bool Featured { get; set; }
    }

    public class UpdateAlbumRequest : CreateAlbumRequest
    {
    }
}
