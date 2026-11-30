using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public interface IMediaDal
    {
        List<MediaCategoryDto> GetAllCategories();
        List<MediaListItemDto> GetAllMedia(string? searchText, string? fileType, string? category, string? status);
        MediaDetailDto? GetMediaById(long mediaId);
        long CreateMedia(CreateMediaRequest request, string ipAddress, string createdBy);
        bool UpdateMedia(long mediaId, UpdateMediaRequest request, string ipAddress, string updatedBy);
        bool DeleteMedia(long mediaId, string deletedBy);
        (bool Success, bool IsActive, string Status) ToggleStatus(long mediaId, string updatedBy);
    }
}
