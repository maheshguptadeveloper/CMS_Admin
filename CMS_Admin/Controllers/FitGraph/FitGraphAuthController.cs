using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.BAL.Services.FitGraph;
using CMS_Admin.Models;
using CMS_Admin.Models.FitGraph;
using CMS_Admin.MultiTenancy.Context;

namespace CMS_Admin.Controllers.FitGraph
{
    [ApiController]
    [Route("api/fitgraph/auth")]
    public class FitGraphAuthController : ControllerBase
    {
        private readonly ICustomerAuthService _customerAuthService;
        private readonly ITenantContextAccessor _tenantAccessor;
        private readonly IFileLoggerService _logger;

        public FitGraphAuthController(
            ICustomerAuthService customerAuthService,
            ITenantContextAccessor tenantAccessor,
            IFileLoggerService logger)
        {
            _customerAuthService = customerAuthService;
            _tenantAccessor = tenantAccessor;
            _logger = logger;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public IActionResult Register([FromBody] CustomerRegisterRequest request)
        {
            try
            {
                const long companyId = 1;
                var siteId = _tenantAccessor.CurrentTenant?.SiteId ?? 1;
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                var userAgent = Request.Headers.UserAgent.ToString();

                var result = _customerAuthService.Register(request, companyId, siteId, ipAddress, userAgent);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<CustomerAuthResponse>
                    {
                        Success = false,
                        Message = result.Message,
                        Data = result,
                        StatusCode = 400
                    });
                }

                return Ok(new ApiResponse<CustomerAuthResponse>
                {
                    Success = true,
                    Message = result.Message,
                    Data = result,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in FitGraphAuthController.Register", ex, nameof(FitGraphAuthController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while creating your account.",
                    StatusCode = 500
                });
            }
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] CustomerLoginRequest request)
        {
            try
            {
                const long companyId = 1;
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                var userAgent = Request.Headers.UserAgent.ToString();

                var result = _customerAuthService.Login(request, companyId, ipAddress, userAgent);
                if (!result.Success)
                {
                    return Unauthorized(new ApiResponse<CustomerAuthResponse>
                    {
                        Success = false,
                        Message = result.Message,
                        Data = result,
                        StatusCode = 401
                    });
                }

                return Ok(new ApiResponse<CustomerAuthResponse>
                {
                    Success = true,
                    Message = result.Message,
                    Data = result,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in FitGraphAuthController.Login", ex, nameof(FitGraphAuthController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while signing in.",
                    StatusCode = 500
                });
            }
        }

        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public IActionResult RefreshToken([FromBody] CustomerRefreshTokenRequest request)
        {
            try
            {
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                var userAgent = Request.Headers.UserAgent.ToString();

                var result = _customerAuthService.RefreshToken(request.RefreshToken, ipAddress, userAgent);
                if (!result.Success)
                {
                    return Unauthorized(new ApiResponse<CustomerAuthResponse>
                    {
                        Success = false,
                        Message = result.Message,
                        Data = result,
                        StatusCode = 401
                    });
                }

                return Ok(new ApiResponse<CustomerAuthResponse>
                {
                    Success = true,
                    Message = result.Message,
                    Data = result,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in FitGraphAuthController.RefreshToken", ex, nameof(FitGraphAuthController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while refreshing your session.",
                    StatusCode = 500
                });
            }
        }

        [HttpPost("logout")]
        [AllowAnonymous]
        public IActionResult Logout([FromBody] CustomerRefreshTokenRequest request)
        {
            try
            {
                _customerAuthService.RevokeToken(request?.RefreshToken ?? string.Empty);
                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = "Signed out successfully.",
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in FitGraphAuthController.Logout", ex, nameof(FitGraphAuthController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to sign out cleanly.",
                    StatusCode = 500
                });
            }
        }

        [HttpGet("me")]
        [Authorize(Roles = "Customer")]
        public IActionResult GetMe()
        {
            try
            {
                var userType = User.FindFirst("UserType")?.Value;
                var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userType != "Customer" || !long.TryParse(idClaim, out var customerId))
                {
                    return Unauthorized(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Invalid customer session.",
                        StatusCode = 401
                    });
                }

                var profile = _customerAuthService.GetProfile(customerId);
                if (profile == null)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Customer profile not found.",
                        StatusCode = 404
                    });
                }

                return Ok(new ApiResponse<CustomerProfileDto>
                {
                    Success = true,
                    Message = "Customer profile retrieved.",
                    Data = profile,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in FitGraphAuthController.GetMe", ex, nameof(FitGraphAuthController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to load customer profile.",
                    StatusCode = 500
                });
            }
        }
    }
}
