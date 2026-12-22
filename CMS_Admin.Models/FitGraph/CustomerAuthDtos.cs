using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models.FitGraph
{
    public class CustomerRegisterRequest
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 150 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(180)]
        public string Email { get; set; } = string.Empty;

        [StringLength(25, ErrorMessage = "Mobile number cannot exceed 25 characters.")]
        [RegularExpression(@"^(\+91[\-\s]?)?[6-9]\d{9}$", ErrorMessage = "Please enter a valid 10-digit Indian mobile number (starting with 6-9, optional +91).")]
        public string? MobileNumber { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
        public string Password { get; set; } = string.Empty;

        public bool AcceptTerms { get; set; } = true;
        public bool MarketingConsent { get; set; } = false;
    }

    public class CustomerLoginRequest
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;
    }

    public class CustomerRefreshTokenRequest
    {
        [Required(ErrorMessage = "Refresh token is required.")]
        public string RefreshToken { get; set; } = string.Empty;
    }

    public class CustomerProfileDto
    {
        public long CustomerId { get; set; }
        public Guid CustomerGuid { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? MobileNumber { get; set; }
        public string? ProfileImageUrl { get; set; }
        public bool IsEmailVerified { get; set; }
        public bool MarketingConsent { get; set; }
        public DateTime? LastLoginAtUtc { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }

    public class CustomerAuthResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? TokenExpiresAt { get; set; }
        public CustomerProfileDto? Customer { get; set; }
    }

    public class CustomerRecord
    {
        public long CustomerId { get; set; }
        public Guid CustomerGuid { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? MobileNumber { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        public string? ProfileImageUrl { get; set; }
        public bool IsActive { get; set; }
        public bool IsEmailVerified { get; set; }
        public bool IsLocked { get; set; }
        public int FailedLoginAttempts { get; set; }
        public DateTime? LockoutUntilUtc { get; set; }
        public DateTime? LastLoginAtUtc { get; set; }
        public string? LastLoginIp { get; set; }
        public DateTime? AcceptedTermsAtUtc { get; set; }
        public bool MarketingConsent { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime? UpdatedAtUtc { get; set; }
    }

    public class CustomerRefreshTokenRecord
    {
        public long CustomerRefreshTokenId { get; set; }
        public long CustomerId { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime TokenExpiryDateUtc { get; set; }
        public bool IsRevoked { get; set; }
        public DateTime? RevokedAtUtc { get; set; }
        public string? ReplacedByToken { get; set; }
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}
