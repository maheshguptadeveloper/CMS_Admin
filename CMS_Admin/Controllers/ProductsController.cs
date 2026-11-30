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
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IImageStorageService _imageStorageService;
        private readonly IFileLoggerService _logger;

        public ProductsController(IProductService productService, IImageStorageService imageStorageService, IFileLoggerService logger)
        {
            _productService = productService;
            _imageStorageService = imageStorageService;
            _logger = logger;
        }

        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadProductImage([FromForm] IFormFile file)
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
                    Message = "Product image must be smaller than 5 MB.",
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

                var relativeUrl = _imageStorageService.SaveBase64Image(base64, "products");
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Product image uploaded successfully.",
                    Data = new { imageUrl = relativeUrl },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in ProductsController.UploadProductImage", ex, nameof(ProductsController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to upload product image.",
                    StatusCode = 500
                });
            }
        }

        [HttpGet]
        public IActionResult GetAllProducts([FromQuery] string? search, [FromQuery] int? categoryId, [FromQuery] string? status)
        {
            try
            {
                var products = _productService.GetAllProducts(search, categoryId, status);
                return Ok(new ApiResponse<List<ProductListItemDto>>
                {
                    Success = true,
                    Message = "Products retrieved successfully.",
                    Data = products,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in ProductsController.GetAllProducts", ex, nameof(ProductsController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while loading products.",
                    StatusCode = 500
                });
            }
        }

        [HttpGet("{id:long}")]
        public IActionResult GetProductById(long id)
        {
            try
            {
                var product = _productService.GetProductById(id);
                if (product == null)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = $"Product with ID {id} was not found.",
                        StatusCode = 404
                    });
                }

                return Ok(new ApiResponse<ProductDetailDto>
                {
                    Success = true,
                    Message = "Product details retrieved successfully.",
                    Data = product,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in ProductsController.GetProductById ({id})", ex, nameof(ProductsController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while loading product details.",
                    StatusCode = 500
                });
            }
        }

        [HttpPost]
        public IActionResult CreateProduct([FromBody] CreateProductRequest request)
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

                var result = _productService.CreateProduct(request, ipAddress, currentUserName);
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
                    Data = new { newProductId = result.NewProductId },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in ProductsController.CreateProduct", ex, nameof(ProductsController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to create product.",
                    StatusCode = 500
                });
            }
        }

        [HttpPut("{id:long}")]
        public IActionResult UpdateProduct(long id, [FromBody] UpdateProductRequest request)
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

                var result = _productService.UpdateProduct(id, request, ipAddress, currentUserName);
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
                    Data = new { productId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in ProductsController.UpdateProduct ({id})", ex, nameof(ProductsController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to update product.",
                    StatusCode = 500
                });
            }
        }

        [HttpDelete("{id:long}")]
        public IActionResult DeleteProduct(long id)
        {
            try
            {
                var currentUserName = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _productService.DeleteProduct(id, currentUserName);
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
                _logger.LogError($"Exception in ProductsController.DeleteProduct ({id})", ex, nameof(ProductsController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to delete product.",
                    StatusCode = 500
                });
            }
        }

        [HttpPatch("{id:long}/toggle-status")]
        public IActionResult ToggleProductStatus(long id)
        {
            try
            {
                var currentUserName = User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
                var result = _productService.ToggleProductStatus(id, currentUserName);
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
                    Data = new { isActive = result.NewStatus },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in ProductsController.ToggleProductStatus ({id})", ex, nameof(ProductsController));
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
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            if (string.IsNullOrWhiteSpace(ip) || ip == "::1") return "127.0.0.1";
            return ip;
        }
    }
}
