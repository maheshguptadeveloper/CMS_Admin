using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public interface IPublicPortalDal
    {
        // Menu
        List<PublicMenuDto> GetAllMenus(bool isActiveOnly = true);
        int SaveMenu(PublicMenuDto menu);
        bool DeleteMenu(int menuId);

        // Explore
        List<ExploreItemDto> GetAllExploreItems(bool isActiveOnly = true, string? searchText = null);
        ExploreItemDto? GetExploreItemById(int exploreId);
        int SaveExploreItem(ExploreItemDto item);
        bool DeleteExploreItem(int exploreId);

        // Transport
        List<TransportDto> GetAllTransport(bool isActiveOnly = true, string? category = null);
        TransportDto? GetTransportById(int transportId);
        int SaveTransport(TransportDto transport);
        bool DeleteTransport(int transportId);

        // City Settings
        List<CitySettingDto> GetAllCitySettings();
        CitySettingDto? GetCitySettingByKey(string key);
        void SaveCitySetting(string key, string valueEn, string? valueHi, string category);

        // Home Sections
        List<HomeSectionDto> GetAllHomeSections(bool isActiveOnly = true);
        int SaveHomeSection(HomeSectionDto section);
    }
}
