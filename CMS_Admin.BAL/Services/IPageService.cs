using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public interface IPageService
    {
        List<PageListItemDto> GetAllPages(string? searchText, string? language, string? status);
        PageDetailDto? GetPageById(long pageId);
        (bool Success, string Message, long? NewPageId) CreatePage(CreatePageRequest request, string ipAddress, string createdBy);
        (bool Success, string Message) UpdatePage(long pageId, UpdatePageRequest request, string ipAddress, string updatedBy);
        (bool Success, string Message) DeletePage(long pageId, string deletedBy);
        (bool Success, string Message, bool IsActive, string Status) ToggleStatus(long pageId, string updatedBy);
        (bool Success, string Message, bool Featured) ToggleFeatured(long pageId, string updatedBy);
    }
}
