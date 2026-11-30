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
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _roleService;
        private readonly IFileLoggerService _logger;

        public RolesController(IRoleService roleService, IFileLoggerService logger)
        {
            _roleService = roleService;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves all roles with optional filtering by search text or status
        /// </summary>
        [HttpGet]
        public IActionResult GetAllRoles([FromQuery] string? search, [FromQuery] string? status)
        {
            try
            {
                var roles = _roleService.GetAllRoles(search, status);
                return Ok(new ApiResponse<List<RoleListItemDto>>
                {
                    Success = true,
                    Message = "Roles retrieved successfully.",
                    Data = roles,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in RolesController.GetAllRoles", ex, nameof(RolesController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while loading roles.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Retrieves module and permission metadata for building dynamic permission matrices
        /// </summary>
        [HttpGet("metadata")]
        public IActionResult GetPermissionMetadata()
        {
            try
            {
                var metadata = _roleService.GetPermissionMetadata();
                return Ok(new ApiResponse<PermissionMetadataDto>
                {
                    Success = true,
                    Message = "Permission metadata retrieved successfully.",
                    Data = metadata,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in RolesController.GetPermissionMetadata", ex, nameof(RolesController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while loading permission metadata.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Retrieves role details and assigned module permissions by Role ID
        /// </summary>
        [HttpGet("{id:long}")]
        public IActionResult GetRoleById(long id)
        {
            try
            {
                var role = _roleService.GetRoleById(id);
                if (role == null)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = $"Role with ID {id} was not found.",
                        StatusCode = 404
                    });
                }

                return Ok(new ApiResponse<RoleDetailDto>
                {
                    Success = true,
                    Message = "Role details retrieved successfully.",
                    Data = role,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in RolesController.GetRoleById ({id})", ex, nameof(RolesController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while loading role details.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Creates a new role with assigned permissions
        /// </summary>
        [HttpPost]
        public IActionResult CreateRole([FromBody] CreateRoleRequest request)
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

                var result = _roleService.CreateRole(request, ipAddress, currentUserName);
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
                    Data = new { newRoleId = result.NewRoleId },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in RolesController.CreateRole", ex, nameof(RolesController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to create role.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Updates an existing role and its permissions
        /// </summary>
        [HttpPut("{id:long}")]
        public IActionResult UpdateRole(long id, [FromBody] UpdateRoleRequest request)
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

                var result = _roleService.UpdateRole(id, request, ipAddress, currentUserName);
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
                    Data = new { roleId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in RolesController.UpdateRole ({id})", ex, nameof(RolesController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to update role.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Deletes an existing role
        /// </summary>
        [HttpDelete("{id:long}")]
        public IActionResult DeleteRole(long id)
        {
            try
            {
                var currentUserName = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _roleService.DeleteRole(id, currentUserName);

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
                    Data = new { roleId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in RolesController.DeleteRole ({id})", ex, nameof(RolesController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to delete role.",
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
