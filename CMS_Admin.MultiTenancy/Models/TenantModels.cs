using System;
using System.Collections.Generic;

namespace CMS_Admin.MultiTenancy.Models
{
    public class TenantContext
    {
        public int SiteId { get; set; }
        public Guid SiteGuid { get; set; }
        public string SiteCode { get; set; } = "anand-nagar";
        public string SiteName { get; set; } = "Anand Nagar Smart City Portal";
        public string DatabaseServer { get; set; } = "172.22.8.250";
        public string DatabaseName { get; set; } = "Mahesh_CMS";
        public string ConnectionString { get; set; } = string.Empty;
        public string ProvisioningStatus { get; set; } = "READY";
        public bool IsActive { get; set; } = true;
        public string ThemeCode { get; set; } = "GREEN_EMERALD";
        public string PrimaryColor { get; set; } = "#0f5132";
        public string TemplateCode { get; set; } = "PORTAL_CITY";
        public List<string> AssignedModules { get; set; } = new List<string>();
    }

    public class MasterSiteDto
    {
        public int SiteId { get; set; }
        public Guid SiteGuid { get; set; }
        public string SiteCode { get; set; } = string.Empty;
        public string SiteName { get; set; } = string.Empty;
        public string ContactName { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string? ContactMobile { get; set; }
        public string DatabaseServer { get; set; } = "172.22.8.250";
        public string DatabaseName { get; set; } = string.Empty;
        public string ProvisioningStatus { get; set; } = "PENDING";
        public string? ProvisioningError { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public string ThemeName { get; set; } = string.Empty;
        public string PrimaryColor { get; set; } = string.Empty;
        public string TemplateName { get; set; } = string.Empty;
        public int AssignedModulesCount { get; set; }
        public string? PrimaryDomain { get; set; }
    }

    public class CreateSiteApiRequest
    {
        public string SiteName { get; set; } = string.Empty;
        public string SiteCode { get; set; } = string.Empty;
        public string? Domain { get; set; }
        public string ContactName { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string? ContactMobile { get; set; }
        public string? SiteDescription { get; set; }
        public int TemplateId { get; set; } = 1;
        public int ThemeId { get; set; } = 1;
        public List<int> AssignedModuleIds { get; set; } = new List<int>();
        public string AdminEmail { get; set; } = string.Empty;
        public string AdminPassword { get; set; } = string.Empty;
        public string AdminFullName { get; set; } = string.Empty;
        public string? DatabaseServer { get; set; }
        public string? DatabaseName { get; set; }
    }

    public class MasterThemeDto
    {
        public int ThemeId { get; set; }
        public string ThemeCode { get; set; } = string.Empty;
        public string ThemeName { get; set; } = string.Empty;
        public string PrimaryColor { get; set; } = string.Empty;
        public string SecondaryColor { get; set; } = string.Empty;
        public string AccentColor { get; set; } = string.Empty;
        public string BackgroundColor { get; set; } = "#ffffff";
        public string HeaderColor { get; set; } = string.Empty;
        public string FooterColor { get; set; } = string.Empty;
        public string TextColor { get; set; } = "#212529";
        public string ButtonColor { get; set; } = string.Empty;
        public string LinkColor { get; set; } = string.Empty;
        public string BorderColor { get; set; } = "#dee2e6";
        public string FontFamily { get; set; } = "Outfit, sans-serif";
        public bool IsActive { get; set; } = true;
    }

    public class MasterTemplateDto
    {
        public int TemplateId { get; set; }
        public string TemplateCode { get; set; } = string.Empty;
        public string TemplateName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<string> DefaultSections { get; set; } = new List<string>();
        public bool IsActive { get; set; } = true;
    }

    public class MasterModuleDto
    {
        public int ModuleId { get; set; }
        public string ModuleCode { get; set; } = string.Empty;
        public string ModuleName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Icon { get; set; } = "bi-grid";
        public string Route { get; set; } = string.Empty;
        public bool IsCoreModule { get; set; }
        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; }
        public bool IsAssigned { get; set; }
    }

    public class MasterLoginApiRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class MasterLoginApiResponse
    {
        public string Token { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "Platform SuperAdmin";
        public string Server { get; set; } = "172.22.8.250";
        public string MasterDb { get; set; } = "Mahesh_Master_CMS";
        public DateTime ExpiresAt { get; set; }
    }

    public class MasterUserDto
    {
        public long UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string RoleName { get; set; } = "Administrator";
        public string SiteCode { get; set; } = string.Empty;
        public string SiteName { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime? CreatedDate { get; set; }
    }

    public class MasterCreateUserRequest
    {
        public string SiteCode { get; set; } = "anand-nagar";
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string RoleName { get; set; } = "Administrator";
        public bool IsActive { get; set; } = true;
    }
}

