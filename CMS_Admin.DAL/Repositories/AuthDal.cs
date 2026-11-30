using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public interface IAuthDal
    {
        User? GetUserByUserName(string userName);
        User? GetUserById(long userId);
        void UpdateLoginSuccess(long userId);
        void RecordFailedLogin(long userId, int maxFailedAttempts, int lockoutMinutes);
        void InsertLoginHistory(long? userId, string ipAddress, string? userAgent, bool isSuccessful, string? failureReason);
        void SaveRefreshToken(RefreshToken token);
        RefreshToken? GetRefreshToken(string token);
        void RevokeRefreshToken(string token, string? replacedByToken);
        List<ModuleItem> GetUserModulePermissions(long roleId);
        long CreateUser(User user);
        bool IsAnyUserExists();
        long EnrollFaceBiometric(long userId, string biometricType, string biometricDataJson, string? snapshotData, string? deviceIdentifier, string? enrolledBy);
        UserBiometricRecord? GetFaceBiometricByUserName(string userName);
        UserBiometricRecord? GetFaceBiometricByUserId(long userId);
        List<UserBiometricRecord> GetAllActiveFaceBiometrics();
        void DeleteFaceBiometric(long userId);
        void UpdateBiometricLastAuthenticated(long biometricId);
        void LogBiometricAttempt(long? userId, string userName, string attemptType, bool isSuccess, double? distanceScore, double matchThreshold, bool livenessVerified, string? failureReason, string? clientIp, string? deviceIdentifier);
        List<BiometricAuditLogDto> GetBiometricAuditLogs(int topCount, string? userName);
    }

    public class AuthDal : IAuthDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public AuthDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public bool IsAnyUserExists()
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Auth_IsAnyUserExists", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            conn.Open();
            var res = cmd.ExecuteScalar();
            return res != null;
        }

        public User? GetUserByUserName(string userName)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Auth_GetUserByUserName", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 150).Value = userName;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return MapUser(reader);
        }

        public User? GetUserById(long userId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Auth_GetUserById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserId", SqlDbType.BigInt).Value = userId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return MapUser(reader);
        }

        public void UpdateLoginSuccess(long userId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Auth_UpdateLoginSuccess", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserId", SqlDbType.BigInt).Value = userId;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void RecordFailedLogin(long userId, int maxFailedAttempts, int lockoutMinutes)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Auth_RecordFailedLogin", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserId", SqlDbType.BigInt).Value = userId;
            cmd.Parameters.Add("@MaxAttempts", SqlDbType.Int).Value = maxFailedAttempts;
            cmd.Parameters.Add("@LockoutMinutes", SqlDbType.Int).Value = lockoutMinutes;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void InsertLoginHistory(long? userId, string ipAddress, string? userAgent, bool isSuccessful, string? failureReason)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Auth_InsertLoginHistory", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserId", SqlDbType.BigInt).Value = (object?)userId ?? DBNull.Value;
            cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 64).Value = string.IsNullOrWhiteSpace(ipAddress) ? "127.0.0.1" : ipAddress;
            cmd.Parameters.Add("@UserAgent", SqlDbType.NVarChar, 500).Value = (object?)userAgent ?? DBNull.Value;
            cmd.Parameters.Add("@IsSuccessful", SqlDbType.Bit).Value = isSuccessful;
            cmd.Parameters.Add("@FailureReason", SqlDbType.NVarChar, 250).Value = (object?)failureReason ?? DBNull.Value;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void SaveRefreshToken(RefreshToken token)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Auth_SaveRefreshToken", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserId", SqlDbType.BigInt).Value = token.UserId;
            cmd.Parameters.Add("@Token", SqlDbType.NVarChar, 500).Value = token.Token;
            cmd.Parameters.Add("@TokenExpiryDate", SqlDbType.DateTime2).Value = token.TokenExpiryDate;
            cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 64).Value = token.IPAddress;
            cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 128).Value = token.CreatedBy;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public RefreshToken? GetRefreshToken(string token)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Auth_GetRefreshToken", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Token", SqlDbType.NVarChar, 500).Value = token;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new RefreshToken
            {
                RefreshTokenId = reader.GetInt64(reader.GetOrdinal("RefreshTokenId")),
                UserId = reader.GetInt64(reader.GetOrdinal("UserId")),
                Token = reader.GetString(reader.GetOrdinal("Token")),
                TokenExpiryDate = reader.GetDateTime(reader.GetOrdinal("TokenExpiryDate")),
                IsRevoked = reader.GetBoolean(reader.GetOrdinal("IsRevoked")),
                RevokedDate = reader.IsDBNull(reader.GetOrdinal("RevokedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("RevokedDate")),
                ReplacedByToken = reader.IsDBNull(reader.GetOrdinal("ReplacedByToken")) ? null : reader.GetString(reader.GetOrdinal("ReplacedByToken")),
                IPAddress = reader.GetString(reader.GetOrdinal("IPAddress")),
                Id = reader.GetString(reader.GetOrdinal("Id"))
            };
        }

        public void RevokeRefreshToken(string token, string? replacedByToken)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Auth_RevokeRefreshToken", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Token", SqlDbType.NVarChar, 500).Value = token;
            cmd.Parameters.Add("@ReplacedByToken", SqlDbType.NVarChar, 500).Value = (object?)replacedByToken ?? DBNull.Value;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public List<ModuleItem> GetUserModulePermissions(long roleId)
        {
            var modulesDict = new Dictionary<long, ModuleItem>();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Auth_GetUserModulePermissions", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@RoleId", SqlDbType.BigInt).Value = roleId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                long modId = reader.GetInt64(reader.GetOrdinal("ModuleId"));
                string permCode = reader.GetString(reader.GetOrdinal("PermissionCode"));

                if (!modulesDict.TryGetValue(modId, out var item))
                {
                    item = new ModuleItem
                    {
                        ModuleId = modId,
                        CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                        SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                        ParentModuleId = reader.IsDBNull(reader.GetOrdinal("ParentModuleId")) ? null : reader.GetInt64(reader.GetOrdinal("ParentModuleId")),
                        ModuleName = reader.GetString(reader.GetOrdinal("ModuleName")),
                        ModuleCode = reader.GetString(reader.GetOrdinal("ModuleCode")),
                        Route = reader.IsDBNull(reader.GetOrdinal("Route")) ? null : reader.GetString(reader.GetOrdinal("Route")),
                        Icon = reader.IsDBNull(reader.GetOrdinal("Icon")) ? null : reader.GetString(reader.GetOrdinal("Icon")),
                        SortOrder = reader.GetInt32(reader.GetOrdinal("SortOrder")),
                        IsMenu = reader.GetBoolean(reader.GetOrdinal("IsMenu")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                        Id = reader.GetString(reader.GetOrdinal("Id"))
                    };
                    modulesDict[modId] = item;
                }

                if (!item.Permissions.Contains(permCode))
                {
                    item.Permissions.Add(permCode);
                }
            }

            return new List<ModuleItem>(modulesDict.Values);
        }

        public long CreateUser(User user)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Auth_CreateUser", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@CompanyId", SqlDbType.BigInt).Value = user.CompanyId;
            cmd.Parameters.Add("@SiteId", SqlDbType.Int).Value = (object?)user.SiteId ?? DBNull.Value;
            cmd.Parameters.Add("@RoleId", SqlDbType.BigInt).Value = user.RoleId;
            cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 128).Value = user.UserName;
            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = user.Email;
            cmd.Parameters.Add("@MobileNumber", SqlDbType.NVarChar, 20).Value = (object?)user.MobileNumber ?? DBNull.Value;
            cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 500).Value = user.PasswordHash;
            cmd.Parameters.Add("@PasswordSalt", SqlDbType.NVarChar, 200).Value = (object?)user.PasswordSalt ?? DBNull.Value;
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = user.IsActive;
            cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 64).Value = user.IPAddress;
            cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 128).Value = user.CreatedBy;

            conn.Open();
            var newId = cmd.ExecuteScalar();
            return Convert.ToInt64(newId);
        }

        private static User MapUser(SqlDataReader reader)
        {
            return new User
            {
                UserId = reader.GetInt64(reader.GetOrdinal("UserId")),
                CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                RoleId = reader.GetInt64(reader.GetOrdinal("RoleId")),
                UserName = reader.GetString(reader.GetOrdinal("UserName")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                MobileNumber = reader.IsDBNull(reader.GetOrdinal("MobileNumber")) ? null : reader.GetString(reader.GetOrdinal("MobileNumber")),
                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                PasswordSalt = reader.IsDBNull(reader.GetOrdinal("PasswordSalt")) ? null : reader.GetString(reader.GetOrdinal("PasswordSalt")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                IsLocked = reader.GetBoolean(reader.GetOrdinal("IsLocked")),
                FailedLoginAttempts = reader.GetInt32(reader.GetOrdinal("FailedLoginAttempts")),
                LockoutUntil = reader.IsDBNull(reader.GetOrdinal("LockoutUntil")) ? null : reader.GetDateTime(reader.GetOrdinal("LockoutUntil")),
                LastLoginDate = reader.IsDBNull(reader.GetOrdinal("LastLoginDate")) ? null : reader.GetDateTime(reader.GetOrdinal("LastLoginDate")),
                PasswordChangedDate = reader.GetDateTime(reader.GetOrdinal("PasswordChangedDate")),
                MustChangePassword = reader.GetBoolean(reader.GetOrdinal("MustChangePassword")),
                Id = reader.GetString(reader.GetOrdinal("Id")),
                RoleName = reader.IsDBNull(reader.GetOrdinal("RoleName")) ? null : reader.GetString(reader.GetOrdinal("RoleName")),
                RoleCode = reader.IsDBNull(reader.GetOrdinal("RoleCode")) ? null : reader.GetString(reader.GetOrdinal("RoleCode")),
                CompanyName = reader.IsDBNull(reader.GetOrdinal("CompanyName")) ? null : reader.GetString(reader.GetOrdinal("CompanyName")),
                SiteName = reader.IsDBNull(reader.GetOrdinal("SiteName")) ? null : reader.GetString(reader.GetOrdinal("SiteName")),
                ProfileImage = GetOptionalString(reader, "ProfileImage")
            };
        }

        private static string? GetOptionalString(SqlDataReader reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                {
                    return reader.IsDBNull(i) ? null : reader.GetString(i);
                }
            }
            return null;
        }

        public long EnrollFaceBiometric(long userId, string biometricType, string biometricDataJson, string? snapshotData, string? deviceIdentifier, string? enrolledBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Auth_EnrollFaceBiometric", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserId", SqlDbType.BigInt).Value = userId;
            cmd.Parameters.Add("@BiometricType", SqlDbType.NVarChar, 50).Value = biometricType;
            cmd.Parameters.Add("@BiometricData", SqlDbType.NVarChar, -1).Value = biometricDataJson;
            cmd.Parameters.Add("@SnapshotData", SqlDbType.NVarChar, -1).Value = (object?)snapshotData ?? DBNull.Value;
            cmd.Parameters.Add("@DeviceIdentifier", SqlDbType.NVarChar, 250).Value = (object?)deviceIdentifier ?? DBNull.Value;
            cmd.Parameters.Add("@EnrolledBy", SqlDbType.NVarChar, 150).Value = (object?)enrolledBy ?? DBNull.Value;

            conn.Open();
            var res = cmd.ExecuteScalar();
            return res != null && res != DBNull.Value ? Convert.ToInt64(res) : 0;
        }

        public UserBiometricRecord? GetFaceBiometricByUserName(string userName)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Auth_GetFaceBiometricByUserName", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 150).Value = userName;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return MapBiometricRecord(reader);
        }

        public UserBiometricRecord? GetFaceBiometricByUserId(long userId)
        {
            var user = GetUserById(userId);
            if (user == null) return null;
            return GetFaceBiometricByUserName(user.UserName);
        }

        public List<UserBiometricRecord> GetAllActiveFaceBiometrics()
        {
            var list = new List<UserBiometricRecord>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Auth_GetAllActiveFaceBiometrics", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(MapBiometricRecord(reader));
            }
            return list;
        }

        public void DeleteFaceBiometric(long userId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Auth_DeleteFaceBiometric", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserId", SqlDbType.BigInt).Value = userId;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void UpdateBiometricLastAuthenticated(long biometricId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Auth_UpdateBiometricLastAuthenticated", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@BiometricId", SqlDbType.BigInt).Value = biometricId;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void LogBiometricAttempt(long? userId, string userName, string attemptType, bool isSuccess, double? distanceScore, double matchThreshold, bool livenessVerified, string? failureReason, string? clientIp, string? deviceIdentifier)
        {
            try
            {
                using var conn = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("use_Auth_LogBiometricAttempt", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@UserId", SqlDbType.BigInt).Value = (object?)userId ?? DBNull.Value;
                cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 150).Value = userName;
                cmd.Parameters.Add("@AttemptType", SqlDbType.NVarChar, 50).Value = attemptType;
                cmd.Parameters.Add("@IsSuccess", SqlDbType.Bit).Value = isSuccess;
                cmd.Parameters.Add("@DistanceScore", SqlDbType.Float).Value = (object?)distanceScore ?? DBNull.Value;
                cmd.Parameters.Add("@MatchThreshold", SqlDbType.Float).Value = matchThreshold;
                cmd.Parameters.Add("@LivenessVerified", SqlDbType.Bit).Value = livenessVerified;
                cmd.Parameters.Add("@FailureReason", SqlDbType.NVarChar, 250).Value = (object?)failureReason ?? DBNull.Value;
                cmd.Parameters.Add("@ClientIp", SqlDbType.NVarChar, 50).Value = (object?)clientIp ?? DBNull.Value;
                cmd.Parameters.Add("@DeviceIdentifier", SqlDbType.NVarChar, 250).Value = (object?)deviceIdentifier ?? DBNull.Value;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch
            {
                // Non-blocking for audit logging
            }
        }

        public List<BiometricAuditLogDto> GetBiometricAuditLogs(int topCount, string? userName)
        {
            var list = new List<BiometricAuditLogDto>();
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Auth_GetBiometricAuditLogs", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@TopCount", SqlDbType.Int).Value = topCount <= 0 ? 50 : topCount;
            cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 150).Value = (object?)userName ?? DBNull.Value;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new BiometricAuditLogDto
                {
                    AuditId = reader.GetInt64(reader.GetOrdinal("AuditId")),
                    UserId = reader.IsDBNull(reader.GetOrdinal("UserId")) ? null : reader.GetInt64(reader.GetOrdinal("UserId")),
                    UserName = reader.GetString(reader.GetOrdinal("UserName")),
                    Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                    AttemptType = reader.GetString(reader.GetOrdinal("AttemptType")),
                    IsSuccess = reader.GetBoolean(reader.GetOrdinal("IsSuccess")),
                    DistanceScore = reader.IsDBNull(reader.GetOrdinal("DistanceScore")) ? null : reader.GetDouble(reader.GetOrdinal("DistanceScore")),
                    MatchThreshold = reader.GetDouble(reader.GetOrdinal("MatchThreshold")),
                    LivenessVerified = reader.GetBoolean(reader.GetOrdinal("LivenessVerified")),
                    FailureReason = reader.IsDBNull(reader.GetOrdinal("FailureReason")) ? null : reader.GetString(reader.GetOrdinal("FailureReason")),
                    ClientIp = reader.IsDBNull(reader.GetOrdinal("ClientIp")) ? null : reader.GetString(reader.GetOrdinal("ClientIp")),
                    DeviceIdentifier = reader.IsDBNull(reader.GetOrdinal("DeviceIdentifier")) ? null : reader.GetString(reader.GetOrdinal("DeviceIdentifier")),
                    AttemptedAt = reader.GetDateTime(reader.GetOrdinal("AttemptedAt"))
                });
            }

            return list;
        }

        private static UserBiometricRecord MapBiometricRecord(SqlDataReader reader)
        {
            return new UserBiometricRecord
            {
                BiometricId = reader.GetInt64(reader.GetOrdinal("BiometricId")),
                UserId = reader.GetInt64(reader.GetOrdinal("UserId")),
                UserName = reader.GetString(reader.GetOrdinal("UserName")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                BiometricType = reader.GetString(reader.GetOrdinal("BiometricType")),
                BiometricDataJson = reader.GetString(reader.GetOrdinal("BiometricData")),
                SnapshotData = reader.IsDBNull(reader.GetOrdinal("SnapshotData")) ? null : reader.GetString(reader.GetOrdinal("SnapshotData")),
                DeviceIdentifier = reader.IsDBNull(reader.GetOrdinal("DeviceIdentifier")) ? null : reader.GetString(reader.GetOrdinal("DeviceIdentifier")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                DateEnrolled = reader.GetDateTime(reader.GetOrdinal("DateEnrolled")),
                LastAuthenticatedAt = reader.IsDBNull(reader.GetOrdinal("LastAuthenticatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("LastAuthenticatedAt"))
            };
        }
    }
}

