using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.BAL.Services;
using CMS_Admin.Models;

namespace CMS_Admin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BannersController : ControllerBase
    {
        private readonly IBannerService _bannerService;
        private readonly IImageStorageService _imageStorageService;
        private readonly IFileLoggerService _logger;

        public BannersController(IBannerService bannerService, IImageStorageService imageStorageService, IFileLoggerService logger)
        {
            _bannerService = bannerService;
            _imageStorageService = imageStorageService;
            _logger = logger;
        }

        /// <summary>
        /// Uploads banner image to server storage
        /// </summary>
        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadBannerImage([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Please select an image file to upload.",
                    StatusCode = 400
                });
            }

            if (file.Length > 5 * 1024 * 1024)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Banner image must be smaller than 5 MB.",
                    StatusCode = 400
                });
            }

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(ext))
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Allowed image formats are JPG, JPEG, PNG, and WEBP.",
                    StatusCode = 400
                });
            }

            try
            {
                using var ms = new MemoryStream();
                await file.CopyToAsync(ms);
                var bytes = ms.ToArray();
                var base64 = $"data:image/{ext.TrimStart('.')};base64,{Convert.ToBase64String(bytes)}";

                var relativeUrl = _imageStorageService.SaveBase64Image(base64, "banners");
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Banner image uploaded successfully.",
                    Data = new { imageUrl = relativeUrl },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in BannersController.UploadBannerImage", ex, nameof(BannersController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to upload banner image.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Retrieves all banners with optional search and status filter
        /// </summary>
        [HttpGet]
        public IActionResult GetAllBanners([FromQuery] string? search, [FromQuery] string? status)
        {
            try
            {
                var banners = _bannerService.GetAllBanners(search, status);
                return Ok(new ApiResponse<List<BannerListItemDto>>
                {
                    Success = true,
                    Message = "Banners retrieved successfully.",
                    Data = banners,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in BannersController.GetAllBanners", ex, nameof(BannersController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while loading banners.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Retrieves banner details by Banner ID
        /// </summary>
        [HttpGet("{id:long}")]
        public IActionResult GetBannerById(long id)
        {
            try
            {
                var banner = _bannerService.GetBannerById(id);
                if (banner == null)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = $"Banner with ID {id} was not found.",
                        StatusCode = 404
                    });
                }

                return Ok(new ApiResponse<BannerDetailDto>
                {
                    Success = true,
                    Message = "Banner details retrieved successfully.",
                    Data = banner,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in BannersController.GetBannerById ({id})", ex, nameof(BannersController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while loading banner details.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Creates a new banner
        /// </summary>
        [HttpPost]
        public IActionResult CreateBanner([FromBody] CreateBannerRequest request)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Validation failed.";
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = firstError,
                    StatusCode = 400
                });
            }

            try
            {
                var ipAddress = GetClientIpAddress();
                var currentUserName = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";

                var result = _bannerService.CreateBanner(request, ipAddress, currentUserName);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = result.Message,
                        StatusCode = 400
                    });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { newBannerId = result.NewBannerId },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in BannersController.CreateBanner", ex, nameof(BannersController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to create banner.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Updates an existing banner
        /// </summary>
        [HttpPut("{id:long}")]
        public IActionResult UpdateBanner(long id, [FromBody] UpdateBannerRequest request)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Validation failed.";
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = firstError,
                    StatusCode = 400
                });
            }

            try
            {
                var ipAddress = GetClientIpAddress();
                var currentUserName = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";

                var result = _bannerService.UpdateBanner(id, request, ipAddress, currentUserName);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = result.Message,
                        StatusCode = 400
                    });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { bannerId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in BannersController.UpdateBanner ({id})", ex, nameof(BannersController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to update banner.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Deletes an existing banner
        /// </summary>
        [HttpDelete("{id:long}")]
        public IActionResult DeleteBanner(long id)
        {
            try
            {
                var currentUserName = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _bannerService.DeleteBanner(id, currentUserName);

                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = result.Message,
                        StatusCode = 400
                    });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { bannerId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in BannersController.DeleteBanner ({id})", ex, nameof(BannersController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to delete banner.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Toggles banner active/inactive status
        /// </summary>
        [HttpPatch("{id:long}/toggle-status")]
        public IActionResult ToggleStatus(long id)
        {
            try
            {
                var currentUserName = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _bannerService.ToggleBannerStatus(id, currentUserName);

                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = result.Message,
                        StatusCode = 400
                    });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { bannerId = id, isActive = result.NewStatus },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in BannersController.ToggleStatus ({id})", ex, nameof(BannersController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to toggle banner status.",
                    StatusCode = 500
                });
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
