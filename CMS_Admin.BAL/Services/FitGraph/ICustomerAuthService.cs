using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.BAL.Services.FitGraph
{
    public interface ICustomerAuthService
    {
        CustomerAuthResponse Register(CustomerRegisterRequest request, long companyId, int? siteId, string? ipAddress, string? userAgent);
        CustomerAuthResponse Login(CustomerLoginRequest request, long companyId, string? ipAddress, string? userAgent);
        CustomerAuthResponse RefreshToken(string refreshToken, string? ipAddress, string? userAgent);
        bool RevokeToken(string refreshToken);
        CustomerProfileDto? GetProfile(long customerId);
    }
}
