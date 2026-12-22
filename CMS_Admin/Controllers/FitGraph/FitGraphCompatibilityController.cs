using System;
using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.BAL.Services.FitGraph;
using CMS_Admin.Models;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.Controllers.FitGraph
{
    [ApiController]
    [Route("api/fitgraph/compatibility")]
    public class FitGraphCompatibilityController : ControllerBase
    {
        private readonly ICompatibilityService _compatService;
        private readonly IFileLoggerService _logger;

        public FitGraphCompatibilityController(ICompatibilityService compatService, IFileLoggerService logger)
        {
            _compatService = compatService;
            _logger = logger;
        }

        [HttpGet("connection-types")]
        [AllowAnonymous]
        public IActionResult GetConnectionTypes()
        {
            var list = _compatService.GetConnectionTypes();
            return Ok(new ApiResponse<List<CompatibilityConnectionTypeDto>> { Success = true, Message = "Connection types retrieved.", Data = list, StatusCode = 200 });
        }

        [HttpGet("owned-products")]
        [Authorize(Roles = "Customer")]
        public IActionResult GetOwnedProducts()
        {
            var cid = GetCustomerId();
            if (!cid.HasValue) return Unauthorized(new ApiResponse<string> { Success = false, Message = "Customer login required.", StatusCode = 401 });

            var list = _compatService.GetOwnedProducts(cid.Value);
            return Ok(new ApiResponse<List<CustomerOwnedProductDto>> { Success = true, Message = "Owned products retrieved.", Data = list, StatusCode = 200 });
        }

        [HttpPost("owned-products")]
        [Authorize(Roles = "Customer")]
        public IActionResult RegisterOwnedProduct([FromBody] RegisterOwnedProductRequest request)
        {
            var cid = GetCustomerId();
            if (!cid.HasValue) return Unauthorized(new ApiResponse<string> { Success = false, Message = "Customer login required.", StatusCode = 401 });

            if (!request.ProductId.HasValue && string.IsNullOrWhiteSpace(request.CustomProductName))
            {
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Select a catalogue product or enter a product name.", StatusCode = 400 });
            }

            var newId = _compatService.RegisterOwnedProduct(cid.Value, request);
            return Ok(new ApiResponse<long> { Success = true, Message = "Product registered to your ecosystem.", Data = newId, StatusCode = 200 });
        }

        [HttpDelete("owned-products/{id:long}")]
        [Authorize(Roles = "Customer")]
        public IActionResult DeleteOwnedProduct(long id)
        {
            var cid = GetCustomerId();
            if (!cid.HasValue) return Unauthorized(new ApiResponse<string> { Success = false, Message = "Customer login required.", StatusCode = 401 });

            var deleted = _compatService.DeleteOwnedProduct(id, cid.Value);
            if (!deleted)
            {
                return NotFound(new ApiResponse<string> { Success = false, Message = "Owned product not found for this account.", StatusCode = 404 });
            }
            return Ok(new ApiResponse<string> { Success = true, Message = "Product removed.", StatusCode = 200 });
        }

        [HttpPost("check")]
        [AllowAnonymous]
        public IActionResult CheckCompatibility([FromBody] CompatibilityCheckRequest request)
        {
            try
            {
                var result = _compatService.EvaluateCompatibility(request, GetCustomerId());
                return Ok(new ApiResponse<CompatibilityCheckResponseDto> { Success = true, Message = "Compatibility check completed.", Data = result, StatusCode = 200 });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in FitGraphCompatibilityController.CheckCompatibility", ex, nameof(FitGraphCompatibilityController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to run compatibility check.", StatusCode = 500 });
            }
        }

        [HttpPost("ask")]
        [AllowAnonymous]
        public IActionResult AskCompatibility([FromBody] CompatibilityAskRequest request)
        {
            var result = _compatService.AskAboutCompatibility(request);
            return Ok(new ApiResponse<ProductAskAIResponse> { Success = true, Message = "Compatibility answer generated.", Data = result, StatusCode = 200 });
        }

        [HttpGet("compatible-products/{productId:long}")]
        [AllowAnonymous]
        public IActionResult FindCompatibleProducts(long productId)
        {
            var list = _compatService.FindVerifiedCompatible(productId);
            return Ok(new ApiResponse<List<CompatibleProductRecommendationDto>> { Success = true, Message = "Verified compatible products retrieved.", Data = list, StatusCode = 200 });
        }

        [HttpGet("history")]
        [Authorize(Roles = "Customer")]
        public IActionResult GetHistory()
        {
            var cid = GetCustomerId();
            if (!cid.HasValue) return Unauthorized(new ApiResponse<string> { Success = false, Message = "Customer login required.", StatusCode = 401 });

            var list = _compatService.GetHistory(cid.Value);
            return Ok(new ApiResponse<List<CompatibilityHistoryDto>> { Success = true, Message = "Compatibility history retrieved.", Data = list, StatusCode = 200 });
        }

        private long? GetCustomerId()
        {
            var userType = User.FindFirst("UserType")?.Value;
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userType == "Customer" && long.TryParse(idClaim, out var cid))
            {
                return cid;
            }
            return null;
        }
    }
}
