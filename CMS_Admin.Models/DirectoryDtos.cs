using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models
{
    public class DirectoryListItemDto
    {
        public long BusinessId { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? ContactPerson { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Website { get; set; }
        public string Address { get; set; } = string.Empty;
        public string Area { get; set; } = "Anand Nagar";
        public string? Pincode { get; set; }
        public string? Description { get; set; }
        public string? OpeningHours { get; set; }
        public string? LogoUrl { get; set; }
        public string? BannerUrl { get; set; }
        public string Status { get; set; } = "Active";
        public bool IsVerified { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string Id { get; set; } = string.Empty;
    }

    public class DirectoryDetailDto : DirectoryListItemDto
    {
        public string CreatedBy { get; set; } = string.Empty;
        public string? UpdatedBy { get; set; }
    }

    public class CreateDirectoryRequest
    {
        [Required(ErrorMessage = "Business Name is required.")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Business Name must be between 2 and 200 characters.")]
        public string BusinessName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }
        public string? ContactPerson { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [StringLength(30, ErrorMessage = "Phone cannot exceed 30 characters.")]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Invalid Email Address format.")]
        public string? Email { get; set; }

        public string? Website { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters.")]
        public string Address { get; set; } = string.Empty;

        public string Area { get; set; } = "Anand Nagar";
        public string? Pincode { get; set; } = "462021";
        public string? Description { get; set; }
        public string? OpeningHours { get; set; } = "9:00 AM - 9:00 PM";
        public string? LogoUrl { get; set; }
        public string? BannerUrl { get; set; }
        public string Status { get; set; } = "Active";
        public bool IsVerified { get; set; } = true;
        public bool IsFeatured { get; set; } = false;
    }

    public class UpdateDirectoryRequest
    {
        [Required(ErrorMessage = "Business Name is required.")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Business Name must be between 2 and 200 characters.")]
        public string BusinessName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }
        public string? ContactPerson { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [StringLength(30, ErrorMessage = "Phone cannot exceed 30 characters.")]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Invalid Email Address format.")]
        public string? Email { get; set; }

        public string? Website { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters.")]
        public string Address { get; set; } = string.Empty;

        public string Area { get; set; } = "Anand Nagar";
        public string? Pincode { get; set; } = "462021";
        public string? Description { get; set; }
        public string? OpeningHours { get; set; } = "9:00 AM - 9:00 PM";
        public string? LogoUrl { get; set; }
        public string? BannerUrl { get; set; }
        public string Status { get; set; } = "Active";
        public bool IsVerified { get; set; } = true;
        public bool IsFeatured { get; set; } = false;
    }
}
