using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.BAL.Services;
using CMS_Admin.Models;

namespace CMS_Admin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;
        private readonly IFileLoggerService _logger;

        public DashboardController(IDashboardService dashboardService, IFileLoggerService logger)   // Hi I am mahesh Gupta
        {
            _dashboardService = dashboardService;
            _logger = logger;
        }
        // Adding changes
        [HttpGet]
        [HttpGet("summary")]
        [Authorize]
        public IActionResult GetSummary()// this method  for Get Summary
        {
            try
            {
                var summary = _dashboardService.GetSummary();
                return Ok(new ApiResponse<DashboardSummaryDto>
                {
                    Success = true,
                    Message = "Dashboard summary retrieved successfully.",// Adding changes for commit
                    Data = summary,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in DashboardController.GetSummary", ex, nameof(DashboardController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Internal server error occurred while retrieving dashboard summary: " + ex.Message,
                    Data = null,
                    StatusCode = 500
                });
            }
        }
    }
}
