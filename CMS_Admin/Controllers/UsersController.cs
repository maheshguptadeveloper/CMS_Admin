using System;
using System.Collections.Generic;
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
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IImageStorageService _imageStorageService;
        private readonly IFileLoggerService _logger;

        public UsersController(IUserService userService, IImageStorageService imageStorageService, IFileLoggerService logger)
        {
            _userService = userService;
            _imageStorageService = imageStorageService;
            _logger = logger;
        }

        /// <summary>
        /// Uploads user profile image to server static storage
        /// </summary>
        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadProfileImage([FromForm] IFormFile file)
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

            if (file.Length > 2 * 1024 * 1024)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Profile image must be smaller than 2 MB.",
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
                    Message = "Only JPG, PNG or WEBP images are supported.",
                    StatusCode = 400
                });
            }

            try
            {
                var relativePath = await _imageStorageService.SaveImageAsync(file, "users");
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Profile image uploaded successfully.",
                    Data = new
                    {
                        imageUrl = relativePath,
                        fullUrl = $"{baseUrl}{relativePath}"
                    },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in UsersController.UploadProfileImage", ex, nameof(UsersController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to upload profile image.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Retrieves the list of users with optional search and status filtering
        /// </summary>
        [HttpGet]
        public IActionResult GetAllUsers([FromQuery] string? search, [FromQuery] string? status, [FromQuery] long? roleId)
        {
            try
            {
                var users = _userService.GetAllUsers(search, status, roleId);
                return Ok(new ApiResponse<List<UserListItemDto>>
                {
                    Success = true,
                    Message = "Users retrieved successfully.",
                    Data = users,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in UsersController.GetAllUsers", ex, nameof(UsersController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while loading users.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Retrieves user details by User ID
        /// </summary>
        [HttpGet("{id:long}")]
        public IActionResult GetUserById(long id)
        {
            try
            {
                var user = _userService.GetUserById(id);
                if (user == null)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = $"User with ID {id} was not found.",
                        StatusCode = 404
                    });
                }

                return Ok(new ApiResponse<UserDetailDto>
                {
                    Success = true,
                    Message = "User details retrieved successfully.",
                    Data = user,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in UsersController.GetUserById ({id})", ex, nameof(UsersController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while loading user details.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Creates a new user
        /// </summary>
        [HttpPost]
        public IActionResult CreateUser([FromBody] CreateUserRequest request)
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

                var result = _userService.CreateUser(request, ipAddress, currentUserName);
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
                    Data = new { newUserId = result.NewUserId },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in UsersController.CreateUser", ex, nameof(UsersController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to create user.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Updates an existing user
        /// </summary>
        [HttpPut("{id:long}")]
        public IActionResult UpdateUser(long id, [FromBody] UpdateUserRequest request)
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

                var result = _userService.UpdateUser(id, request, ipAddress, currentUserName);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = result.Message,
                        StatusCode = 400
                    });
                }

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = result.Message,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in UsersController.UpdateUser ({id})", ex, nameof(UsersController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to update user.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Soft deletes a user
        /// </summary>
        [HttpDelete("{id:long}")]
        public IActionResult DeleteUser(long id)
        {
            try
            {
                var currentUserName = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";

                var result = _userService.DeleteUser(id, currentUserName);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = result.Message,
                        StatusCode = 400
                    });
                }

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = result.Message,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in UsersController.DeleteUser ({id})", ex, nameof(UsersController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to delete user.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Retrieves the list of available roles for user assignment
        /// </summary>
        [HttpGet("roles")]
        public IActionResult GetRoles()
        {
            try
            {
                var roles = _userService.GetRoles();
                return Ok(new ApiResponse<List<RoleDropdownItem>>
                {
                    Success = true,
                    Message = "Roles retrieved successfully.",
                    Data = roles,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in UsersController.GetRoles", ex, nameof(UsersController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to load roles.",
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
