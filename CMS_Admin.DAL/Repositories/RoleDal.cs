using System;
using System.Collections.Generic;
using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public class RoleDal : IRoleDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public RoleDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<RoleListItemDto> GetAllRoles(string? searchText, string? status)
        {
            var list = new List<RoleListItemDto>();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Role_GetAll", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@SearchText", SqlDbType.NVarChar, 100).Value = (object?)searchText ?? DBNull.Value;
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = (object?)status ?? DBNull.Value;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new RoleListItemDto
                {
                    RoleId = reader.GetInt64(reader.GetOrdinal("RoleId")),
                    CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                    SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                    RoleName = reader.GetString(reader.GetOrdinal("RoleName")),
                    RoleCode = reader.GetString(reader.GetOrdinal("RoleCode")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    SortOrder = reader.GetInt32(reader.GetOrdinal("SortOrder")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                    Id = reader.GetString(reader.GetOrdinal("Id")),
                    PermissionCount = reader.GetInt32(reader.GetOrdinal("PermissionCount")),
                    TotalAssignedCount = reader.GetInt32(reader.GetOrdinal("TotalAssignedCount")),
                    UserCount = reader.GetInt32(reader.GetOrdinal("UserCount"))
                });
            }

            return list;
        }

        public RoleDetailDto? GetRoleById(long roleId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Role_GetById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@RoleId", SqlDbType.BigInt).Value = roleId;

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            var detail = new RoleDetailDto
            {
                RoleId = reader.GetInt64(reader.GetOrdinal("RoleId")),
                CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                RoleName = reader.GetString(reader.GetOrdinal("RoleName")),
                RoleCode = reader.GetString(reader.GetOrdinal("RoleCode")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                SortOrder = reader.GetInt32(reader.GetOrdinal("SortOrder")),
                DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                CreatedBy = reader.GetString(reader.GetOrdinal("CreatedBy")),
                UpdatedBy = reader.IsDBNull(reader.GetOrdinal("UpdatedBy")) ? null : reader.GetString(reader.GetOrdinal("UpdatedBy")),
                Id = reader.GetString(reader.GetOrdinal("Id")),
                Permissions = new List<RoleModulePermissionDto>()
            };

            if (reader.NextResult())
            {
                while (reader.Read())
                {
                    detail.Permissions.Add(new RoleModulePermissionDto
                    {
                        ModuleId = reader.GetInt64(reader.GetOrdinal("ModuleId")),
                        PermissionId = reader.GetInt32(reader.GetOrdinal("PermissionId")),
                        IsAllowed = reader.GetBoolean(reader.GetOrdinal("IsAllowed"))
                    });
                }
            }

            return detail;
        }

        public PermissionMetadataDto GetPermissionMetadata()
        {
            var result = new PermissionMetadataDto();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Permission_GetMetadata", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var reader = cmd.ExecuteReader();

            // Result 1: Modules
            while (reader.Read())
            {
                result.Modules.Add(new ModuleMetadataDto
                {
                    ModuleId = reader.GetInt64(reader.GetOrdinal("ModuleId")),
                    ParentModuleId = reader.IsDBNull(reader.GetOrdinal("ParentModuleId")) ? null : reader.GetInt64(reader.GetOrdinal("ParentModuleId")),
                    ModuleName = reader.GetString(reader.GetOrdinal("ModuleName")),
                    ModuleCode = reader.GetString(reader.GetOrdinal("ModuleCode")),
                    Route = reader.IsDBNull(reader.GetOrdinal("Route")) ? null : reader.GetString(reader.GetOrdinal("Route")),
                    Icon = reader.IsDBNull(reader.GetOrdinal("Icon")) ? null : reader.GetString(reader.GetOrdinal("Icon")),
                    SortOrder = reader.GetInt32(reader.GetOrdinal("SortOrder"))
                });
            }

            // Result 2: Permissions
            if (reader.NextResult())
            {
                while (reader.Read())
                {
                    result.Permissions.Add(new PermissionOptionDto
                    {
                        PermissionId = reader.GetInt32(reader.GetOrdinal("PermissionId")),
                        PermissionName = reader.GetString(reader.GetOrdinal("PermissionName")),
                        PermissionCode = reader.GetString(reader.GetOrdinal("PermissionCode")),
                        SortOrder = reader.GetInt32(reader.GetOrdinal("SortOrder"))
                    });
                }
            }

            return result;
        }

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public long CreateRole(CreateRoleRequest request, string ipAddress, string createdBy)
        {
            var permissionsJson = request.Permissions != null && request.Permissions.Count > 0
                ? JsonSerializer.Serialize(request.Permissions, JsonOptions)
                : null;

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Role_Create", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@CompanyId", SqlDbType.BigInt).Value = 1;
            cmd.Parameters.Add("@SiteId", SqlDbType.Int).Value = 1;
            cmd.Parameters.Add("@RoleName", SqlDbType.NVarChar, 128).Value = request.RoleName.Trim();
            cmd.Parameters.Add("@RoleCode", SqlDbType.NVarChar, 64).Value = request.RoleCode.Trim().ToUpperInvariant();
            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = (object?)request.Description?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = request.IsActive;
            cmd.Parameters.Add("@SortOrder", SqlDbType.Int).Value = request.SortOrder;
            cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 64).Value = ipAddress;
            cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 128).Value = createdBy;
            cmd.Parameters.Add("@PermissionsJson", SqlDbType.NVarChar, -1).Value = (object?)permissionsJson ?? DBNull.Value;

            conn.Open();
            var newId = cmd.ExecuteScalar();
            return Convert.ToInt64(newId);
        }

        public bool UpdateRole(long roleId, UpdateRoleRequest request, string ipAddress, string updatedBy)
        {
            var permissionsJson = request.Permissions != null
                ? JsonSerializer.Serialize(request.Permissions, JsonOptions)
                : null;

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Role_Update", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@RoleId", SqlDbType.BigInt).Value = roleId;
            cmd.Parameters.Add("@RoleName", SqlDbType.NVarChar, 128).Value = request.RoleName.Trim();
            cmd.Parameters.Add("@RoleCode", SqlDbType.NVarChar, 64).Value = request.RoleCode.Trim().ToUpperInvariant();
            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = (object?)request.Description?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = request.IsActive;
            cmd.Parameters.Add("@SortOrder", SqlDbType.Int).Value = request.SortOrder;
            cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 64).Value = ipAddress;
            cmd.Parameters.Add("@UpdatedBy", SqlDbType.NVarChar, 128).Value = updatedBy;
            cmd.Parameters.Add("@PermissionsJson", SqlDbType.NVarChar, -1).Value = (object?)permissionsJson ?? DBNull.Value;

            conn.Open();
            var result = cmd.ExecuteScalar();
            return result != null && Convert.ToInt32(result) > 0;
        }

        public bool DeleteRole(long roleId, string deletedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Role_Delete", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@RoleId", SqlDbType.BigInt).Value = roleId;
            cmd.Parameters.Add("@DeletedBy", SqlDbType.NVarChar, 128).Value = deletedBy;

            conn.Open();
            var result = cmd.ExecuteScalar();
            return result != null && Convert.ToInt32(result) > 0;
        }
    }
}
