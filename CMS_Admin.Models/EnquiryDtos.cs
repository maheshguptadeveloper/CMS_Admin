using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models
{
    public class EnquiryListItemDto
    {
        public long EnquiryId { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? MobileNumber { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string EnquiryType { get; set; } = "General";
        public string Status { get; set; } = "New";
        public string Priority { get; set; } = "Normal";
        public string? AdminNotes { get; set; }
        public string? RepliedBy { get; set; }
        public DateTime? DateReplied { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string Id { get; set; } = string.Empty;
    }

    public class EnquiryDetailDto : EnquiryListItemDto
    {
        public string? UpdatedBy { get; set; }
    }

    public class CreateEnquiryRequest
    {
        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 150 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email Address is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address format.")]
        public string Email { get; set; } = string.Empty;

        [StringLength(30, ErrorMessage = "Mobile Number cannot exceed 30 characters.")]
        public string? MobileNumber { get; set; }

        [Required(ErrorMessage = "Subject is required.")]
        [StringLength(250, MinimumLength = 3, ErrorMessage = "Subject must be between 3 and 250 characters.")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Message is required.")]
        public string Message { get; set; } = string.Empty;

        public string EnquiryType { get; set; } = "General";
        public string Priority { get; set; } = "Normal";
    }

    public class UpdateEnquiryStatusRequest
    {
        [Required(ErrorMessage = "Status is required.")]
        public string Status { get; set; } = "New"; // 'New', 'In Progress', 'Resolved', 'Closed'

        public string? Priority { get; set; }
        public string? AdminNotes { get; set; }
    }
}
