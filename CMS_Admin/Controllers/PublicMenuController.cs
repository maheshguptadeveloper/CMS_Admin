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
    public class PublicMenuController : ControllerBase
    {
        private readonly IPublicPortalService _portalService;
        private readonly IFileLoggerService _logger;

        public PublicMenuController(IPublicPortalService portalService, IFileLoggerService logger)
        {
            _portalService = portalService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] bool includeInactive = true)
        {
            try
            {
                var list = _portalService.GetAllMenus(isActiveOnly: !includeInactive);
                return Ok(new ApiResponse<List<PublicMenuDto>>
                {
                    Success = true,
                    Message = "Public menu items retrieved successfully.",
                    Data = list,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicMenuController.GetAll", ex, nameof(PublicMenuController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load menu items.", StatusCode = 500 });
            }
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreatePublicMenuRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Validation failed.", StatusCode = 400 });

            try
            {
                var result = _portalService.SaveMenu(request);
                if (!result.Success)
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { menuId = result.NewMenuId },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicMenuController.Create", ex, nameof(PublicMenuController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to save menu item.", StatusCode = 500 });
            }
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] UpdatePublicMenuRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Validation failed.", StatusCode = 400 });

            try
            {
                var result = _portalService.SaveMenu(request, id);
                if (!result.Success)
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { menuId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in PublicMenuController.Update ({id})", ex, nameof(PublicMenuController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to update menu item.", StatusCode = 500 });
            }
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var result = _portalService.DeleteMenu(id);
                if (!result.Success)
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { menuId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in PublicMenuController.Delete ({id})", ex, nameof(PublicMenuController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to delete menu item.", StatusCode = 500 });
            }
        }
    }
}
