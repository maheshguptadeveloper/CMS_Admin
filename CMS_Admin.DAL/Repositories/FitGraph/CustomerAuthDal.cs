using System;
using System.Data;
using Microsoft.Data.SqlClient;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.DAL.Repositories.FitGraph
{
    public class CustomerAuthDal : ICustomerAuthDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public CustomerAuthDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public CustomerRecord? GetCustomerByEmail(long companyId, string email)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Customer_GetByEmail", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@CompanyId", SqlDbType.BigInt).Value = companyId;
            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 180).Value = email.Trim().ToLowerInvariant();

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return MapCustomer(reader);
        }

        public CustomerRecord? GetCustomerById(long customerId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Customer_GetById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return MapCustomer(reader);
        }

        public long CreateCustomer(long companyId, int? siteId, CustomerRegisterRequest request, string passwordHash, string? ipAddress)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Customer_Create", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@CompanyId", SqlDbType.BigInt).Value = companyId;
            cmd.Parameters.Add("@SiteId", SqlDbType.Int).Value = (object?)siteId ?? DBNull.Value;
            cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value = request.FullName.Trim();
            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 180).Value = request.Email.Trim().ToLowerInvariant();
            cmd.Parameters.Add("@MobileNumber", SqlDbType.NVarChar, 25).Value = (object?)request.MobileNumber?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 500).Value = passwordHash;
            cmd.Parameters.Add("@AcceptedTerms", SqlDbType.Bit).Value = request.AcceptTerms;
            cmd.Parameters.Add("@MarketingConsent", SqlDbType.Bit).Value = request.MarketingConsent;
            cmd.Parameters.Add("@IpAddress", SqlDbType.NVarChar, 64).Value = (object?)ipAddress ?? DBNull.Value;

            conn.Open();
            var result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToInt64(result) : -1;
        }

        public void UpdateLoginSuccess(long customerId, string? ipAddress)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Customer_UpdateLoginSuccess", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;
            cmd.Parameters.Add("@IpAddress", SqlDbType.NVarChar, 64).Value = (object?)ipAddress ?? DBNull.Value;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void RecordFailedLogin(long customerId, int maxAttempts, int lockoutMinutes)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Customer_RecordFailedLogin", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;
            cmd.Parameters.Add("@MaxAttempts", SqlDbType.Int).Value = maxAttempts;
            cmd.Parameters.Add("@LockoutMinutes", SqlDbType.Int).Value = lockoutMinutes;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void InsertLoginHistory(long? customerId, string? emailAttempted, string eventType, string? ipAddress, string? userAgent, bool isSuccessful, string? failureReason)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Customer_InsertLoginHistory", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = (object?)customerId ?? DBNull.Value;
            cmd.Parameters.Add("@EmailAttempted", SqlDbType.NVarChar, 180).Value = (object?)emailAttempted ?? DBNull.Value;
            cmd.Parameters.Add("@EventType", SqlDbType.NVarChar, 30).Value = eventType;
            cmd.Parameters.Add("@IpAddress", SqlDbType.NVarChar, 64).Value = (object?)ipAddress ?? DBNull.Value;
            cmd.Parameters.Add("@UserAgent", SqlDbType.NVarChar, 500).Value = (object?)userAgent ?? DBNull.Value;
            cmd.Parameters.Add("@IsSuccessful", SqlDbType.Bit).Value = isSuccessful;
            cmd.Parameters.Add("@FailureReason", SqlDbType.NVarChar, 250).Value = (object?)failureReason ?? DBNull.Value;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void SaveRefreshToken(long customerId, string token, DateTime expiryUtc, string? ipAddress, string? userAgent)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Customer_SaveRefreshToken", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@CustomerId", SqlDbType.BigInt).Value = customerId;
            cmd.Parameters.Add("@Token", SqlDbType.NVarChar, 500).Value = token;
            cmd.Parameters.Add("@TokenExpiryDateUtc", SqlDbType.DateTime2).Value = expiryUtc;
            cmd.Parameters.Add("@IpAddress", SqlDbType.NVarChar, 64).Value = (object?)ipAddress ?? DBNull.Value;
            cmd.Parameters.Add("@UserAgent", SqlDbType.NVarChar, 500).Value = (object?)userAgent ?? DBNull.Value;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public CustomerRefreshTokenRecord? GetRefreshToken(string token)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Customer_GetRefreshToken", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Token", SqlDbType.NVarChar, 500).Value = token;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new CustomerRefreshTokenRecord
            {
                CustomerRefreshTokenId = reader.GetInt64(reader.GetOrdinal("CustomerRefreshTokenId")),
                CustomerId = reader.GetInt64(reader.GetOrdinal("CustomerId")),
                Token = reader.GetString(reader.GetOrdinal("Token")),
                TokenExpiryDateUtc = reader.GetDateTime(reader.GetOrdinal("TokenExpiryDateUtc")),
                IsRevoked = reader.GetBoolean(reader.GetOrdinal("IsRevoked")),
                RevokedAtUtc = reader.IsDBNull(reader.GetOrdinal("RevokedAtUtc")) ? null : reader.GetDateTime(reader.GetOrdinal("RevokedAtUtc")),
                ReplacedByToken = reader.IsDBNull(reader.GetOrdinal("ReplacedByToken")) ? null : reader.GetString(reader.GetOrdinal("ReplacedByToken")),
                IpAddress = reader.IsDBNull(reader.GetOrdinal("IpAddress")) ? null : reader.GetString(reader.GetOrdinal("IpAddress")),
                UserAgent = reader.IsDBNull(reader.GetOrdinal("UserAgent")) ? null : reader.GetString(reader.GetOrdinal("UserAgent")),
                CreatedAtUtc = reader.GetDateTime(reader.GetOrdinal("CreatedAtUtc"))
            };
        }

        public void RevokeRefreshToken(string token, string? replacedByToken)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("fit.use_Customer_RevokeRefreshToken", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Token", SqlDbType.NVarChar, 500).Value = token;
            cmd.Parameters.Add("@ReplacedByToken", SqlDbType.NVarChar, 500).Value = (object?)replacedByToken ?? DBNull.Value;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        private static CustomerRecord MapCustomer(SqlDataReader reader)
        {
            return new CustomerRecord
            {
                CustomerId = reader.GetInt64(reader.GetOrdinal("CustomerId")),
                CustomerGuid = reader.GetGuid(reader.GetOrdinal("CustomerGuid")),
                CompanyId = reader.GetInt64(reader.GetOrdinal("CompanyId")),
                SiteId = reader.IsDBNull(reader.GetOrdinal("SiteId")) ? null : reader.GetInt32(reader.GetOrdinal("SiteId")),
                FullName = reader.GetString(reader.GetOrdinal("FullName")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                MobileNumber = reader.IsDBNull(reader.GetOrdinal("MobileNumber")) ? null : reader.GetString(reader.GetOrdinal("MobileNumber")),
                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                ProfileImageUrl = reader.IsDBNull(reader.GetOrdinal("ProfileImageUrl")) ? null : reader.GetString(reader.GetOrdinal("ProfileImageUrl")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                IsEmailVerified = reader.GetBoolean(reader.GetOrdinal("IsEmailVerified")),
                IsLocked = reader.GetBoolean(reader.GetOrdinal("IsLocked")),
                FailedLoginAttempts = reader.GetInt32(reader.GetOrdinal("FailedLoginAttempts")),
                LockoutUntilUtc = reader.IsDBNull(reader.GetOrdinal("LockoutUntilUtc")) ? null : reader.GetDateTime(reader.GetOrdinal("LockoutUntilUtc")),
                LastLoginAtUtc = reader.IsDBNull(reader.GetOrdinal("LastLoginAtUtc")) ? null : reader.GetDateTime(reader.GetOrdinal("LastLoginAtUtc")),
                LastLoginIp = reader.IsDBNull(reader.GetOrdinal("LastLoginIp")) ? null : reader.GetString(reader.GetOrdinal("LastLoginIp")),
                AcceptedTermsAtUtc = reader.IsDBNull(reader.GetOrdinal("AcceptedTermsAtUtc")) ? null : reader.GetDateTime(reader.GetOrdinal("AcceptedTermsAtUtc")),
                MarketingConsent = reader.GetBoolean(reader.GetOrdinal("MarketingConsent")),
                CreatedAtUtc = reader.GetDateTime(reader.GetOrdinal("CreatedAtUtc")),
                UpdatedAtUtc = reader.IsDBNull(reader.GetOrdinal("UpdatedAtUtc")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdatedAtUtc"))
            };
        }
    }
}
