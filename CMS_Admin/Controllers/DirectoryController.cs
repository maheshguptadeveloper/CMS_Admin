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
    public class DirectoryController : ControllerBase
    {
        private readonly IDirectoryService _directoryService;
        private readonly IImageStorageService _imageStorageService;
        private readonly IFileLoggerService _logger;

        public DirectoryController(IDirectoryService directoryService, IImageStorageService imageStorageService, IFileLoggerService logger)
        {
            _directoryService = directoryService;
            _imageStorageService = imageStorageService;    // Adding new changes sjdhshdgfshdghk
            _logger = logger;
        }

        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadDirectoryImage([FromForm] IFormFile file)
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
                    Message = "Image must be smaller than 5 MB.",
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

                var relativeUrl = _imageStorageService.SaveBase64Image(base64, "directory");
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Image uploaded successfully.",
                    Data = new { imageUrl = relativeUrl }, // Adding changes
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in DirectoryController.UploadDirectoryImage", ex, nameof(DirectoryController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to upload image.",
                    StatusCode = 500
                });
            }
        }

        [HttpGet]
        public IActionResult GetAllDirectories([FromQuery] string? search, [FromQuery] int? categoryId, [FromQuery] string? status)
        {
            try
            {
                var list = _directoryService.GetAllDirectories(search, categoryId, status);
                return Ok(new ApiResponse<List<DirectoryListItemDto>>
                {
                    Success = true,
                    Message = "Businesses retrieved successfully.",
                    Data = list,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in DirectoryController.GetAllDirectories", ex, nameof(DirectoryController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while loading business directory.",
                    StatusCode = 500
                });
            }
        }

        [HttpGet("{id:long}")]
        public IActionResult GetDirectoryById(long id)
        {
            try
            {
                var item = _directoryService.GetDirectoryById(id);
                if (item == null)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = $"Business listing with ID {id} was not found.",
                        StatusCode = 404
                    });
                }

                return Ok(new ApiResponse<DirectoryDetailDto>
                {
                    Success = true,
                    Message = "Business details retrieved successfully.",
                    Data = item,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in DirectoryController.GetDirectoryById ({id})", ex, nameof(DirectoryController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while loading business details.",
                    StatusCode = 500
                });
            }
        }

        [HttpPost]
        public IActionResult CreateDirectory([FromBody] CreateDirectoryRequest request)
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

                var result = _directoryService.CreateDirectory(request, ipAddress, currentUserName);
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
                    Data = new { newBusinessId = result.NewBusinessId },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in DirectoryController.CreateDirectory", ex, nameof(DirectoryController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to create business listing.",
                    StatusCode = 500
                });
            }
        }

        [HttpPut("{id:long}")]
        public IActionResult UpdateDirectory(long id, [FromBody] UpdateDirectoryRequest request)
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

                var result = _directoryService.UpdateDirectory(id, request, ipAddress, currentUserName);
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
                    Data = new { businessId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in DirectoryController.UpdateDirectory ({id})", ex, nameof(DirectoryController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to update business listing.",
                    StatusCode = 500
                });
            }
        }

        [HttpDelete("{id:long}")]
        public IActionResult DeleteDirectory(long id)
        {
            try
            {
                var currentUserName = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _directoryService.DeleteDirectory(id, currentUserName);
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
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in DirectoryController.DeleteDirectory ({id})", ex, nameof(DirectoryController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to delete business listing.",
                    StatusCode = 500
                });
            }
        }

        [HttpPatch("{id:long}/toggle-status")]
        public IActionResult ToggleDirectoryStatus(long id)
        {
            try
            {
                var currentUserName = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _directoryService.ToggleDirectoryStatus(id, currentUserName);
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
                    Data = new { isActive = result.NewStatus },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in DirectoryController.ToggleDirectoryStatus ({id})", ex, nameof(DirectoryController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to toggle status.",
                    StatusCode = 500
                });
            }
        }

        private string GetClientIpAddress()
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            if (string.IsNullOrWhiteSpace(ip) || ip == "::1") return "127.0.0.1";
            return ip;
        }
    }
}
