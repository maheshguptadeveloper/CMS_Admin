using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models
{
    public class RoleListItemDto
    {
        public long RoleId { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string RoleCode { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int SortOrder { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string Id { get; set; } = string.Empty;
        public int PermissionCount { get; set; }
        public int TotalAssignedCount { get; set; }
        public int UserCount { get; set; }
    }

    public class RoleModulePermissionDto
    {
        public long ModuleId { get; set; }
        public int PermissionId { get; set; }
        public bool IsAllowed { get; set; } = true;
    }

    public class RoleDetailDto
    {
        public long RoleId { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string RoleCode { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int SortOrder { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string? UpdatedBy { get; set; }
        public string Id { get; set; } = string.Empty;
        public List<RoleModulePermissionDto> Permissions { get; set; } = new List<RoleModulePermissionDto>();
    }

    public class RoleModulePermissionInputDto
    {
        [Required]
        public long ModuleId { get; set; }

        [Required]
        public int PermissionId { get; set; }
    }

    public class CreateRoleRequest
    {
        [Required(ErrorMessage = "Role name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Role name must be between 2 and 100 characters.")]
        public string RoleName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role code is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Role code must be between 2 and 50 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9_-]+$", ErrorMessage = "Role code can only contain letters, numbers, underscores (_), and hyphens (-).")]
        public string RoleCode { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public int SortOrder { get; set; } = 0;

        public List<RoleModulePermissionInputDto> Permissions { get; set; } = new List<RoleModulePermissionInputDto>();
    }

    public class UpdateRoleRequest
    {
        [Required(ErrorMessage = "Role name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Role name must be between 2 and 100 characters.")]
        public string RoleName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role code is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Role code must be between 2 and 50 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9_-]+$", ErrorMessage = "Role code can only contain letters, numbers, underscores (_), and hyphens (-).")]
        public string RoleCode { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public int SortOrder { get; set; } = 0;

        public List<RoleModulePermissionInputDto> Permissions { get; set; } = new List<RoleModulePermissionInputDto>();
    }

    public class ModuleMetadataDto
    {
        public long ModuleId { get; set; }
        public long? ParentModuleId { get; set; }
        public string ModuleName { get; set; } = string.Empty;
        public string ModuleCode { get; set; } = string.Empty;
        public string? Route { get; set; }
        public string? Icon { get; set; }
        public int SortOrder { get; set; }
    }

    public class PermissionOptionDto
    {
        public int PermissionId { get; set; }
        public string PermissionName { get; set; } = string.Empty;
        public string PermissionCode { get; set; } = string.Empty;
        public int SortOrder { get; set; }
    }

    public class PermissionMetadataDto
    {
        public List<ModuleMetadataDto> Modules { get; set; } = new List<ModuleMetadataDto>();
        public List<PermissionOptionDto> Permissions { get; set; } = new List<PermissionOptionDto>();
    }
}
