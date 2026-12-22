using System;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.DAL.Repositories.FitGraph
{
    public interface ICustomerAuthDal
    {
        CustomerRecord? GetCustomerByEmail(long companyId, string email);
        CustomerRecord? GetCustomerById(long customerId);
        long CreateCustomer(long companyId, int? siteId, CustomerRegisterRequest request, string passwordHash, string? ipAddress);
        void UpdateLoginSuccess(long customerId, string? ipAddress);
        void RecordFailedLogin(long customerId, int maxAttempts, int lockoutMinutes);
        void InsertLoginHistory(long? customerId, string? emailAttempted, string eventType, string? ipAddress, string? userAgent, bool isSuccessful, string? failureReason);
        void SaveRefreshToken(long customerId, string token, DateTime expiryUtc, string? ipAddress, string? userAgent);
        CustomerRefreshTokenRecord? GetRefreshToken(string token);
        void RevokeRefreshToken(string token, string? replacedByToken);
    }
}
