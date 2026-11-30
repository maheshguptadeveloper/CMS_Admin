namespace CMS_Admin.Models
{
    public class User
    {
        public long UserId { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public long RoleId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? MobileNumber { get; set; }
        public string? ProfileImage { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        public string? PasswordSalt { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsLocked { get; set; } = false;
        public int FailedLoginAttempts { get; set; } = 0;
        public DateTime? LockoutUntil { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public DateTime PasswordChangedDate { get; set; } = DateTime.Now;
        public bool MustChangePassword { get; set; } = false;
        public bool IsPublished { get; set; } = true;
        public string? PublishedBy { get; set; }
        public DateTime? DatePublished { get; set; }
        public bool DisplayOnWeb { get; set; } = false;
        public int SortOrder { get; set; } = 0;
        public string? Tag { get; set; }
        public string? Comments { get; set; }
        public string IPAddress { get; set; } = "127.0.0.1";
        public long? CreatedByUserId { get; set; }
        public string CreatedBy { get; set; } = "ADMIN";
        public DateTime DateCreated { get; set; } = DateTime.Now;
        public long? UpdatedByUserId { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? LastUpdated { get; set; }
        public bool IsDeleted { get; set; } = false;
        public string? DeletedBy { get; set; }
        public DateTime? DateDeleted { get; set; }
        public string Id { get; set; } = Guid.NewGuid().ToString();
        
        // Joined info
        public string? RoleName { get; set; }
        public string? RoleCode { get; set; }
        public string? CompanyName { get; set; }
        public string? SiteName { get; set; }
    }
}

