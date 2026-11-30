using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public interface IRoleService
    {
        List<RoleListItemDto> GetAllRoles(string? searchText, string? status);
        RoleDetailDto? GetRoleById(long roleId);
        PermissionMetadataDto GetPermissionMetadata();
        (bool Success, string Message, long? NewRoleId) CreateRole(CreateRoleRequest request, string ipAddress, string createdBy);
        (bool Success, string Message) UpdateRole(long roleId, UpdateRoleRequest request, string ipAddress, string updatedBy);
        (bool Success, string Message) DeleteRole(long roleId, string deletedBy);
    }
}
