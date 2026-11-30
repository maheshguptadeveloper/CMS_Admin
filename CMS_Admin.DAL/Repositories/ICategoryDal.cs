using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public interface ICategoryDal
    {
        List<CategoryListItemDto> GetAllCategories(string? searchText, string? moduleType, string? status);
        CategoryDetailDto? GetCategoryById(int categoryId);
        int CreateCategory(CreateCategoryRequest request, string ipAddress, string createdBy);
        bool UpdateCategory(int categoryId, UpdateCategoryRequest request, string ipAddress, string updatedBy);
        bool DeleteCategory(int categoryId, string deletedBy);
        bool? ToggleCategoryStatus(int categoryId, string updatedBy);
    }
}
