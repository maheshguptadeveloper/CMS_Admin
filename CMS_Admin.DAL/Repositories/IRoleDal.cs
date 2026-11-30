using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public interface IRoleDal
    {
        List<RoleListItemDto> GetAllRoles(string? searchText, string? status);
        RoleDetailDto? GetRoleById(long roleId);
        PermissionMetadataDto GetPermissionMetadata();
        long CreateRole(CreateRoleRequest request, string ipAddress, string createdBy);
        bool UpdateRole(long roleId, UpdateRoleRequest request, string ipAddress, string updatedBy);
        bool DeleteRole(long roleId, string deletedBy);
    }
}
