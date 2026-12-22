using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.DAL.Repositories;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public interface IAuthService
    {
        AuthResponse Login(LoginRequest request, string ipAddress, string? userAgent);
        AuthResponse RefreshToken(string refreshToken, string ipAddress, string? userAgent);
        bool RevokeToken(string refreshToken, string ipAddress);
        List<ModuleItem> GetUserNavigationMenu(long roleId);
        List<ModuleItem> GetUserNavigationMenuByUserId(long userId);
        void InitializeDefaultAdminIfEmpty();
        ApiResponse<string> EnrollFace(EnrollFaceRequest request, string currentUserName);
        AuthResponse FaceLogin(FaceLoginRequest request, string ipAddress, string? userAgent);
        ApiResponse<BiometricStatusResponse> GetBiometricStatus(string userName);
        ApiResponse<string> DeleteFaceBiometric(string userName);
        ApiResponse<List<BiometricAuditLogDto>> GetBiometricAuditLogs(int topCount, string? userName);
    }

    public class AuthService : IAuthService
    {
        private readonly IAuthDal _authDal;
        private readonly IConfiguration _config;
        private readonly IFileLoggerService _logger;

        private const int MaxFailedAttempts = 5;
        private const int LockoutMinutes = 15;

        public AuthService(IAuthDal authDal, IConfiguration config, IFileLoggerService logger)
        {
            _authDal = authDal;
            _config = config;
            _logger = logger;
        }

        public AuthResponse Login(LoginRequest request, string ipAddress, string? userAgent)
        {
            try
            {
                _logger.LogInformation($"Login attempt started for user '{request.UserName}' from IP '{ipAddress}'", nameof(AuthService));

                if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
                {
                    _authDal.InsertLoginHistory(null, ipAddress, userAgent, false, "Username or password empty");
                    return new AuthResponse { Success = false, Message = "Username and password are required." };
                }

                var user = _authDal.GetUserByUserName(request.UserName);
                if (user == null)
                {
                    _logger.LogWarning($"User not found: '{request.UserName}'", nameof(AuthService));
                    _authDal.InsertLoginHistory(null, ipAddress, userAgent, false, "Invalid username");
                    return new AuthResponse { Success = false, Message = "Username does not exist. Please check your username or email." };
                }

                // Check active status
                if (!user.IsActive)
                {
                    _logger.LogWarning($"Inactive user tried to login: '{request.UserName}'", nameof(AuthService));
                    _authDal.InsertLoginHistory(user.UserId, ipAddress, userAgent, false, "Account is disabled");
                    return new AuthResponse { Success = false, Message = "Your account has been deactivated. Please contact administrator." };
                }

                // Check lockout status
                if (user.IsLocked && user.LockoutUntil.HasValue && user.LockoutUntil.Value > DateTime.Now)
                {
                    var remainingMins = (int)Math.Ceiling((user.LockoutUntil.Value - DateTime.Now).TotalMinutes);
                    _logger.LogWarning($"Locked account login attempt: '{request.UserName}'. Locked for {remainingMins} min.", nameof(AuthService));
                    _authDal.InsertLoginHistory(user.UserId, ipAddress, userAgent, false, "Account is temporarily locked");
                    return new AuthResponse { Success = false, Message = $"Account is temporarily locked due to multiple failed attempts. Try again in {remainingMins} minute(s)." };
                }

                // Verify password
                bool isPasswordValid = PasswordSecurity.VerifyPassword(request.Password, user.PasswordHash);
                if (!isPasswordValid)
                {
                    _logger.LogWarning($"Password mismatch for user '{request.UserName}'", nameof(AuthService));
                    _authDal.RecordFailedLogin(user.UserId, MaxFailedAttempts, LockoutMinutes);
                    _authDal.InsertLoginHistory(user.UserId, ipAddress, userAgent, false, "Password incorrect");
                    return new AuthResponse { Success = false, Message = "Incorrect password. Please verify and try again." };
                }

                // Successful login
                _authDal.UpdateLoginSuccess(user.UserId);
                _authDal.InsertLoginHistory(user.UserId, ipAddress, userAgent, true, "Success");

                // Generate tokens
                var accessToken = GenerateJwtToken(user, out var expiresAt);
                var refreshToken = GenerateRefreshTokenString();

                var refreshTokenExpiryDays = _config.GetValue<int>("JwtSettings:RefreshTokenExpirationDays", 7);
                _authDal.SaveRefreshToken(new RefreshToken
                {
                    UserId = user.UserId,
                    Token = refreshToken,
                    TokenExpiryDate = DateTime.Now.AddDays(refreshTokenExpiryDays),
                    IPAddress = ipAddress,
                    CreatedBy = user.UserName
                });

                // Get dynamic menu tree
                var menuTree = GetUserNavigationMenu(user.RoleId);

                _logger.LogInformation($"Login successful for user '{user.UserName}' (UserId: {user.UserId})", nameof(AuthService));

                return new AuthResponse
                {
                    Success = true,
                    Message = "Login successful.",
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    TokenExpiresAt = expiresAt,
                    User = new UserProfileDto
                    {
                        UserId = user.UserId,
                        Id = user.Id,
                        UserName = user.UserName,
                        Email = user.Email,
                        MobileNumber = user.MobileNumber,
                        RoleId = user.RoleId,
                        RoleName = user.RoleName ?? "",
                        RoleCode = user.RoleCode ?? "",
                        CompanyId = user.CompanyId,
                        SiteId = user.SiteId,
                        ProfileImage = user.ProfileImage
                    },
                    Modules = menuTree
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected exception in Login for user '{request.UserName}'", ex, nameof(AuthService));
                throw;
            }
        }

        public AuthResponse RefreshToken(string refreshToken, string ipAddress, string? userAgent)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(refreshToken))
                {
                    return new AuthResponse { Success = false, Message = "Refresh token is required." };
                }

                var existingToken = _authDal.GetRefreshToken(refreshToken);
                if (existingToken == null || existingToken.IsRevoked || existingToken.TokenExpiryDate <= DateTime.Now)
                {
                    _logger.LogWarning($"Invalid or expired refresh token attempted from IP {ipAddress}", nameof(AuthService));
                    return new AuthResponse { Success = false, Message = "Invalid or expired refresh token." };
                }

                var user = _authDal.GetUserById(existingToken.UserId);
                if (user == null || !user.IsActive)
                {
                    return new AuthResponse { Success = false, Message = "User is no longer active." };
                }

                // Token rotation: Revoke old, issue new
                var newRefreshToken = GenerateRefreshTokenString();
                _authDal.RevokeRefreshToken(refreshToken, newRefreshToken);

                var refreshTokenExpiryDays = _config.GetValue<int>("JwtSettings:RefreshTokenExpirationDays", 7);
                _authDal.SaveRefreshToken(new RefreshToken
                {
                    UserId = user.UserId,
                    Token = newRefreshToken,
                    TokenExpiryDate = DateTime.Now.AddDays(refreshTokenExpiryDays),
                    IPAddress = ipAddress,
                    CreatedBy = user.UserName
                });

                var newAccessToken = GenerateJwtToken(user, out var expiresAt);
                _logger.LogInformation($"Refresh token successfully rotated for UserId {user.UserId}", nameof(AuthService));

                return new AuthResponse
                {
                    Success = true,
                    Message = "Token refreshed successfully.",
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshToken,
                    TokenExpiresAt = expiresAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError("Unexpected exception in RefreshToken", ex, nameof(AuthService));
                throw;
            }
        }

        public bool RevokeToken(string refreshToken, string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(refreshToken)) return false;
            _authDal.RevokeRefreshToken(refreshToken, null);
            _logger.LogInformation($"Token revoked explicitly from IP {ipAddress}", nameof(AuthService));
            return true;
        }

        public List<ModuleItem> GetUserNavigationMenu(long roleId)
        {
            var flatList = _authDal.GetUserModulePermissions(roleId);

            // Filter modules where user has VIEW permission or any active permission
            var viewableList = flatList
                .Where(m => m.Permissions.Any(p => p.Equals("VIEW", StringComparison.OrdinalIgnoreCase)) || m.Permissions.Count > 0)
                .ToList();

            // Build Hierarchical Tree
            var lookup = viewableList.ToDictionary(m => m.ModuleId);
            var rootModules = new List<ModuleItem>();

            foreach (var mod in viewableList)
            {
                if (mod.ParentModuleId.HasValue && lookup.TryGetValue(mod.ParentModuleId.Value, out var parent))
                {
                    parent.SubModules.Add(mod);
                }
                else
                {
                    rootModules.Add(mod);
                }
            }

            return rootModules.OrderBy(m => m.SortOrder).ToList();
        }

        public List<ModuleItem> GetUserNavigationMenuByUserId(long userId)
        {
            var user = _authDal.GetUserById(userId);
            long roleId = user != null ? user.RoleId : 1;
            return GetUserNavigationMenu(roleId);
        }

        public void InitializeDefaultAdminIfEmpty()
        {
            if (!_authDal.IsAnyUserExists())
            {
                _logger.LogInformation("No user found in database. Initializing default Administrator account...", nameof(AuthService));
                
                var passwordHash = PasswordSecurity.HashPassword("Admin@123");
                var defaultAdmin = new User
                {
                    CompanyId = 1,
                    SiteId = 1,
                    RoleId = 1,
                    UserName = "admin",
                    Email = "admin@anandnagar.city",
                    MobileNumber = "9876543210",
                    PasswordHash = passwordHash,
                    IsActive = true,
                    IPAddress = "127.0.0.1",
                    CreatedBy = "SYSTEM"
                };

                _authDal.CreateUser(defaultAdmin);
                _logger.LogInformation("Default admin user created successfully with username: 'admin' and password: 'Admin@123'", nameof(AuthService));
            }
        }

        private string GenerateJwtToken(User user, out DateTime expiresAt)
        {
            var secret = _config["JwtSettings:Secret"] ?? "DefaultFallbackSecretKeyWithSufficientLength_1234567890";
            var issuer = _config["JwtSettings:Issuer"] ?? "AnandNagarCityPortal";
            var audience = _config["JwtSettings:Audience"] ?? "AnandNagarCityAngularApp";
            var expMinutes = _config.GetValue<int>("JwtSettings:AccessTokenExpirationMinutes", 120);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            expiresAt = DateTime.UtcNow.AddMinutes(expMinutes);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.RoleCode ?? "ADMIN"),
                new Claim("RoleId", user.RoleId.ToString()),
                new Claim("CompanyId", user.CompanyId.ToString()),
                new Claim("GlobalId", user.Id)
            };

            if (user.SiteId.HasValue)
            {
                claims.Add(new Claim("SiteId", user.SiteId.Value.ToString()));
            }

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string GenerateRefreshTokenString()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        public ApiResponse<string> EnrollFace(EnrollFaceRequest request, string currentUserName)
        {
            if (string.IsNullOrWhiteSpace(request.UserName))
            {
                return new ApiResponse<string> { Success = false, Message = "Username is required for face enrollment.", StatusCode = 400 };
            }

            if (request.BiometricData == null || request.BiometricData.Count == 0)
            {
                return new ApiResponse<string> { Success = false, Message = "Biometric vector data cannot be empty.", StatusCode = 400 };
            }

            var user = _authDal.GetUserByUserName(request.UserName.Trim());
            if (user == null)
            {
                return new ApiResponse<string> { Success = false, Message = $"User '{request.UserName}' was not found in the database.", StatusCode = 404 };
            }

            string jsonVector = System.Text.Json.JsonSerializer.Serialize(request.BiometricData);
            long biometricId = _authDal.EnrollFaceBiometric(
                user.UserId,
                request.BiometricType ?? "FACELOCK_128D",
                jsonVector,
                request.Snapshot,
                request.DeviceIdentifier,
                currentUserName ?? request.UserName
            );

            _logger.LogInformation($"Face biometric profile enrolled successfully for user '{user.UserName}' (BiometricId: {biometricId}) in tblUserBiometric", nameof(AuthService));
            return new ApiResponse<string> { Success = true, Message = "Face biometric profile enrolled successfully.", StatusCode = 200, Data = biometricId.ToString() };
        }

        public AuthResponse FaceLogin(FaceLoginRequest request, string ipAddress, string? userAgent)
        {
            try
            {
                _logger.LogInformation($"FaceLock biometric authentication initiated from IP '{ipAddress}'", nameof(AuthService));

                if (request.BiometricData == null || request.BiometricData.Count == 0)
                {
                    return new AuthResponse { Success = false, Message = "Live biometric scan data was not received. Please position your face in the camera." };
                }

                if (!request.LivenessVerified || request.BlinkCount < 2)
                {
                    _logger.LogWarning($"FaceLock rejected: Anti-spoof blink liveness not verified (LivenessVerified={request.LivenessVerified}, BlinkCount={request.BlinkCount}) from IP '{ipAddress}'", nameof(AuthService));
                    _authDal.LogBiometricAttempt(null, request.UserName ?? "unknown", "FACELOCK_LOGIN", false, null, 0.55, false, "LIVENESS_FAILED_NO_BLINK", ipAddress, request.DeviceIdentifier ?? userAgent);
                    return new AuthResponse { Success = false, Message = "Anti-spoof verification failed: You must blink your eyes twice naturally. Static photos and screen replays are blocked." };
                }

                UserBiometricRecord? matchedBiometric = null;
                double bestDistance = double.MaxValue;

                if (!string.IsNullOrWhiteSpace(request.UserName))
                {
                    var userRecord = _authDal.GetFaceBiometricByUserName(request.UserName.Trim());
                    if (userRecord == null)
                    {
                        return new AuthResponse { Success = false, Message = $"No biometric FaceLock registered in database for '{request.UserName}'. Please sign in with password first to enroll." };
                    }

                    var storedVector = System.Text.Json.JsonSerializer.Deserialize<List<float>>(userRecord.BiometricDataJson);
                    if (storedVector == null || storedVector.Count == 0)
                    {
                        return new AuthResponse { Success = false, Message = "Stored biometric record is invalid. Please re-enroll your face." };
                    }

                    double dist = ComputeEuclideanDistance(request.BiometricData, storedVector);
                    bestDistance = dist;
                    if (dist <= 0.55) // Robust FaceNet Euclidean match threshold
                    {
                        matchedBiometric = userRecord;
                    }
                }
                else
                {
                    var allBiometrics = _authDal.GetAllActiveFaceBiometrics();
                    foreach (var bio in allBiometrics)
                    {
                        var storedVector = System.Text.Json.JsonSerializer.Deserialize<List<float>>(bio.BiometricDataJson);
                        if (storedVector == null) continue;
                        double dist = ComputeEuclideanDistance(request.BiometricData, storedVector);
                        if (dist < bestDistance)
                        {
                            bestDistance = dist;
                            if (dist <= 0.52)
                            {
                                matchedBiometric = bio;
                            }
                        }
                    }
                }

                int confidencePct = (int)Math.Max(10, Math.Min(98, (1.0 - (bestDistance / 0.70)) * 100));

                if (matchedBiometric == null)
                {
                    _logger.LogWarning($"Biometric mismatch during FaceLock scan. Distance: {bestDistance:F3} ({confidencePct}% match)", nameof(AuthService));
                    _authDal.InsertLoginHistory(null, ipAddress, userAgent, false, $"Biometric Mismatch ({confidencePct}% match)");
                    _authDal.LogBiometricAttempt(null, request.UserName ?? "unknown", "FACELOCK_LOGIN", false, bestDistance, 0.55, request.LivenessVerified, $"MISMATCH_DIST_{bestDistance:F3}", ipAddress, request.DeviceIdentifier ?? userAgent);
                    return new AuthResponse { Success = false, Message = $"Biometric authentication rejected by database: Face does not match the enrolled profile for this account ({confidencePct}% match)." };
                }

                var user = _authDal.GetUserById(matchedBiometric.UserId);
                if (user == null || !user.IsActive)
                {
                    _authDal.LogBiometricAttempt(matchedBiometric.UserId, matchedBiometric.UserName, "FACELOCK_LOGIN", false, bestDistance, 0.55, request.LivenessVerified, "ACCOUNT_INACTIVE", ipAddress, request.DeviceIdentifier ?? userAgent);
                    return new AuthResponse { Success = false, Message = "User account associated with this face is deactivated." };
                }

                if (user.IsLocked && user.LockoutUntil.HasValue && user.LockoutUntil.Value > DateTime.Now)
                {
                    var remainingMins = (int)Math.Ceiling((user.LockoutUntil.Value - DateTime.Now).TotalMinutes);
                    _authDal.LogBiometricAttempt(user.UserId, user.UserName, "FACELOCK_LOGIN", false, bestDistance, 0.55, request.LivenessVerified, "ACCOUNT_LOCKED", ipAddress, request.DeviceIdentifier ?? userAgent);
                    return new AuthResponse { Success = false, Message = $"Account is temporarily locked. Try again in {remainingMins} minute(s)." };
                }

                // Successful biometric authentication
                _authDal.UpdateBiometricLastAuthenticated(matchedBiometric.BiometricId);
                _authDal.UpdateLoginSuccess(user.UserId);
                _authDal.InsertLoginHistory(user.UserId, ipAddress, userAgent, true, $"FaceLock Biometric Verified ({confidencePct}% match)");
                _authDal.LogBiometricAttempt(user.UserId, user.UserName, "FACELOCK_LOGIN", true, bestDistance, 0.48, request.LivenessVerified, "MATCHED_SUCCESS", ipAddress, request.DeviceIdentifier ?? userAgent);

                // Generate real tokens
                var accessToken = GenerateJwtToken(user, out var expiresAt);
                var refreshToken = GenerateRefreshTokenString();

                var refreshTokenExpiryDays = _config.GetValue<int>("JwtSettings:RefreshTokenExpirationDays", 7);
                _authDal.SaveRefreshToken(new RefreshToken
                {
                    UserId = user.UserId,
                    Token = refreshToken,
                    TokenExpiryDate = DateTime.Now.AddDays(refreshTokenExpiryDays),
                    IPAddress = ipAddress,
                    CreatedBy = user.UserName
                });

                var menuTree = GetUserNavigationMenu(user.RoleId);

                _logger.LogInformation($"FaceLock login successful via API for user '{user.UserName}' with {confidencePct}% match", nameof(AuthService));

                return new AuthResponse
                {
                    Success = true,
                    Message = $"Biometric authentication verified ({confidencePct}% match). Welcome, {user.UserName}!",
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    TokenExpiresAt = expiresAt,
                    User = new UserProfileDto
                    {
                        UserId = user.UserId,
                        Id = user.Id,
                        UserName = user.UserName,
                        Email = user.Email,
                        MobileNumber = user.MobileNumber,
                        RoleId = user.RoleId,
                        RoleName = user.RoleName ?? "Administrator",
                        RoleCode = user.RoleCode ?? "ADMIN",
                        CompanyId = user.CompanyId,
                        SiteId = user.SiteId,
                        ProfileImage = user.ProfileImage
                    },
                    Modules = menuTree
                };
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in AuthService.FaceLogin", ex, nameof(AuthService));
                return new AuthResponse { Success = false, Message = "An error occurred while validating biometric face data." };
            }
        }

        public ApiResponse<BiometricStatusResponse> GetBiometricStatus(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                return new ApiResponse<BiometricStatusResponse> { Success = false, Message = "Username required." };
            }

            var record = _authDal.GetFaceBiometricByUserName(userName.Trim());
            if (record == null)
            {
                return new ApiResponse<BiometricStatusResponse>
                {
                    Success = true,
                    Data = new BiometricStatusResponse { IsEnrolled = false, UserName = userName }
                };
            }

            return new ApiResponse<BiometricStatusResponse>
            {
                Success = true,
                Data = new BiometricStatusResponse
                {
                    IsEnrolled = true,
                    UserName = record.UserName,
                    BiometricType = record.BiometricType,
                    DateEnrolled = record.DateEnrolled,
                    Snapshot = record.SnapshotData
                }
            };
        }

        public ApiResponse<string> DeleteFaceBiometric(string userName)
        {
            var user = _authDal.GetUserByUserName(userName);
            if (user == null)
            {
                return new ApiResponse<string> { Success = false, Message = "User not found.", StatusCode = 404 };
            }

            _authDal.DeleteFaceBiometric(user.UserId);
            return new ApiResponse<string> { Success = true, Message = "FaceLock profile has been removed." };
        }

        public ApiResponse<List<BiometricAuditLogDto>> GetBiometricAuditLogs(int topCount, string? userName)
        {
            var logs = _authDal.GetBiometricAuditLogs(topCount, userName);
            return new ApiResponse<List<BiometricAuditLogDto>>
            {
                Success = true,
                Data = logs,
                Message = "Biometric audit logs retrieved successfully.",
                StatusCode = 200
            };
        }

        private static double ComputeEuclideanDistance(List<float> a, List<float> b)
        {
            int len = Math.Min(a.Count, b.Count);
            if (len == 0) return 999.0;
            double sum = 0;
            for (int i = 0; i < len; i++)
            {
                double diff = a[i] - b[i];
                sum += diff * diff;
            }
            return Math.Sqrt(sum);
        }
    }
}

