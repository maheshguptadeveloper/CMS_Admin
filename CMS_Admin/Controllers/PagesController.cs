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
    public class PagesController : ControllerBase
    {
        private readonly IPageService _pageService;
        private readonly IFileLoggerService _logger;

        public PagesController(IPageService pageService, IFileLoggerService logger)
        {
            _pageService = pageService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAllPages([FromQuery] string? search, [FromQuery] string? language, [FromQuery] string? status)
        {
            try
            {
                var list = _pageService.GetAllPages(search, language, status);
                return Ok(new ApiResponse<List<PageListItemDto>>
                {
                    Success = true,
                    Message = "Pages retrieved successfully.",
                    Data = list,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PagesController.GetAllPages", ex, nameof(PagesController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load pages.", StatusCode = 500 });
            }
        }

        [HttpGet("{id:long}")]
        public IActionResult GetPageById(long id)
        {
            try
            {
                var page = _pageService.GetPageById(id);
                if (page == null)
                {
                    return NotFound(new ApiResponse<string> { Success = false, Message = "Page not found.", StatusCode = 404 });
                }

                return Ok(new ApiResponse<PageDetailDto>
                {
                    Success = true,
                    Message = "Page retrieved successfully.",
                    Data = page,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in PagesController.GetPageById ({id})", ex, nameof(PagesController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load page.", StatusCode = 500 });
            }
        }

        [HttpPost]
        public IActionResult CreatePage([FromBody] CreatePageRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Invalid request payload.", StatusCode = 400 });
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Title is required.", StatusCode = 400 });
            }

            try
            {
                var ip = GetClientIpAddress();
                var user = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _pageService.CreatePage(request, ip, user);

                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { pageId = result.NewPageId },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PagesController.CreatePage", ex, nameof(PagesController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to create page.", StatusCode = 500 });
            }
        }

        [HttpPut("{id:long}")]
        public IActionResult UpdatePage(long id, [FromBody] UpdatePageRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Invalid request payload.", StatusCode = 400 });
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Title is required.", StatusCode = 400 });
            }

            try
            {
                var ip = GetClientIpAddress();
                var user = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _pageService.UpdatePage(id, request, ip, user);

                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { pageId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in PagesController.UpdatePage ({id})", ex, nameof(PagesController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to update page.", StatusCode = 500 });
            }
        }

        [HttpDelete("{id:long}")]
        public IActionResult DeletePage(long id)
        {
            try
            {
                var user = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _pageService.DeletePage(id, user);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { pageId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in PagesController.DeletePage ({id})", ex, nameof(PagesController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to delete page.", StatusCode = 500 });
            }
        }

        [HttpPatch("{id:long}/toggle-status")]
        public IActionResult ToggleStatus(long id)
        {
            try
            {
                var user = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _pageService.ToggleStatus(id, user);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { pageId = id, isActive = result.IsActive, status = result.Status },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in PagesController.ToggleStatus ({id})", ex, nameof(PagesController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to toggle status.", StatusCode = 500 });
            }
        }

        [HttpPatch("{id:long}/toggle-featured")]
        public IActionResult ToggleFeatured(long id)
        {
            try
            {
                var user = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _pageService.ToggleFeatured(id, user);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { pageId = id, featured = result.Featured },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in PagesController.ToggleFeatured ({id})", ex, nameof(PagesController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to toggle featured status.", StatusCode = 500 });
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
