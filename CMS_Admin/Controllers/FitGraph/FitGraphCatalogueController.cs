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
    [Route("api/fitgraph/catalogue")]
    public class FitGraphCatalogueController : ControllerBase
    {
        private readonly IFitGraphCatalogueService _catalogueService;
        private readonly IFileLoggerService _logger;

        public FitGraphCatalogueController(IFitGraphCatalogueService catalogueService, IFileLoggerService logger)
        {
            _catalogueService = catalogueService;
            _logger = logger;
        }

        [HttpGet("categories")]
        [AllowAnonymous]
        public IActionResult GetCategories()
        {
            try
            {
                var categories = _catalogueService.GetCategories();
                return Ok(new ApiResponse<List<FitCategoryDto>>
                {
                    Success = true,
                    Message = "Categories retrieved.",
                    Data = categories,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in FitGraphCatalogueController.GetCategories", ex, nameof(FitGraphCatalogueController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load categories.", StatusCode = 500 });
            }
        }

        [HttpGet("brands")]
        [AllowAnonymous]
        public IActionResult GetBrands()
        {
            try
            {
                var brands = _catalogueService.GetBrands();
                return Ok(new ApiResponse<List<FitBrandDto>>
                {
                    Success = true,
                    Message = "Brands retrieved.",
                    Data = brands,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in FitGraphCatalogueController.GetBrands", ex, nameof(FitGraphCatalogueController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load brands.", StatusCode = 500 });
            }
        }

        [HttpGet("products")]
        [AllowAnonymous]
        public IActionResult SearchProducts(
            [FromQuery] string? search,
            [FromQuery] int? categoryId,
            [FromQuery] int? brandId,
            [FromQuery] string? brandIds,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] bool inStockOnly = false,
            [FromQuery] string availability = "all",
            [FromQuery] bool hasDiscount = false,
            [FromQuery] string? specKey = null,
            [FromQuery] string? specValue = null,
            [FromQuery] string sortBy = "relevance",
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 24)
        {
            try
            {
                var result = _catalogueService.SearchProducts(new FitProductSearchQuery
                {
                    Search = search,
                    CategoryId = categoryId,
                    BrandId = brandId,
                    BrandIds = brandIds,
                    MinPrice = minPrice,
                    MaxPrice = maxPrice,
                    InStockOnly = inStockOnly,
                    Availability = availability,
                    HasDiscount = hasDiscount,
                    SpecKey = specKey,
                    SpecValue = specValue,
                    SortBy = sortBy,
                    Page = page,
                    PageSize = pageSize
                });

                return Ok(new ApiResponse<FitProductSearchResultDto>
                {
                    Success = true,
                    Message = "Products retrieved.",
                    Data = result,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in FitGraphCatalogueController.SearchProducts", ex, nameof(FitGraphCatalogueController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to search products.", StatusCode = 500 });
            }
        }

        [HttpGet("products/{id:long}")]
        [AllowAnonymous]
        public IActionResult GetProductById(long id)
        {
            try
            {
                var product = _catalogueService.GetProductById(id);
                if (product == null)
                {
                    return NotFound(new ApiResponse<string> { Success = false, Message = "Product not found.", StatusCode = 404 });
                }

                return Ok(new ApiResponse<FitProductDetailDto>
                {
                    Success = true,
                    Message = "Product details retrieved.",
                    Data = product,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in FitGraphCatalogueController.GetProductById ({id})", ex, nameof(FitGraphCatalogueController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load product details.", StatusCode = 500 });
            }
        }

        [HttpGet("filters")]
        [AllowAnonymous]
        public IActionResult GetFilters([FromQuery] int? categoryId)
        {
            try
            {
                var filters = _catalogueService.GetFilters(categoryId);
                return Ok(new ApiResponse<FitCatalogueFiltersDto>
                {
                    Success = true,
                    Message = "Catalogue filters retrieved.",
                    Data = filters,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in FitGraphCatalogueController.GetFilters", ex, nameof(FitGraphCatalogueController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load filters.", StatusCode = 500 });
            }
        }

        [HttpGet("storefront-config")]
        [AllowAnonymous]
        public IActionResult GetStorefrontConfig()
        {
            try
            {
                var config = _catalogueService.GetStorefrontConfig();
                return Ok(new ApiResponse<FitStorefrontConfigDto>
                {
                    Success = true,
                    Message = "Storefront configuration retrieved.",
                    Data = config,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in FitGraphCatalogueController.GetStorefrontConfig", ex, nameof(FitGraphCatalogueController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load storefront configuration.", StatusCode = 500 });
            }
        }

        [HttpGet("products/{id:long}/compatibility")]
        [AllowAnonymous]
        public IActionResult CheckCompatibility(long id, [FromQuery] long targetProductId)
        {
            var result = _catalogueService.CheckCompatibility(id, targetProductId);
            return Ok(new ApiResponse<FitCompatibilityResultDto> { Success = true, Message = "Compatibility evaluated.", Data = result, StatusCode = 200 });
        }

        [HttpGet("products/{id:long}/alternatives")]
        [AllowAnonymous]
        public IActionResult GetAlternatives(long id)
        {
            var result = _catalogueService.GetAlternatives(id);
            return Ok(new ApiResponse<FitProductAlternativesDto> { Success = true, Message = "Alternatives retrieved.", Data = result, StatusCode = 200 });
        }

        [HttpGet("products/{id:long}/reviews")]
        [AllowAnonymous]
        public IActionResult GetReviews(long id)
        {
            var result = _catalogueService.GetReviews(id);
            return Ok(new ApiResponse<FitProductReviewSummaryDto> { Success = true, Message = "Reviews retrieved.", Data = result, StatusCode = 200 });
        }

        [HttpPost("products/{id:long}/reviews")]
        [Authorize(Roles = "Customer")]
        public IActionResult AddReview(long id, [FromBody] CreateProductReviewRequest request)
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var name = User.FindFirst(ClaimTypes.Name)?.Value ?? "Customer";
            if (!long.TryParse(idClaim, out var customerId))
            {
                return Unauthorized(new ApiResponse<string> { Success = false, Message = "Customer login required.", StatusCode = 401 });
            }

            var reviewId = _catalogueService.AddReview(id, customerId, name, request);
            return Ok(new ApiResponse<long> { Success = true, Message = "Review submitted.", Data = reviewId, StatusCode = 200 });
        }

        [HttpGet("products/{id:long}/questions")]
        [AllowAnonymous]
        public IActionResult GetQuestions(long id)
        {
            var result = _catalogueService.GetQuestions(id);
            return Ok(new ApiResponse<List<FitProductQuestionDto>> { Success = true, Message = "Questions retrieved.", Data = result, StatusCode = 200 });
        }

        [HttpPost("products/{id:long}/questions")]
        [AllowAnonymous]
        public IActionResult AddQuestion(long id, [FromBody] CreateProductQuestionRequest request)
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            long? customerId = long.TryParse(idClaim, out var cid) ? cid : null;
            var name = User.FindFirst(ClaimTypes.Name)?.Value ?? request.AskerName ?? "Guest Shopper";

            var qId = _catalogueService.AddQuestion(id, customerId, name, request.QuestionText);
            return Ok(new ApiResponse<long> { Success = true, Message = "Question submitted.", Data = qId, StatusCode = 200 });
        }

        [HttpPost("products/{id:long}/ask-ai")]
        [AllowAnonymous]
        public IActionResult AskAboutProduct(long id, [FromBody] ProductAskAIRequest request)
        {
            var result = _catalogueService.AskAboutProduct(id, request.Question);
            return Ok(new ApiResponse<ProductAskAIResponse> { Success = true, Message = "Answer generated.", Data = result, StatusCode = 200 });
        }

        [HttpPost("compare")]
        [AllowAnonymous]
        public IActionResult CompareProducts([FromBody] FitCompareRequest request)
        {
            if (request == null || request.ProductIds == null || request.ProductIds.Count == 0)
            {
                return BadRequest(new ApiResponse<string> { Success = false, Message = "At least one product ID is required.", StatusCode = 400 });
            }
            var result = _catalogueService.CompareProducts(request);
            return Ok(new ApiResponse<FitCompareResponseDto> { Success = true, Message = "Comparison generated.", Data = result, StatusCode = 200 });
        }

        [HttpPost("compare/ask")]
        [AllowAnonymous]
        public IActionResult AskAboutComparison([FromBody] FitCompareAskRequest request)
        {
            if (request == null || request.ProductIds == null || request.ProductIds.Count == 0)
            {
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Select products to compare first.", StatusCode = 400 });
            }
            var result = _catalogueService.AskAboutComparison(request);
            return Ok(new ApiResponse<ProductAskAIResponse> { Success = true, Message = "Comparison answer generated.", Data = result, StatusCode = 200 });
        }

        [HttpGet("promotions")]
        [AllowAnonymous]
        public IActionResult GetPublicOffers()
        {
            var offers = _catalogueService.GetPublicOffers();
            return Ok(new ApiResponse<StorefrontOffersDto> { Success = true, Message = "Active promotions and coupons loaded.", Data = offers, StatusCode = 200 });
        }

        [HttpPost("coupons/validate")]
        [AllowAnonymous]
        public IActionResult ValidateCoupon([FromBody] ValidateCouponRequest request)
        {
            var res = _catalogueService.ValidateCoupon(request.Code, request.OrderAmount);
            return Ok(new ApiResponse<ValidateCouponResponseDto> { Success = res.Valid, Message = res.Message, Data = res, StatusCode = 200 });
        }
    }
}
