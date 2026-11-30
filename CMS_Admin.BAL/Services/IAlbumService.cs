using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public interface IAlbumService
    {
        List<AlbumListItemDto> GetAllAlbums(string? searchText, string? language, string? status);
        AlbumDetailDto? GetAlbumById(long albumId);
        (bool Success, string Message, long? NewAlbumId) CreateAlbum(CreateAlbumRequest request, string ipAddress, string createdBy);
        (bool Success, string Message) UpdateAlbum(long albumId, UpdateAlbumRequest request, string ipAddress, string updatedBy);
        (bool Success, string Message) DeleteAlbum(long albumId, string deletedBy);
        (bool Success, string Message, bool IsActive, string Status) ToggleStatus(long albumId, string updatedBy);
        (bool Success, string Message, bool Featured) ToggleFeatured(long albumId, string updatedBy);
    }
}
