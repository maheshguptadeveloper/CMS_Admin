using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.DAL.Repositories;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductDal _productDal;
        private readonly IImageStorageService _imageStorageService;
        private readonly IFileLoggerService _logger;

        public ProductService(IProductDal productDal, IImageStorageService imageStorageService, IFileLoggerService logger)
        {
            _productDal = productDal;
            _imageStorageService = imageStorageService;
            _logger = logger;
        }

        public List<ProductListItemDto> GetAllProducts(string? searchText, int? categoryId, string? status)
        {
            return _productDal.GetAllProducts(searchText, categoryId, status);
        }

        public ProductDetailDto? GetProductById(long productId)
        {
            return _productDal.GetProductById(productId);
        }

        public (bool Success, string Message, long? NewProductId) CreateProduct(CreateProductRequest request, string ipAddress, string createdBy)
        {
            if (string.IsNullOrWhiteSpace(request.ProductName) || request.ProductName.Trim().Length < 2)
                return (false, "Product Name must be at least 2 characters.", null);

            if (string.IsNullOrWhiteSpace(request.ProductCode) || request.ProductCode.Trim().Length < 2)
                return (false, "Product Code must be at least 2 characters.", null);

            if (request.CategoryId <= 0)
                return (false, "Valid Category is required.", null);

            if (request.Price < 0)
                return (false, "Price cannot be negative.", null);

            if (request.DiscountPrice.HasValue && request.DiscountPrice.Value > request.Price)
                return (false, "Discount Price cannot be greater than regular Price.", null);

            try
            {
                if (!string.IsNullOrWhiteSpace(request.ImageUrl))
                {
                    request.ImageUrl = _imageStorageService.SaveBase64Image(request.ImageUrl, "products") ?? request.ImageUrl;
                }

                var newProductId = _productDal.CreateProduct(request, ipAddress, createdBy);
                _logger.LogInformation($"Product '{request.ProductName}' (ID: {newProductId}) created successfully by {createdBy}.", nameof(ProductService));
                return (true, "Product created successfully.", newProductId);
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error creating product '{request.ProductName}'", ex, nameof(ProductService));
                return (false, ex.Message, null);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error creating product '{request.ProductName}'", ex, nameof(ProductService));
                return (false, "Failed to create product. Please check server logs.", null);
            }
        }

        public (bool Success, string Message) UpdateProduct(long productId, UpdateProductRequest request, string ipAddress, string updatedBy)
        {
            if (productId <= 0)
                return (false, "Invalid Product ID.");

            if (string.IsNullOrWhiteSpace(request.ProductName) || request.ProductName.Trim().Length < 2)
                return (false, "Product Name must be at least 2 characters.");

            if (string.IsNullOrWhiteSpace(request.ProductCode) || request.ProductCode.Trim().Length < 2)
                return (false, "Product Code must be at least 2 characters.");

            if (request.CategoryId <= 0)
                return (false, "Valid Category is required.");

            if (request.Price < 0)
                return (false, "Price cannot be negative.");

            if (request.DiscountPrice.HasValue && request.DiscountPrice.Value > request.Price)
                return (false, "Discount Price cannot be greater than regular Price.");

            try
            {
                if (!string.IsNullOrWhiteSpace(request.ImageUrl))
                {
                    request.ImageUrl = _imageStorageService.SaveBase64Image(request.ImageUrl, "products") ?? request.ImageUrl;
                }

                var success = _productDal.UpdateProduct(productId, request, ipAddress, updatedBy);
                if (success)
                {
                    _logger.LogInformation($"Product ID {productId} ('{request.ProductName}') updated successfully by {updatedBy}.", nameof(ProductService));
                    return (true, "Product updated successfully.");
                }

                return (false, "Product not found or no changes made.");
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error updating product ID {productId}", ex, nameof(ProductService));
                return (false, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error updating product ID {productId}", ex, nameof(ProductService));
                return (false, "Failed to update product. Please check server logs.");
            }
        }

        public (bool Success, string Message) DeleteProduct(long productId, string deletedBy)
        {
            if (productId <= 0)
                return (false, "Invalid Product ID.");

            try
            {
                var success = _productDal.DeleteProduct(productId, deletedBy);
                if (success)
                {
                    _logger.LogInformation($"Product ID {productId} deleted successfully by {deletedBy}.", nameof(ProductService));
                    return (true, "Product deleted successfully.");
                }

                return (false, "Product not found or already deleted.");
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error deleting product ID {productId}", ex, nameof(ProductService));
                return (false, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error deleting product ID {productId}", ex, nameof(ProductService));
                return (false, "Failed to delete product. Please check server logs.");
            }
        }

        public (bool Success, string Message, bool? NewStatus) ToggleProductStatus(long productId, string updatedBy)
        {
            if (productId <= 0)
                return (false, "Invalid Product ID.", null);

            try
            {
                var newStatus = _productDal.ToggleProductStatus(productId, updatedBy);
                if (newStatus.HasValue)
                {
                    _logger.LogInformation($"Product ID {productId} status changed to {(newStatus.Value ? "Active" : "Inactive")} by {updatedBy}.", nameof(ProductService));
                    return (true, $"Product is now {(newStatus.Value ? "Active" : "Inactive")}.", newStatus);
                }

                return (false, "Product not found.", null);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error toggling status for product ID {productId}", ex, nameof(ProductService));
                return (false, "Failed to toggle status.", null);
            }
        }
    }
}
