using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public class UserDal : IUserDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public UserDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<UserListItemDto> GetAllUsers(string? searchText, string? status, long? roleId)
        {
            var list = new List<UserListItemDto>();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_User_GetAll", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@SearchText", SqlDbType.NVarChar, 150).Value = (object?)searchText ?? DBNull.Value;
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = (object?)status ?? DBNull.Value;
            cmd.Parameters.Add("@RoleId", SqlDbType.BigInt).Value = (object?)roleId ?? DBNull.Value;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new UserListItemDto
                {
                    UserId = reader.GetInt64(reader.GetOrdinal("UserId")),
                    CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                    SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                    RoleId = reader.GetInt64(reader.GetOrdinal("RoleId")),
                    RoleName = reader.GetString(reader.GetOrdinal("RoleName")),
                    RoleCode = reader.GetString(reader.GetOrdinal("RoleCode")),
                    UserName = reader.GetString(reader.GetOrdinal("UserName")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    MobileNumber = reader.IsDBNull(reader.GetOrdinal("MobileNumber")) ? null : reader.GetString(reader.GetOrdinal("MobileNumber")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    IsLocked = reader.GetBoolean(reader.GetOrdinal("IsLocked")),
                    LastLoginDate = reader.IsDBNull(reader.GetOrdinal("LastLoginDate")) ? null : reader.GetDateTime(reader.GetOrdinal("LastLoginDate")),
                    ProfileImage = reader.IsDBNull(reader.GetOrdinal("ProfileImage")) ? null : reader.GetString(reader.GetOrdinal("ProfileImage")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                    Id = reader.GetString(reader.GetOrdinal("Id")),
                    IsFaceEnrolled = !reader.IsDBNull(reader.GetOrdinal("IsFaceEnrolled")) && reader.GetBoolean(reader.GetOrdinal("IsFaceEnrolled")),
                    FaceEnrolledAt = reader.IsDBNull(reader.GetOrdinal("FaceEnrolledAt")) ? null : reader.GetDateTime(reader.GetOrdinal("FaceEnrolledAt"))
                });
            }

            return list;
        }

        public UserDetailDto? GetUserById(long userId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_User_GetById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserId", SqlDbType.BigInt).Value = userId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new UserDetailDto
            {
                UserId = reader.GetInt64(reader.GetOrdinal("UserId")),
                CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                RoleId = reader.GetInt64(reader.GetOrdinal("RoleId")),
                RoleName = reader.GetString(reader.GetOrdinal("RoleName")),
                RoleCode = reader.GetString(reader.GetOrdinal("RoleCode")),
                UserName = reader.GetString(reader.GetOrdinal("UserName")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                MobileNumber = reader.IsDBNull(reader.GetOrdinal("MobileNumber")) ? null : reader.GetString(reader.GetOrdinal("MobileNumber")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                IsLocked = reader.GetBoolean(reader.GetOrdinal("IsLocked")),
                LastLoginDate = reader.IsDBNull(reader.GetOrdinal("LastLoginDate")) ? null : reader.GetDateTime(reader.GetOrdinal("LastLoginDate")),
                ProfileImage = reader.IsDBNull(reader.GetOrdinal("ProfileImage")) ? null : reader.GetString(reader.GetOrdinal("ProfileImage")),
                DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
                Id = reader.GetString(reader.GetOrdinal("Id"))
            };
        }

        public long CreateUser(CreateUserRequest request, string passwordHash, string passwordSalt, string ipAddress, string createdBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_User_Create", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@CompanyId", SqlDbType.BigInt).Value = 1;
            cmd.Parameters.Add("@SiteId", SqlDbType.Int).Value = 1;
            cmd.Parameters.Add("@RoleId", SqlDbType.BigInt).Value = request.RoleId;
            cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 128).Value = request.UserName.Trim();
            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = request.Email.Trim();
            cmd.Parameters.Add("@MobileNumber", SqlDbType.NVarChar, 20).Value = (object?)request.MobileNumber?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 500).Value = passwordHash;
            cmd.Parameters.Add("@PasswordSalt", SqlDbType.NVarChar, 200).Value = (object?)passwordSalt ?? DBNull.Value;
            cmd.Parameters.Add("@ProfileImage", SqlDbType.NVarChar, 500).Value = (object?)request.ProfileImage?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = request.IsActive;
            cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 64).Value = ipAddress;
            cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 128).Value = createdBy;

            conn.Open();
            var newId = cmd.ExecuteScalar();
            return Convert.ToInt64(newId);
        }

        public bool UpdateUser(long userId, UpdateUserRequest request, string? passwordHash, string? passwordSalt, string ipAddress, string updatedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_User_Update", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserId", SqlDbType.BigInt).Value = userId;
            cmd.Parameters.Add("@RoleId", SqlDbType.BigInt).Value = request.RoleId;
            cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 128).Value = request.UserName.Trim();
            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = request.Email.Trim();
            cmd.Parameters.Add("@MobileNumber", SqlDbType.NVarChar, 20).Value = (object?)request.MobileNumber?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 500).Value = (object?)passwordHash ?? DBNull.Value;
            cmd.Parameters.Add("@PasswordSalt", SqlDbType.NVarChar, 200).Value = (object?)passwordSalt ?? DBNull.Value;
            cmd.Parameters.Add("@ProfileImage", SqlDbType.NVarChar, 500).Value = (object?)request.ProfileImage?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = request.IsActive;
            cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 64).Value = ipAddress;
            cmd.Parameters.Add("@UpdatedBy", SqlDbType.NVarChar, 128).Value = updatedBy;

            conn.Open();
            var result = cmd.ExecuteScalar();
            return result != null && Convert.ToInt32(result) > 0;
        }

        public bool DeleteUser(long userId, string deletedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_User_Delete", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserId", SqlDbType.BigInt).Value = userId;
            cmd.Parameters.Add("@DeletedBy", SqlDbType.NVarChar, 128).Value = deletedBy;

            conn.Open();
            var result = cmd.ExecuteScalar();
            return result != null && Convert.ToInt32(result) > 0;
        }

        public List<RoleDropdownItem> GetRoles()
        {
            var list = new List<RoleDropdownItem>();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Role_GetAll", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new RoleDropdownItem
                {
                    RoleId = reader.GetInt64(reader.GetOrdinal("RoleId")),
                    RoleName = reader.GetString(reader.GetOrdinal("RoleName")),
                    RoleCode = reader.GetString(reader.GetOrdinal("RoleCode")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                });
            }

            return list;
        }
    }
}
