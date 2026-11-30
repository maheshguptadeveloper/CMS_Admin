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
    public class TransportController : ControllerBase
    {
        private readonly IPublicPortalService _portalService;
        private readonly IFileLoggerService _logger;

        public TransportController(IPublicPortalService portalService, IFileLoggerService logger)
        {
            _portalService = portalService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] string? category, [FromQuery] bool includeInactive = true)
        {
            try
            {
                var list = _portalService.GetAllTransport(isActiveOnly: !includeInactive, category: category);
                return Ok(new ApiResponse<List<TransportDto>>
                {
                    Success = true,
                    Message = "Transport items retrieved successfully.",
                    Data = list,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in TransportController.GetAll", ex, nameof(TransportController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load transport items.", StatusCode = 500 });
            }
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var item = _portalService.GetTransportById(id);
                if (item == null)
                    return NotFound(new ApiResponse<string> { Success = false, Message = "Transport item not found.", StatusCode = 404 });

                return Ok(new ApiResponse<TransportDto>
                {
                    Success = true,
                    Message = "Transport item retrieved successfully.",
                    Data = item,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in TransportController.GetById ({id})", ex, nameof(TransportController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load transport item.", StatusCode = 500 });
            }
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateTransportRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Validation failed.", StatusCode = 400 });

            try
            {
                var result = _portalService.SaveTransport(request);
                if (!result.Success)
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { transportId = result.NewTransportId },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in TransportController.Create", ex, nameof(TransportController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to save transport item.", StatusCode = 500 });
            }
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] UpdateTransportRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Validation failed.", StatusCode = 400 });

            try
            {
                var result = _portalService.SaveTransport(request, id);
                if (!result.Success)
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { transportId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in TransportController.Update ({id})", ex, nameof(TransportController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to update transport item.", StatusCode = 500 });
            }
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var result = _portalService.DeleteTransport(id);
                if (!result.Success)
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { transportId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in TransportController.Delete ({id})", ex, nameof(TransportController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to delete transport item.", StatusCode = 500 });
            }
        }
    }
}
