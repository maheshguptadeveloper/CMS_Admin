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
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;
        private readonly IImageStorageService _imageStorageService;
        private readonly IFileLoggerService _logger;

        public EventsController(IEventService eventService, IImageStorageService imageStorageService, IFileLoggerService logger)
        {
            _eventService = eventService;
            _imageStorageService = imageStorageService;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves all active event categories
        /// </summary>
        [HttpGet("categories")]
        public IActionResult GetCategories()
        {
            try
            {
                var categories = _eventService.GetAllCategories();
                return Ok(new ApiResponse<List<EventCategoryDto>>
                {
                    Success = true,
                    Message = "Categories retrieved successfully.",
                    Data = categories,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in EventsController.GetCategories", ex, nameof(EventsController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to load categories.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Retrieves all event statuses
        /// </summary>
        [HttpGet("statuses")]
        public IActionResult GetStatuses()
        {
            try
            {
                var statuses = _eventService.GetAllStatuses();
                return Ok(new ApiResponse<List<EventStatusDto>>
                {
                    Success = true,
                    Message = "Statuses retrieved successfully.",
                    Data = statuses,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in EventsController.GetStatuses", ex, nameof(EventsController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to load statuses.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Uploads event image to server storage
        /// </summary>
        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadEventImage([FromForm] IFormFile file)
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
                    Message = "Event image must be smaller than 5 MB.",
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

                var relativeUrl = _imageStorageService.SaveBase64Image(base64, "events");
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Event image uploaded successfully.",
                    Data = new { imageUrl = relativeUrl },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in EventsController.UploadEventImage", ex, nameof(EventsController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to upload event image.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Retrieves all events with optional search, category, and status filter
        /// </summary>
        [HttpGet]
        public IActionResult GetAllEvents([FromQuery] string? search, [FromQuery] string? category, [FromQuery] string? status)
        {
            try
            {
                var events = _eventService.GetAllEvents(search, category, status);
                return Ok(new ApiResponse<List<EventListItemDto>>
                {
                    Success = true,
                    Message = "Events retrieved successfully.",
                    Data = events,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in EventsController.GetAllEvents", ex, nameof(EventsController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to load events.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Retrieves event details by ID
        /// </summary>
        [HttpGet("{id:long}")]
        public IActionResult GetEventById(long id)
        {
            try
            {
                var ev = _eventService.GetEventById(id);
                if (ev == null)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = $"Event with ID {id} was not found.",
                        StatusCode = 404
                    });
                }

                return Ok(new ApiResponse<EventDetailDto>
                {
                    Success = true,
                    Message = "Event details retrieved successfully.",
                    Data = ev,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in EventsController.GetEventById ({id})", ex, nameof(EventsController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while loading event details.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Creates a new event
        /// </summary>
        [HttpPost]
        public IActionResult CreateEvent([FromBody] CreateEventRequest request)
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

                var result = _eventService.CreateEvent(request, ipAddress, currentUserName);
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
                    Data = new { newEventId = result.NewEventId },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in EventsController.CreateEvent", ex, nameof(EventsController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to create event.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Updates an existing event
        /// </summary>
        [HttpPut("{id:long}")]
        public IActionResult UpdateEvent(long id, [FromBody] UpdateEventRequest request)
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

                var result = _eventService.UpdateEvent(id, request, ipAddress, currentUserName);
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
                    Data = new { eventId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in EventsController.UpdateEvent ({id})", ex, nameof(EventsController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to update event.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Soft deletes an event
        /// </summary>
        [HttpDelete("{id:long}")]
        public IActionResult DeleteEvent(long id)
        {
            try
            {
                var currentUserName = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _eventService.DeleteEvent(id, currentUserName);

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
                    Data = new { eventId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in EventsController.DeleteEvent ({id})", ex, nameof(EventsController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to delete event.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Toggles active status of an event
        /// </summary>
        [HttpPatch("{id:long}/toggle-status")]
        public IActionResult ToggleStatus(long id)
        {
            try
            {
                var currentUserName = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _eventService.ToggleStatus(id, currentUserName);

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
                    Data = new { eventId = id, isActive = result.IsActive, status = result.Status },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in EventsController.ToggleStatus ({id})", ex, nameof(EventsController));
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
            var header = Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(header))
            {
                var ip = header.Split(',').FirstOrDefault()?.Trim();
                if (!string.IsNullOrWhiteSpace(ip))
                    return ip;
            }

            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        }
    }
}
