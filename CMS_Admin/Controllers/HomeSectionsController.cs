using System;
using System.Collections.Generic;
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
    public class HomeSectionsController : ControllerBase
    {
        private readonly IPublicPortalService _portalService;
        private readonly IFileLoggerService _logger;

        public HomeSectionsController(IPublicPortalService portalService, IFileLoggerService logger)
        {
            _portalService = portalService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] bool includeInactive = true)
        {
            try
            {
                var list = _portalService.GetAllHomeSections(isActiveOnly: !includeInactive);
                return Ok(new ApiResponse<List<HomeSectionDto>>
                {
                    Success = true,
                    Message = "Home sections retrieved successfully.",
                    Data = list,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in HomeSectionsController.GetAll", ex, nameof(HomeSectionsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load home sections.", StatusCode = 500 });
            }
        }

        [HttpPut]
        public IActionResult Update([FromBody] UpdateHomeSectionRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Validation failed.", StatusCode = 400 });

            try
            {
                var result = _portalService.SaveHomeSection(request);
                if (!result.Success)
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { sectionId = request.SectionId },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in HomeSectionsController.Update ({request.SectionId})", ex, nameof(HomeSectionsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to update home section.", StatusCode = 500 });
            }
        }
    }
}
