using System;
using System.Collections.Generic;
using System.Linq;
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
    [Authorize]
    public class MediaController : ControllerBase
    {
        private readonly IMediaService _mediaService;
        private readonly IFileLoggerService _logger;

        public MediaController(IMediaService mediaService, IFileLoggerService logger) // Adding changes  hjgjyjy
        {
            _mediaService = mediaService;
            _logger = logger;
        }

        [HttpGet("categories")]
        public IActionResult GetCategories() // Adding new changes for testing
        {
            try
            {
                var list = _mediaService.GetAllCategories(); // Adding Comment Hii

                return Ok(new ApiResponse<List<MediaCategoryDto>>
                {
                    Success = true,
                    Message = "Media categories retrieved successfully.",
                    Data = list,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in MediaController.GetCategories", ex, nameof(MediaController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load media categories.", StatusCode = 500 });
            }
        }

        [HttpGet]
        public IActionResult GetAllMedia([FromQuery] string? search, [FromQuery] string? fileType, [FromQuery] string? category, [FromQuery] string? status)
        {
            try
            {
                var list = _mediaService.GetAllMedia(search, fileType, category, status);
                return Ok(new ApiResponse<List<MediaListItemDto>>
                {
                    Success = true,
                    Message = "Media retrieved successfully.",
                    Data = list,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in MediaController.GetAllMedia", ex, nameof(MediaController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load media items.", StatusCode = 500 });
            }
        }

        [HttpGet("{id:long}")]
        public IActionResult GetMediaById(long id)
        {
            try
            {
                var media = _mediaService.GetMediaById(id);
                if (media == null)
                {
                    return NotFound(new ApiResponse<string> { Success = false, Message = "Media item not found.", StatusCode = 404 });
                }

                return Ok(new ApiResponse<MediaDetailDto>
                {
                    Success = true,
                    Message = "Media item retrieved successfully.",
                    Data = media,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in MediaController.GetMediaById ({id})", ex, nameof(MediaController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load media item.", StatusCode = 500 });
            }
        }

        [HttpPost]
        public IActionResult CreateMedia([FromBody] CreateMediaRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Invalid request payload.", StatusCode = 400 });
            }

            if (string.IsNullOrWhiteSpace(request.FileName))
            {
                return BadRequest(new ApiResponse<string> { Success = false, Message = "File name is required.", StatusCode = 400 });
            }

            try
            {
                var ip = GetClientIpAddress();
                var user = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _mediaService.CreateMedia(request, ip, user);

                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { mediaId = result.NewMediaId },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in MediaController.CreateMedia", ex, nameof(MediaController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to upload media.", StatusCode = 500 });
            }
        }

        [HttpPut("{id:long}")]
        public IActionResult UpdateMedia(long id, [FromBody] UpdateMediaRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Invalid request payload.", StatusCode = 400 });
            }

            if (string.IsNullOrWhiteSpace(request.FileName))
            {
                return BadRequest(new ApiResponse<string> { Success = false, Message = "File name is required.", StatusCode = 400 });
            }

            try
            {
                var ip = GetClientIpAddress();
                var user = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _mediaService.UpdateMedia(id, request, ip, user);

                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { mediaId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in MediaController.UpdateMedia ({id})", ex, nameof(MediaController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to update media.", StatusCode = 500 });
            }
        }

        [HttpDelete("{id:long}")]
        public IActionResult DeleteMedia(long id)
        {
            try
            {
                var user = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _mediaService.DeleteMedia(id, user);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { mediaId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in MediaController.DeleteMedia ({id})", ex, nameof(MediaController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to delete media.", StatusCode = 500 });
            }
        }

        [HttpPatch("{id:long}/toggle-status")]
        public IActionResult ToggleStatus(long id)
        {
            try
            {
                var user = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _mediaService.ToggleStatus(id, user);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { mediaId = id, isActive = result.IsActive, status = result.Status },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in MediaController.ToggleStatus ({id})", ex, nameof(MediaController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to toggle status.", StatusCode = 500 });
            }
        }

        private string GetClientIpAddress()
        {
            var header = Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(header))
            {
                var ip = header.Split(',').FirstOrDefault()?.Trim();
                if (!string.IsNullOrWhiteSpace(ip)) return ip;
            }
            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        }
    }
}
