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
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IImageStorageService _imageStorageService;
        private readonly IFileLoggerService _logger;

        public CategoriesController(ICategoryService categoryService, IImageStorageService imageStorageService, IFileLoggerService logger)
        {
            _categoryService = categoryService;
            _imageStorageService = imageStorageService;
            _logger = logger;
        }

        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadCategoryImage([FromForm] IFormFile file)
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
                    Message = "Category image must be smaller than 5 MB.",
                    StatusCode = 400
                });
            }

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp", ".svg" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(ext))
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Allowed image formats are JPG, JPEG, PNG, WEBP, and SVG.",
                    StatusCode = 400
                });
            }

            try
            {
                using var ms = new MemoryStream();
                await file.CopyToAsync(ms);
                var bytes = ms.ToArray();
                var base64 = $"data:image/{ext.TrimStart('.')};base64,{Convert.ToBase64String(bytes)}";

                var relativeUrl = _imageStorageService.SaveBase64Image(base64, "categories");
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Category image uploaded successfully.",
                    Data = new { imageUrl = relativeUrl },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in CategoriesController.UploadCategoryImage", ex, nameof(CategoriesController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to upload category image.",
                    StatusCode = 500
                });
            }
        }

        [HttpGet]
        public IActionResult GetAllCategories([FromQuery] string? search, [FromQuery] string? moduleType, [FromQuery] string? status)
        {
            try
            {
                var categories = _categoryService.GetAllCategories(search, moduleType, status);
                return Ok(new ApiResponse<List<CategoryListItemDto>>
                {
                    Success = true,
                    Message = "Categories retrieved successfully.",
                    Data = categories,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in CategoriesController.GetAllCategories", ex, nameof(CategoriesController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while loading categories.",
                    StatusCode = 500
                });
            }
        }

        [HttpGet("{id:int}")]
        public IActionResult GetCategoryById(int id)
        {
            try
            {
                var category = _categoryService.GetCategoryById(id);
                if (category == null)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = $"Category with ID {id} was not found.",
                        StatusCode = 404
                    });
                }

                return Ok(new ApiResponse<CategoryDetailDto>
                {
                    Success = true,
                    Message = "Category details retrieved successfully.",
                    Data = category,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in CategoriesController.GetCategoryById ({id})", ex, nameof(CategoriesController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while loading category details.",
                    StatusCode = 500
                });
            }
        }

        [HttpPost]
        public IActionResult CreateCategory([FromBody] CreateCategoryRequest request)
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

                var result = _categoryService.CreateCategory(request, ipAddress, currentUserName);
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
                    Data = new { newCategoryId = result.NewCategoryId },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in CategoriesController.CreateCategory", ex, nameof(CategoriesController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to create category.",
                    StatusCode = 500
                });
            }
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateCategory(int id, [FromBody] UpdateCategoryRequest request)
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

                var result = _categoryService.UpdateCategory(id, request, ipAddress, currentUserName);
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
                    Data = new { categoryId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in CategoriesController.UpdateCategory ({id})", ex, nameof(CategoriesController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to update category.",
                    StatusCode = 500
                });
            }
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteCategory(int id)
        {
            try
            {
                var currentUserName = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _categoryService.DeleteCategory(id, currentUserName);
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
                _logger.LogError($"Exception in CategoriesController.DeleteCategory ({id})", ex, nameof(CategoriesController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to delete category.",
                    StatusCode = 500
                });
            }
        }

        [HttpPatch("{id:int}/toggle-status")]
        public IActionResult ToggleCategoryStatus(int id)
        {
            try
            {
                var currentUserName = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _categoryService.ToggleCategoryStatus(id, currentUserName);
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
                _logger.LogError($"Exception in CategoriesController.ToggleCategoryStatus ({id})", ex, nameof(CategoriesController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to toggle category status.",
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
