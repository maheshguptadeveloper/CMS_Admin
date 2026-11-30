using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public interface ICategoryService
    {
        List<CategoryListItemDto> GetAllCategories(string? searchText, string? moduleType, string? status);
        CategoryDetailDto? GetCategoryById(int categoryId);
        (bool Success, string Message, int? NewCategoryId) CreateCategory(CreateCategoryRequest request, string ipAddress, string createdBy);
        (bool Success, string Message) UpdateCategory(int categoryId, UpdateCategoryRequest request, string ipAddress, string updatedBy);
        (bool Success, string Message) DeleteCategory(int categoryId, string deletedBy);
        (bool Success, string Message, bool? NewStatus) ToggleCategoryStatus(int categoryId, string updatedBy);
    }
}
