using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public interface IMediaService
    {
        List<MediaCategoryDto> GetAllCategories();
        List<MediaListItemDto> GetAllMedia(string? searchText, string? fileType, string? category, string? status);
        MediaDetailDto? GetMediaById(long mediaId);
        (bool Success, string Message, long? NewMediaId) CreateMedia(CreateMediaRequest request, string ipAddress, string createdBy);
        (bool Success, string Message) UpdateMedia(long mediaId, UpdateMediaRequest request, string ipAddress, string updatedBy);
        (bool Success, string Message) DeleteMedia(long mediaId, string deletedBy);
        (bool Success, string Message, bool IsActive, string Status) ToggleStatus(long mediaId, string updatedBy);
    }
}
