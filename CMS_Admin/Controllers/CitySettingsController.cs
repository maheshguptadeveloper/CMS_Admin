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
    public class CitySettingsController : ControllerBase
    {
        private readonly IPublicPortalService _portalService;
        private readonly IFileLoggerService _logger;

        public CitySettingsController(IPublicPortalService portalService, IFileLoggerService logger)
        {
            _portalService = portalService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll()  // Adding comment jhgjhghj
        {
            try
            {
                var list = _portalService.GetAllCitySettings();
                return Ok(new ApiResponse<List<CitySettingDto>>
                {
                    Success = true,
                    Message = "City settings retrieved successfully.",
                    Data = list,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in CitySettingsController.GetAll", ex, nameof(CitySettingsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load city settings.", StatusCode = 500 });
            }
        }

        [HttpPut]
        [HttpPost]
        public IActionResult Update([FromBody] UpdateCitySettingRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Validation failed.", StatusCode = 400 });

            try
            {
                var result = _portalService.SaveCitySetting(request);
                if (!result.Success)
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { key = request.SettingKey },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in CitySettingsController.Update ({request.SettingKey})", ex, nameof(CitySettingsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to update city setting.", StatusCode = 500 });
            }
        }
    }
}
