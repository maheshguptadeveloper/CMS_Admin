using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.DAL.Repositories;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryDal _categoryDal;
        private readonly IImageStorageService _imageStorageService;
        private readonly IFileLoggerService _logger;

        public CategoryService(ICategoryDal categoryDal, IImageStorageService imageStorageService, IFileLoggerService logger)
        {
            _categoryDal = categoryDal;
            _imageStorageService = imageStorageService;
            _logger = logger;
        }

        public List<CategoryListItemDto> GetAllCategories(string? searchText, string? moduleType, string? status)
        {
            return _categoryDal.GetAllCategories(searchText, moduleType, status);
        }

        public CategoryDetailDto? GetCategoryById(int categoryId)
        {
            return _categoryDal.GetCategoryById(categoryId);
        }

        public (bool Success, string Message, int? NewCategoryId) CreateCategory(CreateCategoryRequest request, string ipAddress, string createdBy)
        {
            if (string.IsNullOrWhiteSpace(request.CategoryName) || request.CategoryName.Trim().Length < 2)
                return (false, "Category Name must be at least 2 characters.", null);

            if (string.IsNullOrWhiteSpace(request.CategoryCode) || request.CategoryCode.Trim().Length < 2)
                return (false, "Category Code must be at least 2 characters.", null);

            try
            {
                if (!string.IsNullOrWhiteSpace(request.ImageUrl))
                {
                    request.ImageUrl = _imageStorageService.SaveBase64Image(request.ImageUrl, "categories") ?? request.ImageUrl;
                }

                var newCategoryId = _categoryDal.CreateCategory(request, ipAddress, createdBy);
                _logger.LogInformation($"Category '{request.CategoryName}' (ID: {newCategoryId}) created successfully by {createdBy}.", nameof(CategoryService));
                return (true, "Category created successfully.", newCategoryId);
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error creating category '{request.CategoryName}'", ex, nameof(CategoryService));
                return (false, ex.Message, null);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error creating category '{request.CategoryName}'", ex, nameof(CategoryService));
                return (false, "Failed to create category. Please check server logs.", null);
            }
        }

        public (bool Success, string Message) UpdateCategory(int categoryId, UpdateCategoryRequest request, string ipAddress, string updatedBy)
        {
            if (categoryId <= 0)
                return (false, "Invalid Category ID.");

            if (string.IsNullOrWhiteSpace(request.CategoryName) || request.CategoryName.Trim().Length < 2)
                return (false, "Category Name must be at least 2 characters.");

            if (string.IsNullOrWhiteSpace(request.CategoryCode) || request.CategoryCode.Trim().Length < 2)
                return (false, "Category Code must be at least 2 characters.");

            try
            {
                if (!string.IsNullOrWhiteSpace(request.ImageUrl))
                {
                    request.ImageUrl = _imageStorageService.SaveBase64Image(request.ImageUrl, "categories") ?? request.ImageUrl;
                }

                var success = _categoryDal.UpdateCategory(categoryId, request, ipAddress, updatedBy);
                if (success)
                {
                    _logger.LogInformation($"Category ID {categoryId} ('{request.CategoryName}') updated successfully by {updatedBy}.", nameof(CategoryService));
                    return (true, "Category updated successfully.");
                }

                return (false, "Category not found or no changes made.");
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error updating category ID {categoryId}", ex, nameof(CategoryService));
                return (false, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error updating category ID {categoryId}", ex, nameof(CategoryService));
                return (false, "Failed to update category. Please check server logs.");
            }
        }

        public (bool Success, string Message) DeleteCategory(int categoryId, string deletedBy)
        {
            if (categoryId <= 0)
                return (false, "Invalid Category ID.");

            try
            {
                var success = _categoryDal.DeleteCategory(categoryId, deletedBy);
                if (success)
                {
                    _logger.LogInformation($"Category ID {categoryId} deleted successfully by {deletedBy}.", nameof(CategoryService));
                    return (true, "Category deleted successfully.");
                }

                return (false, "Category not found or already deleted.");
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error deleting category ID {categoryId}", ex, nameof(CategoryService));
                return (false, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error deleting category ID {categoryId}", ex, nameof(CategoryService));
                return (false, "Failed to delete category. Please check server logs.");
            }
        }

        public (bool Success, string Message, bool? NewStatus) ToggleCategoryStatus(int categoryId, string updatedBy)
        {
            if (categoryId <= 0)
                return (false, "Invalid Category ID.", null);

            try
            {
                var newStatus = _categoryDal.ToggleCategoryStatus(categoryId, updatedBy);
                if (newStatus.HasValue)
                {
                    _logger.LogInformation($"Category ID {categoryId} status changed to {(newStatus.Value ? "Active" : "Inactive")} by {updatedBy}.", nameof(CategoryService));
                    return (true, $"Category is now {(newStatus.Value ? "Active" : "Inactive")}.", newStatus);
                }

                return (false, "Category not found.", null);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error toggling status for category ID {categoryId}", ex, nameof(CategoryService));
                return (false, "Failed to toggle category status.", null);
            }
        }
    }
}
