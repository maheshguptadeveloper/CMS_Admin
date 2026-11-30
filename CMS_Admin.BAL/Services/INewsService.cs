using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public interface INewsService
    {
        List<NewsCategoryDto> GetAllCategories();
        List<NewsListItemDto> GetAllNews(string? searchText, string? category, string? language, string? status);
        NewsDetailDto? GetNewsById(long newsId);
        (bool Success, string Message, long? NewNewsId) CreateNews(CreateNewsRequest request, string ipAddress, string createdBy);
        (bool Success, string Message) UpdateNews(long newsId, UpdateNewsRequest request, string ipAddress, string updatedBy);
        (bool Success, string Message) DeleteNews(long newsId, string deletedBy);
        (bool Success, string Message, bool IsActive, string Status) ToggleStatus(long newsId, string updatedBy);
        (bool Success, string Message, bool Featured) ToggleFeatured(long newsId, string updatedBy);
        List<NewsToolResultDto> GetLatestNewsForTool(int count);
    }
}
