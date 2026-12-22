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
    public class AlbumsController : ControllerBase
    {
        private readonly IAlbumService _albumService;
        private readonly IFileLoggerService _logger;

        public AlbumsController(IAlbumService albumService, IFileLoggerService logger)
        {
            _albumService = albumService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAllAlbums([FromQuery] string? search, [FromQuery] string? language, [FromQuery] string? status)
        {
            try
            {
                var list = _albumService.GetAllAlbums(search, language, status);
                return Ok(new ApiResponse<List<AlbumListItemDto>>
                {
                    Success = true,
                    Message = "Albums retrieved successfully.",
                    Data = list,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in AlbumsController.GetAllAlbums", ex, nameof(AlbumsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load albums.", StatusCode = 500 });
            }
        }// Hi I am Mahesh  jhjhbj

        [HttpGet("{id:long}")]
        public IActionResult GetAlbumById(long id)
        {
            try
            {
                var album = _albumService.GetAlbumById(id);
                if (album == null)
                {
                    return NotFound(new ApiResponse<string> { Success = false, Message = "Album not found.", StatusCode = 404 });
                }

                return Ok(new ApiResponse<AlbumDetailDto>
                {
                    Success = true,
                    Message = "Album retrieved successfully.",
                    Data = album,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in AlbumsController.GetAlbumById ({id})", ex, nameof(AlbumsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load album.", StatusCode = 500 });
            }
        }

        [HttpPost]
        public IActionResult CreateAlbum([FromBody] CreateAlbumRequest request)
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
                var result = _albumService.CreateAlbum(request, ip, user);

                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { albumId = result.NewAlbumId },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in AlbumsController.CreateAlbum", ex, nameof(AlbumsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to create album.", StatusCode = 500 });
            }
        }

        [HttpPut("{id:long}")]
        public IActionResult UpdateAlbum(long id, [FromBody] UpdateAlbumRequest request)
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
                var result = _albumService.UpdateAlbum(id, request, ip, user);

                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { albumId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in AlbumsController.UpdateAlbum ({id})", ex, nameof(AlbumsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to update album.", StatusCode = 500 });
            }
        }

        [HttpDelete("{id:long}")]
        public IActionResult DeleteAlbum(long id)
        {
            try
            {
                var user = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _albumService.DeleteAlbum(id, user);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { albumId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in AlbumsController.DeleteAlbum ({id})", ex, nameof(AlbumsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to delete album.", StatusCode = 500 });
            }
        }

        [HttpPatch("{id:long}/toggle-status")]
        public IActionResult ToggleStatus(long id)
        {
            try
            {
                var user = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _albumService.ToggleStatus(id, user);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { albumId = id, isActive = result.IsActive, status = result.Status },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in AlbumsController.ToggleStatus ({id})", ex, nameof(AlbumsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to toggle status.", StatusCode = 500 });
            }
        }

        [HttpPatch("{id:long}/toggle-featured")]
        public IActionResult ToggleFeatured(long id)
        {
            try
            {
                var user = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _albumService.ToggleFeatured(id, user);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { albumId = id, featured = result.Featured },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in AlbumsController.ToggleFeatured ({id})", ex, nameof(AlbumsController));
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
