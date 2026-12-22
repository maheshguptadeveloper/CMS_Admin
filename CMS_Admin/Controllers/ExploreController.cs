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
    public class ExploreController : ControllerBase
    {
        private readonly IPublicPortalService _portalService;
        private readonly IFileLoggerService _logger;

        public ExploreController(IPublicPortalService portalService, IFileLoggerService logger)
        {
            _portalService = portalService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] string? search, [FromQuery] bool includeInactive = true)  // For testing Report download
        {
            try
            {
                var list = _portalService.GetAllExploreItems(isActiveOnly: !includeInactive, searchText: search);
                return Ok(new ApiResponse<List<ExploreItemDto>>
                {
                    Success = true,
                    Message = "Explore items retrieved successfully.",
                    Data = list,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in ExploreController.GetAll", ex, nameof(ExploreController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load explore items.", StatusCode = 500 });
            }
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var item = _portalService.GetExploreItemById(id);
                if (item == null)
                    return NotFound(new ApiResponse<string> { Success = false, Message = "Explore item not found.", StatusCode = 404 });

                return Ok(new ApiResponse<ExploreItemDto>
                {
                    Success = true,
                    Message = "Explore item retrieved successfully.",
                    Data = item,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in ExploreController.GetById ({id})", ex, nameof(ExploreController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load explore item.", StatusCode = 500 });
            }
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateExploreItemRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Validation failed.", StatusCode = 400 });

            try
            {
                var result = _portalService.SaveExploreItem(request);
                if (!result.Success)
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { exploreId = result.NewExploreId },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in ExploreController.Create", ex, nameof(ExploreController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to save explore item.", StatusCode = 500 });
            }
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] UpdateExploreItemRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Validation failed.", StatusCode = 400 });

            try
            {
                var result = _portalService.SaveExploreItem(request, id);
                if (!result.Success)
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { exploreId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in ExploreController.Update ({id})", ex, nameof(ExploreController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to update explore item.", StatusCode = 500 });
            }
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var result = _portalService.DeleteExploreItem(id);
                if (!result.Success)
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { exploreId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in ExploreController.Delete ({id})", ex, nameof(ExploreController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to delete explore item.", StatusCode = 500 });
            }
        }
    }
}
