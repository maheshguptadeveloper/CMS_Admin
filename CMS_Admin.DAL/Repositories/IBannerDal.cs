using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public interface IBannerDal
    {
        List<BannerListItemDto> GetAllBanners(string? searchText, string? status);
        BannerDetailDto? GetBannerById(long bannerId);
        long CreateBanner(CreateBannerRequest request, string ipAddress, string createdBy);
        bool UpdateBanner(long bannerId, UpdateBannerRequest request, string ipAddress, string updatedBy);
        bool DeleteBanner(long bannerId, string deletedBy);
        bool? ToggleBannerStatus(long bannerId, string updatedBy);
    }
}
