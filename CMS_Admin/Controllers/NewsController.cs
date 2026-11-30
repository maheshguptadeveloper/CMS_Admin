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
    public class NewsController : ControllerBase
    {
        private readonly INewsService _newsService;
        private readonly IFileLoggerService _logger;

        public NewsController(INewsService newsService, IFileLoggerService logger)
        {
            _newsService = newsService;
            _logger = logger;
        }

        [HttpGet("categories")]
        public IActionResult GetCategories()
        {
            try
            {
                var list = _newsService.GetAllCategories();
                return Ok(new ApiResponse<List<NewsCategoryDto>>
                {
                    Success = true,
                    Message = "Categories retrieved successfully.",
                    Data = list,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in NewsController.GetCategories", ex, nameof(NewsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load categories.", StatusCode = 500 });
            }
        }

        [HttpGet]
        public IActionResult GetAllNews([FromQuery] string? search, [FromQuery] string? category, [FromQuery] string? language, [FromQuery] string? status)
        {
            try
            {
                var list = _newsService.GetAllNews(search, category, language, status);
                return Ok(new ApiResponse<List<NewsListItemDto>>
                {
                    Success = true,
                    Message = "News retrieved successfully.",
                    Data = list,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in NewsController.GetAllNews", ex, nameof(NewsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load news.", StatusCode = 500 });
            }
        }

        [HttpGet("{id:long}")]
        public IActionResult GetNewsById(long id)
        {
            try
            {
                var item = _newsService.GetNewsById(id);
                if (item == null)
                {
                    return NotFound(new ApiResponse<string> { Success = false, Message = $"News ID {id} not found.", StatusCode = 404 });
                }

                return Ok(new ApiResponse<NewsDetailDto>
                {
                    Success = true,
                    Message = "News details retrieved successfully.",
                    Data = item,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in NewsController.GetNewsById ({id})", ex, nameof(NewsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load news details.", StatusCode = 500 });
            }
        }

        [HttpPost]
        public IActionResult CreateNews([FromBody] CreateNewsRequest request)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Validation failed.";
                return BadRequest(new ApiResponse<string> { Success = false, Message = firstError, StatusCode = 400 });
            }

            try
            {
                var ip = GetClientIpAddress();
                var user = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _newsService.CreateNews(request, ip, user);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { newNewsId = result.NewNewsId },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in NewsController.CreateNews", ex, nameof(NewsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to create news.", StatusCode = 500 });
            }
        }

        [HttpPut("{id:long}")]
        public IActionResult UpdateNews(long id, [FromBody] UpdateNewsRequest request)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Validation failed.";
                return BadRequest(new ApiResponse<string> { Success = false, Message = firstError, StatusCode = 400 });
            }

            try
            {
                var ip = GetClientIpAddress();
                var user = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _newsService.UpdateNews(id, request, ip, user);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { newsId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in NewsController.UpdateNews ({id})", ex, nameof(NewsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to update news.", StatusCode = 500 });
            }
        }

        [HttpDelete("{id:long}")]
        public IActionResult DeleteNews(long id)
        {
            try
            {
                var user = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _newsService.DeleteNews(id, user);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { newsId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in NewsController.DeleteNews ({id})", ex, nameof(NewsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to delete news.", StatusCode = 500 });
            }
        }

        [HttpPatch("{id:long}/toggle-status")]
        public IActionResult ToggleStatus(long id)
        {
            try
            {
                var user = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _newsService.ToggleStatus(id, user);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { newsId = id, isActive = result.IsActive, status = result.Status },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in NewsController.ToggleStatus ({id})", ex, nameof(NewsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to toggle status.", StatusCode = 500 });
            }
        }

        [HttpPatch("{id:long}/toggle-featured")]
        public IActionResult ToggleFeatured(long id)
        {
            try
            {
                var user = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _newsService.ToggleFeatured(id, user);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { newsId = id, featured = result.Featured },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in NewsController.ToggleFeatured ({id})", ex, nameof(NewsController));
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
