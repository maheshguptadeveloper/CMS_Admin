using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public interface IAlbumDal
    {
        List<AlbumListItemDto> GetAllAlbums(string? searchText, string? language, string? status);
        AlbumDetailDto? GetAlbumById(long albumId);
        long CreateAlbum(CreateAlbumRequest request, string ipAddress, string createdBy);
        bool UpdateAlbum(long albumId, UpdateAlbumRequest request, string ipAddress, string updatedBy);
        bool DeleteAlbum(long albumId, string deletedBy);
        (bool Success, bool IsActive, string Status) ToggleStatus(long albumId, string updatedBy);
        (bool Success, bool Featured) ToggleFeatured(long albumId, string updatedBy);
    }
}
