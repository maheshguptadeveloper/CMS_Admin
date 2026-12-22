using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.DAL.Repositories.FitGraph;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.BAL.Services.FitGraph
{
    public class CustomerAuthService : ICustomerAuthService
    {
        private readonly ICustomerAuthDal _customerDal;
        private readonly IConfiguration _config;
        private readonly IFileLoggerService _logger;

        private const int MaxFailedAttempts = 5;
        private const int LockoutMinutes = 15;

        public CustomerAuthService(ICustomerAuthDal customerDal, IConfiguration config, IFileLoggerService logger)
        {
            _customerDal = customerDal;
            _config = config;
            _logger = logger;
        }

        public CustomerAuthResponse Register(CustomerRegisterRequest request, long companyId, int? siteId, string? ipAddress, string? userAgent)
        {
            var cleanEmail = request.Email.Trim().ToLowerInvariant();
            if (!request.AcceptTerms)
            {
                return new CustomerAuthResponse
                {
                    Success = false,
                    Message = "Please accept the terms and privacy policy to register."
                };
            }

            var passwordHash = PasswordSecurity.HashPassword(request.Password);
            var customerId = _customerDal.CreateCustomer(companyId, siteId, request, passwordHash, ipAddress);

            if (customerId <= 0)
            {
                _customerDal.InsertLoginHistory(null, cleanEmail, "REGISTER", ipAddress, userAgent, false, "Email already registered");
                return new CustomerAuthResponse
                {
                    Success = false,
                    Message = "An account with this email address already exists."
                };
            }

            var customer = _customerDal.GetCustomerById(customerId);
            if (customer == null)
            {
                return new CustomerAuthResponse
                {
                    Success = false,
                    Message = "Account created, but profile could not be loaded. Please sign in."
                };
            }

            _customerDal.UpdateLoginSuccess(customer.CustomerId, ipAddress);
            _customerDal.InsertLoginHistory(customer.CustomerId, cleanEmail, "REGISTER", ipAddress, userAgent, true, "Success");

            _logger.LogInformation($"FitGraph customer registered: {cleanEmail} (CustomerId: {customer.CustomerId})", nameof(CustomerAuthService));
            return BuildAuthSuccessResponse(customer, "Registration successful.", ipAddress, userAgent);
        }

        public CustomerAuthResponse Login(CustomerLoginRequest request, long companyId, string? ipAddress, string? userAgent)
        {
            var cleanEmail = request.Email.Trim().ToLowerInvariant();
            var customer = _customerDal.GetCustomerByEmail(companyId, cleanEmail);

            if (customer == null)
            {
                _customerDal.InsertLoginHistory(null, cleanEmail, "LOGIN", ipAddress, userAgent, false, "Email not found");
                return new CustomerAuthResponse
                {
                    Success = false,
                    Message = "Invalid email or password."
                };
            }

            if (!customer.IsActive)
            {
                _customerDal.InsertLoginHistory(customer.CustomerId, cleanEmail, "LOGIN", ipAddress, userAgent, false, "Account inactive");
                return new CustomerAuthResponse
                {
                    Success = false,
                    Message = "Your account has been deactivated. Please contact support."
                };
            }

            if (customer.IsLocked && customer.LockoutUntilUtc.HasValue && customer.LockoutUntilUtc.Value > DateTime.UtcNow)
            {
                var remainingMins = (int)Math.Ceiling((customer.LockoutUntilUtc.Value - DateTime.UtcNow).TotalMinutes);
                _customerDal.InsertLoginHistory(customer.CustomerId, cleanEmail, "LOGIN", ipAddress, userAgent, false, "Account locked");
                return new CustomerAuthResponse
                {
                    Success = false,
                    Message = $"Account is temporarily locked due to multiple failed attempts. Try again in {remainingMins} minute(s)."
                };
            }

            if (!PasswordSecurity.VerifyPassword(request.Password, customer.PasswordHash))
            {
                _customerDal.RecordFailedLogin(customer.CustomerId, MaxFailedAttempts, LockoutMinutes);
                _customerDal.InsertLoginHistory(customer.CustomerId, cleanEmail, "LOGIN", ipAddress, userAgent, false, "Incorrect password");
                return new CustomerAuthResponse
                {
                    Success = false,
                    Message = "Invalid email or password."
                };
            }

            _customerDal.UpdateLoginSuccess(customer.CustomerId, ipAddress);
            _customerDal.InsertLoginHistory(customer.CustomerId, cleanEmail, "LOGIN", ipAddress, userAgent, true, "Success");
            customer.LastLoginAtUtc = DateTime.UtcNow;

            _logger.LogInformation($"FitGraph customer logged in: {cleanEmail} (CustomerId: {customer.CustomerId})", nameof(CustomerAuthService));
            return BuildAuthSuccessResponse(customer, "Login successful.", ipAddress, userAgent);
        }

        public CustomerAuthResponse RefreshToken(string refreshToken, string? ipAddress, string? userAgent)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return new CustomerAuthResponse { Success = false, Message = "Refresh token is required." };
            }

            var existing = _customerDal.GetRefreshToken(refreshToken);
            if (existing == null || existing.IsRevoked || existing.TokenExpiryDateUtc <= DateTime.UtcNow)
            {
                return new CustomerAuthResponse { Success = false, Message = "Invalid or expired session. Please sign in again." };
            }

            var customer = _customerDal.GetCustomerById(existing.CustomerId);
            if (customer == null || !customer.IsActive)
            {
                return new CustomerAuthResponse { Success = false, Message = "Customer account is unavailable." };
            }

            var newRefreshToken = GenerateRefreshTokenString();
            _customerDal.RevokeRefreshToken(refreshToken, newRefreshToken);

            var refreshDays = _config.GetValue<int>("JwtSettings:RefreshTokenExpirationDays", 7);
            _customerDal.SaveRefreshToken(customer.CustomerId, newRefreshToken, DateTime.UtcNow.AddDays(refreshDays), ipAddress, userAgent);

            var accessToken = GenerateJwtToken(customer, out var expiresAt);
            return new CustomerAuthResponse
            {
                Success = true,
                Message = "Session refreshed.",
                AccessToken = accessToken,
                RefreshToken = newRefreshToken,
                TokenExpiresAt = expiresAt,
                Customer = MapProfile(customer)
            };
        }

        public bool RevokeToken(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken)) return false;
            _customerDal.RevokeRefreshToken(refreshToken, null);
            return true;
        }

        public CustomerProfileDto? GetProfile(long customerId)
        {
            var customer = _customerDal.GetCustomerById(customerId);
            return customer == null ? null : MapProfile(customer);
        }

        private CustomerAuthResponse BuildAuthSuccessResponse(CustomerRecord customer, string message, string? ipAddress, string? userAgent)
        {
            var accessToken = GenerateJwtToken(customer, out var expiresAt);
            var refreshToken = GenerateRefreshTokenString();
            var refreshDays = _config.GetValue<int>("JwtSettings:RefreshTokenExpirationDays", 7);

            _customerDal.SaveRefreshToken(customer.CustomerId, refreshToken, DateTime.UtcNow.AddDays(refreshDays), ipAddress, userAgent);

            return new CustomerAuthResponse
            {
                Success = true,
                Message = message,
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                TokenExpiresAt = expiresAt,
                Customer = MapProfile(customer)
            };
        }

        private string GenerateJwtToken(CustomerRecord customer, out DateTime expiresAt)
        {
            var jwtSecret = _config["JwtSettings:Secret"] ?? "DefaultFallbackSecretKeyWithSufficientLength_1234567890";
            var jwtIssuer = _config["JwtSettings:Issuer"] ?? "AnandNagarCityPortal";
            var jwtAudience = _config["JwtSettings:Audience"] ?? "AnandNagarCityAngularApp";
            var expiryMinutes = _config.GetValue<int>("JwtSettings:AccessTokenExpirationMinutes", 120);

            expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, customer.CustomerId.ToString()),
                new Claim(ClaimTypes.Name, customer.FullName),
                new Claim(ClaimTypes.Email, customer.Email),
                new Claim(ClaimTypes.Role, "Customer"),
                new Claim("UserType", "Customer"),
                new Claim("CustomerGuid", customer.CustomerGuid.ToString()),
                new Claim("CompanyId", customer.CompanyId.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string GenerateRefreshTokenString()
        {
            var bytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToBase64String(bytes);
        }

        private static CustomerProfileDto MapProfile(CustomerRecord customer)
        {
            return new CustomerProfileDto
            {
                CustomerId = customer.CustomerId,
                CustomerGuid = customer.CustomerGuid,
                CompanyId = customer.CompanyId,
                SiteId = customer.SiteId,
                FullName = customer.FullName,
                Email = customer.Email,
                MobileNumber = customer.MobileNumber,
                ProfileImageUrl = customer.ProfileImageUrl,
                IsEmailVerified = customer.IsEmailVerified,
                MarketingConsent = customer.MarketingConsent,
                LastLoginAtUtc = customer.LastLoginAtUtc,
                CreatedAtUtc = customer.CreatedAtUtc
            };
        }
    }
}
