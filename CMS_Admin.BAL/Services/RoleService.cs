using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.DAL.Repositories;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public class RoleService : IRoleService
    {
        private static readonly Regex RoleCodeRegex = new(@"^[a-zA-Z0-9_-]+$", RegexOptions.Compiled);

        private readonly IRoleDal _roleDal;
        private readonly IFileLoggerService _logger;

        public RoleService(IRoleDal roleDal, IFileLoggerService logger)
        {
            _roleDal = roleDal;
            _logger = logger;
        }

        public List<RoleListItemDto> GetAllRoles(string? searchText, string? status)
        {
            return _roleDal.GetAllRoles(searchText, status);
        }

        public RoleDetailDto? GetRoleById(long roleId)
        {
            return _roleDal.GetRoleById(roleId);
        }

        public PermissionMetadataDto GetPermissionMetadata()
        {
            return _roleDal.GetPermissionMetadata();
        }

        public (bool Success, string Message, long? NewRoleId) CreateRole(CreateRoleRequest request, string ipAddress, string createdBy)
        {
            if (string.IsNullOrWhiteSpace(request.RoleName) || request.RoleName.Trim().Length < 2 || request.RoleName.Trim().Length > 100)
                return (false, "Role name must be between 2 and 100 characters long.", null);

            if (string.IsNullOrWhiteSpace(request.RoleCode) || request.RoleCode.Trim().Length < 2 || request.RoleCode.Trim().Length > 50)
                return (false, "Role code must be between 2 and 50 characters long.", null);

            if (!RoleCodeRegex.IsMatch(request.RoleCode.Trim()))
                return (false, "Role code can only contain letters, numbers, underscores (_), and hyphens (-).", null);

            try
            {
                var newRoleId = _roleDal.CreateRole(request, ipAddress, createdBy);
                _logger.LogInformation($"Role '{request.RoleName}' (ID: {newRoleId}) created successfully by {createdBy}.", nameof(RoleService));
                return (true, "Role created successfully.", newRoleId);
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error creating role '{request.RoleName}'", ex, nameof(RoleService));
                if (ex.Number == 2627 || ex.Number == 2601)
                    return (false, "A role with this name or code already exists.", null);
                return (false, ex.Message, null);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error creating role '{request.RoleName}'", ex, nameof(RoleService));
                return (false, "Failed to create role. Please check server logs.", null);
            }
        }

        public (bool Success, string Message) UpdateRole(long roleId, UpdateRoleRequest request, string ipAddress, string updatedBy)
        {
            if (roleId <= 0)
                return (false, "Invalid Role ID.");

            if (string.IsNullOrWhiteSpace(request.RoleName) || request.RoleName.Trim().Length < 2 || request.RoleName.Trim().Length > 100)
                return (false, "Role name must be between 2 and 100 characters long.");

            if (string.IsNullOrWhiteSpace(request.RoleCode) || request.RoleCode.Trim().Length < 2 || request.RoleCode.Trim().Length > 50)
                return (false, "Role code must be between 2 and 50 characters long.");

            if (!RoleCodeRegex.IsMatch(request.RoleCode.Trim()))
                return (false, "Role code can only contain letters, numbers, underscores (_), and hyphens (-).");

            try
            {
                var success = _roleDal.UpdateRole(roleId, request, ipAddress, updatedBy);
                if (success)
                {
                    _logger.LogInformation($"Role ID {roleId} ('{request.RoleName}') updated successfully by {updatedBy}.", nameof(RoleService));
                    return (true, "Role updated successfully.");
                }
                return (false, "Role not found or no changes made.");
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error updating role ID {roleId}", ex, nameof(RoleService));
                if (ex.Number == 2627 || ex.Number == 2601)
                    return (false, "A role with this name or code already exists.");
                return (false, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error updating role ID {roleId}", ex, nameof(RoleService));
                return (false, "Failed to update role. Please check server logs.");
            }
        }

        public (bool Success, string Message) DeleteRole(long roleId, string deletedBy)
        {
            if (roleId <= 0)
                return (false, "Invalid Role ID.");

            if (roleId == 1)
                return (false, "The primary Super Administrator role cannot be deleted.");

            try
            {
                var success = _roleDal.DeleteRole(roleId, deletedBy);
                if (success)
                {
                    _logger.LogInformation($"Role ID {roleId} deleted successfully by {deletedBy}.", nameof(RoleService));
                    return (true, "Role deleted successfully.");
                }
                return (false, "Role not found or could not be deleted.");
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error deleting role ID {roleId}", ex, nameof(RoleService));
                if (ex.Message.Contains("assigned") || ex.Message.Contains("active users") || ex.Number == 547)
                    return (false, "Cannot delete role because it is currently assigned to users.");
                return (false, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error deleting role ID {roleId}", ex, nameof(RoleService));
                return (false, "Failed to delete role. Please check server logs.");
            }
        }
    }
}
