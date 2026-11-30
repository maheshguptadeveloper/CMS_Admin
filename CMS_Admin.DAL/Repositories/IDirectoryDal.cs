using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public interface IDirectoryDal
    {
        List<DirectoryListItemDto> GetAllDirectories(string? searchText, int? categoryId, string? status);
        DirectoryDetailDto? GetDirectoryById(long businessId);
        long CreateDirectory(CreateDirectoryRequest request, string ipAddress, string createdBy);
        bool UpdateDirectory(long businessId, UpdateDirectoryRequest request, string ipAddress, string updatedBy);
        bool DeleteDirectory(long businessId, string deletedBy);
        bool? ToggleDirectoryStatus(long businessId, string updatedBy);
    }
}
