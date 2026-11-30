using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public interface IDirectoryService
    {
        List<DirectoryListItemDto> GetAllDirectories(string? searchText, int? categoryId, string? status);
        DirectoryDetailDto? GetDirectoryById(long businessId);
        (bool Success, string Message, long? NewBusinessId) CreateDirectory(CreateDirectoryRequest request, string ipAddress, string createdBy);
        (bool Success, string Message) UpdateDirectory(long businessId, UpdateDirectoryRequest request, string ipAddress, string updatedBy);
        (bool Success, string Message) DeleteDirectory(long businessId, string deletedBy);
        (bool Success, string Message, bool? NewStatus) ToggleDirectoryStatus(long businessId, string updatedBy);
    }
}
