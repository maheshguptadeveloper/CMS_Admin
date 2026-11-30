using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public interface IBannerService
    {
        List<BannerListItemDto> GetAllBanners(string? searchText, string? status);
        BannerDetailDto? GetBannerById(long bannerId);
        (bool Success, string Message, long? NewBannerId) CreateBanner(CreateBannerRequest request, string ipAddress, string createdBy);
        (bool Success, string Message) UpdateBanner(long bannerId, UpdateBannerRequest request, string ipAddress, string updatedBy);
        (bool Success, string Message) DeleteBanner(long bannerId, string deletedBy);
        (bool Success, string Message, bool? NewStatus) ToggleBannerStatus(long bannerId, string updatedBy);
    }
}
