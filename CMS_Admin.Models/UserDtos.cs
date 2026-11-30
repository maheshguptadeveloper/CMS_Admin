using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models
{
    public class UserListItemDto
    {
        public long UserId { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public long RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string RoleCode { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? MobileNumber { get; set; }
        public bool IsActive { get; set; }
        public bool IsLocked { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public string? ProfileImage { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string Id { get; set; } = string.Empty;
        public bool IsFaceEnrolled { get; set; }
        public DateTime? FaceEnrolledAt { get; set; }
    }

    public class UserDetailDto
    {
        public long UserId { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public long RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string RoleCode { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? MobileNumber { get; set; }
        public bool IsActive { get; set; }
        public bool IsLocked { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public string? ProfileImage { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string Id { get; set; } = string.Empty;
        public bool IsFaceEnrolled { get; set; }
        public DateTime? FaceEnrolledAt { get; set; }
    }

    public class CreateUserRequest
    {
        [Required(ErrorMessage = "Please select a role.")]
        [Range(1, long.MaxValue, ErrorMessage = "Please select a valid role.")]
        public long RoleId { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 100 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9._@+-]+$", ErrorMessage = "Username can only contain letters, numbers, dots (.), underscores (_), hyphens (-), and @.")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [StringLength(150, MinimumLength = 5, ErrorMessage = "Email must be between 5 and 150 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Please enter a valid email address (e.g. name@domain.com).")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&#^]).{8,100}$", ErrorMessage = "Password must be at least 8 characters long and contain at least one uppercase letter, one lowercase letter, one number, and one special character (@$!%*?&#^).")]
        public string Password { get; set; } = string.Empty;

        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Mobile number must be a valid 10-digit number.")]
        public string? MobileNumber { get; set; }

        public string? ProfileImage { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class UpdateUserRequest
    {
        [Required(ErrorMessage = "Please select a role.")]
        [Range(1, long.MaxValue, ErrorMessage = "Please select a valid role.")]
        public long RoleId { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 100 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9._@+-]+$", ErrorMessage = "Username can only contain letters, numbers, dots (.), underscores (_), hyphens (-), and @.")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [StringLength(150, MinimumLength = 5, ErrorMessage = "Email must be between 5 and 150 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Please enter a valid email address (e.g. name@domain.com).")]
        public string Email { get; set; } = string.Empty;

        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&#^]).{8,100}$", ErrorMessage = "Password must be at least 8 characters long and contain at least one uppercase letter, one lowercase letter, one number, and one special character (@$!%*?&#^).")]
        public string? Password { get; set; } // If empty/null, keep existing password

        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Mobile number must be a valid 10-digit number.")]
        public string? MobileNumber { get; set; }

        public string? ProfileImage { get; set; }

        public bool IsActive { get; set; }
    }

    public class RoleDropdownItem
    {
        public long RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string RoleCode { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
