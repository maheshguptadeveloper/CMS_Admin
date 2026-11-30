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
    public class EnquiriesController : ControllerBase
    {
        private readonly IEnquiryService _enquiryService;
        private readonly IFileLoggerService _logger;

        public EnquiriesController(IEnquiryService enquiryService, IFileLoggerService logger)
        {
            _enquiryService = enquiryService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize]
        public IActionResult GetAllEnquiries([FromQuery] string? search, [FromQuery] string? enquiryType, [FromQuery] string? status)
        {
            try
            {
                var enquiries = _enquiryService.GetAllEnquiries(search, enquiryType, status);
                return Ok(new ApiResponse<List<EnquiryListItemDto>>
                {
                    Success = true,
                    Message = "Enquiries retrieved successfully.",
                    Data = enquiries,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in EnquiriesController.GetAllEnquiries", ex, nameof(EnquiriesController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while loading enquiries.",
                    StatusCode = 500
                });
            }
        }

        [HttpGet("{id:long}")]
        [Authorize]
        public IActionResult GetEnquiryById(long id)
        {
            try
            {
                var enquiry = _enquiryService.GetEnquiryById(id);
                if (enquiry == null)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = $"Enquiry with ID {id} was not found.",
                        StatusCode = 404
                    });
                }

                return Ok(new ApiResponse<EnquiryDetailDto>
                {
                    Success = true,
                    Message = "Enquiry details retrieved successfully.",
                    Data = enquiry,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in EnquiriesController.GetEnquiryById ({id})", ex, nameof(EnquiriesController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while loading enquiry details.",
                    StatusCode = 500
                });
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public IActionResult CreateEnquiry([FromBody] CreateEnquiryRequest request)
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
                var result = _enquiryService.CreateEnquiry(request, ipAddress);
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
                    Message = "Your inquiry has been submitted successfully. Our team will contact you shortly.",
                    Data = new { newEnquiryId = result.NewEnquiryId },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in EnquiriesController.CreateEnquiry", ex, nameof(EnquiriesController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to submit enquiry.",
                    StatusCode = 500
                });
            }
        }

        [HttpPut("{id:long}/status")]
        [Authorize]
        public IActionResult UpdateEnquiryStatus(long id, [FromBody] UpdateEnquiryStatusRequest request)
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

                var result = _enquiryService.UpdateEnquiryStatus(id, request, ipAddress, currentUserName);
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
                    Data = new { enquiryId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in EnquiriesController.UpdateEnquiryStatus ({id})", ex, nameof(EnquiriesController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to update enquiry status.",
                    StatusCode = 500
                });
            }
        }

        [HttpDelete("{id:long}")]
        [Authorize]
        public IActionResult DeleteEnquiry(long id)
        {
            try
            {
                var currentUserName = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _enquiryService.DeleteEnquiry(id, currentUserName);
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
                _logger.LogError($"Exception in EnquiriesController.DeleteEnquiry ({id})", ex, nameof(EnquiriesController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to delete enquiry.",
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
