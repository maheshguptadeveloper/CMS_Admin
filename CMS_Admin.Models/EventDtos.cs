using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models
{
    public class EventCategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryCode { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
    }

    public class EventStatusDto
    {
        public int StatusId { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public string StatusCode { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
    }

    public class EventListItemDto
    {
        public long EventId { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int CategoryId { get; set; }
        public string Category { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public string Location { get; set; } = string.Empty;
        public string? Organizer { get; set; }
        public string? Image { get; set; }
        public int StatusId { get; set; }
        public string Status { get; set; } = "Upcoming";
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string Id { get; set; } = string.Empty;
    }

    public class EventDetailDto
    {
        public long EventId { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int CategoryId { get; set; }
        public string Category { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public string Location { get; set; } = string.Empty;
        public string? Organizer { get; set; }
        public string? Image { get; set; }
        public int StatusId { get; set; }
        public string Status { get; set; } = "Upcoming";
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string? UpdatedBy { get; set; }
        public string Id { get; set; } = string.Empty;
    }

    public class CreateEventRequest
    {
        [Required(ErrorMessage = "Event title is required.")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Title must be between 2 and 200 characters.")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Event date is required.")]
        public DateTime EventDate { get; set; }

        [StringLength(20, ErrorMessage = "Start time cannot exceed 20 characters.")]
        public string? StartTime { get; set; }

        [StringLength(20, ErrorMessage = "End time cannot exceed 20 characters.")]
        public string? EndTime { get; set; }

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(300, ErrorMessage = "Location cannot exceed 300 characters.")]
        public string Location { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Organizer cannot exceed 200 characters.")]
        public string? Organizer { get; set; }

        public string? Image { get; set; }

        [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters.")]
        public string Status { get; set; } = "Upcoming";
    }

    public class UpdateEventRequest
    {
        [Required(ErrorMessage = "Event title is required.")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Title must be between 2 and 200 characters.")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Event date is required.")]
        public DateTime EventDate { get; set; }

        [StringLength(20, ErrorMessage = "Start time cannot exceed 20 characters.")]
        public string? StartTime { get; set; }

        [StringLength(20, ErrorMessage = "End time cannot exceed 20 characters.")]
        public string? EndTime { get; set; }

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(300, ErrorMessage = "Location cannot exceed 300 characters.")]
        public string Location { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Organizer cannot exceed 200 characters.")]
        public string? Organizer { get; set; }

        public string? Image { get; set; }

        [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters.")]
        public string Status { get; set; } = "Upcoming";
    }
}
