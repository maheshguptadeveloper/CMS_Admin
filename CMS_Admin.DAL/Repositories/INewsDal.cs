using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public interface INewsDal
    {
        List<NewsCategoryDto> GetAllCategories();
        List<NewsListItemDto> GetAllNews(string? searchText, string? category, string? language, string? status);
        NewsDetailDto? GetNewsById(long newsId);
        long CreateNews(CreateNewsRequest request, string ipAddress, string createdBy);
        bool UpdateNews(long newsId, UpdateNewsRequest request, string ipAddress, string updatedBy);
        bool DeleteNews(long newsId, string deletedBy);
        (bool Success, bool IsActive, string Status) ToggleStatus(long newsId, string updatedBy);
        (bool Success, bool Featured) ToggleFeatured(long newsId, string updatedBy);
    }
}
