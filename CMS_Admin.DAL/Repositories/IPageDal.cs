using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public interface IPageDal
    {
        List<PageListItemDto> GetAllPages(string? searchText, string? language, string? status);
        PageDetailDto? GetPageById(long pageId);
        long CreatePage(CreatePageRequest request, string ipAddress, string createdBy);
        bool UpdatePage(long pageId, UpdatePageRequest request, string ipAddress, string updatedBy);
        bool DeletePage(long pageId, string deletedBy);
        (bool Success, bool IsActive, string Status) ToggleStatus(long pageId, string updatedBy);
        (bool Success, bool Featured) ToggleFeatured(long pageId, string updatedBy);
    }
}
