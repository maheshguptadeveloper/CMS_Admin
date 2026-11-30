using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.BAL.Services;
using CMS_Admin.Models;

namespace CMS_Admin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IFileLoggerService _logger;

        public AuthController(IAuthService authService, IFileLoggerService logger)
        {
            _authService = authService;
            _logger = logger;
        }

        /// <summary>
        /// Authenticate user, verify credentials, return JWT Access Token and Refresh Token with user permissions.
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var ipAddress = GetClientIpAddress();
            var userAgent = Request.Headers.UserAgent.ToString();

            try
            {
                var result = _authService.Login(request, ipAddress, userAgent);
                if (!result.Success)
                {
                    return Unauthorized(new ApiResponse<AuthResponse>
                    {
                        Success = false,
                        Message = result.Message,
                        StatusCode = 401
                    });
                }

                return Ok(new ApiResponse<AuthResponse>
                {
                    Success = true,
                    Message = result.Message,
                    Data = result,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in AuthController.Login", ex, nameof(AuthController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An internal server error occurred while processing your login request.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Refreshes expired JWT using valid Refresh Token (Token Rotation)
        /// </summary>
        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public IActionResult RefreshToken([FromBody] RefreshTokenRequest request)
        {
            var ipAddress = GetClientIpAddress();
            var userAgent = Request.Headers.UserAgent.ToString();

            try
            {
                var result = _authService.RefreshToken(request.RefreshToken, ipAddress, userAgent);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<AuthResponse>
                    {
                        Success = false,
                        Message = result.Message,
                        StatusCode = 400
                    });
                }

                return Ok(new ApiResponse<AuthResponse>
                {
                    Success = true,
                    Message = result.Message,
                    Data = result,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in AuthController.RefreshToken", ex, nameof(AuthController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to refresh token.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Revokes refresh token on user logout
        /// </summary>
        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout([FromBody] RefreshTokenRequest request)
        {
            var ipAddress = GetClientIpAddress();
            _authService.RevokeToken(request.RefreshToken, ipAddress);

            return Ok(new ApiResponse<string>
            {
                Success = true,
                Message = "Logged out successfully.",
                Data = "Session terminated",
                StatusCode = 200
            });
        }

        /// <summary>
        /// Retrieves the current authenticated user's dynamic sidebar menu based on assigned module permissions
        /// </summary>
        [HttpGet("user-modules")]
        [Authorize]
        public IActionResult GetUserModules()
        {
            try
            {
                List<ModuleItem> modules;
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (long.TryParse(userIdClaim, out var userId) && userId > 0)
                {
                    modules = _authService.GetUserNavigationMenuByUserId(userId);
                }
                else
                {
                    var roleIdClaim = User.FindFirst("RoleId")?.Value;
                    long roleId = 0;
                    if (!long.TryParse(roleIdClaim, out roleId))
                    {
                        var roleCode = User.FindFirst(ClaimTypes.Role)?.Value;
                        if (roleCode == "ADMIN") roleId = 1;
                    }
                    modules = _authService.GetUserNavigationMenu(roleId > 0 ? roleId : 1);
                }

                return Ok(new ApiResponse<List<ModuleItem>>
                {
                    Success = true,
                    Data = modules,
                    Message = "User modules retrieved successfully.",
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in AuthController.GetUserModules", ex, nameof(AuthController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to retrieve user modules.", StatusCode = 500 });
            }
        }

        /// <summary>
        /// Enrolls a face biometric vector for a user in the database (tblUserBiometric)
        /// </summary>
        [HttpPost("enroll-face")]
        [AllowAnonymous]
        public IActionResult EnrollFace([FromBody] EnrollFaceRequest request)
        {
            var currentUser = User.Identity?.IsAuthenticated == true ? User.Identity.Name : request.UserName;
            try
            {
                var result = _authService.EnrollFace(request, currentUser ?? request.UserName);
                if (!result.Success)
                {
                    return StatusCode(result.StatusCode, result);
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in AuthController.EnrollFace", ex, nameof(AuthController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to enroll face biometric.", StatusCode = 500 });
            }
        }

        /// <summary>
        /// Authenticates user against registered face biometrics in tblUserBiometric and returns valid JWT session
        /// </summary>
        [HttpPost("face-login")]
        [AllowAnonymous]
        public IActionResult FaceLogin([FromBody] FaceLoginRequest request)
        {
            var ipAddress = GetClientIpAddress();
            var userAgent = Request.Headers.UserAgent.ToString();

            try
            {
                var result = _authService.FaceLogin(request, ipAddress, userAgent);
                if (!result.Success)
                {
                    return Unauthorized(new ApiResponse<AuthResponse>
                    {
                        Success = false,
                        Message = result.Message,
                        StatusCode = 401
                    });
                }

                return Ok(new ApiResponse<AuthResponse>
                {
                    Success = true,
                    Message = result.Message,
                    Data = result,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in AuthController.FaceLogin", ex, nameof(AuthController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An internal server error occurred while processing FaceLock authentication.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Checks if a user has an active enrolled biometric profile in tblUserBiometric
        /// </summary>
        [HttpGet("biometric-status")]
        [AllowAnonymous]
        public IActionResult GetBiometricStatus([FromQuery] string userName)
        {
            try
            {
                var result = _authService.GetBiometricStatus(userName);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in AuthController.GetBiometricStatus", ex, nameof(AuthController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to retrieve biometric status.", StatusCode = 500 });
            }
        }

        /// <summary>
        /// Deletes/deactivates face biometric profile for a user
        /// </summary>
        [HttpDelete("enroll-face")]
        [AllowAnonymous]
        public IActionResult DeleteFaceBiometric([FromQuery] string userName)
        {
            try
            {
                var result = _authService.DeleteFaceBiometric(userName);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in AuthController.DeleteFaceBiometric", ex, nameof(AuthController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to remove biometric profile.", StatusCode = 500 });
            }
        }

        /// <summary>
        /// Retrieves biometric authentication audit logs from tblBiometricAuditLog
        /// </summary>
        [HttpGet("biometric-audit-logs")]
        [AllowAnonymous]
        public IActionResult GetBiometricAuditLogs([FromQuery] int topCount = 50, [FromQuery] string? userName = null)
        {
            try
            {
                var result = _authService.GetBiometricAuditLogs(topCount, userName);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in AuthController.GetBiometricAuditLogs", ex, nameof(AuthController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to retrieve biometric audit logs.", StatusCode = 500 });
            }
        }

        private string GetClientIpAddress()
        {
            if (Request.Headers.TryGetValue("X-Forwarded-For", out var forwarded))
            {
                return forwarded.ToString().Split(',')[0].Trim();
            }
            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        }
    }
}

