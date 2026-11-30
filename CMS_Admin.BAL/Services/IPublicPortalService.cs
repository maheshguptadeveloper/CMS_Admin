using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public interface IPublicPortalService
    {
        // Public Dynamic Tree Menu
        List<PublicMenuDto> GetPublicMenuTree();
        List<PublicMenuDto> GetAllMenus(bool isActiveOnly = false);
        (bool Success, string Message, int? NewMenuId) SaveMenu(CreatePublicMenuRequest request, int menuId = 0);
        (bool Success, string Message) DeleteMenu(int menuId);

        // Explore Places
        List<ExploreItemDto> GetAllExploreItems(bool isActiveOnly = true, string? searchText = null);
        ExploreItemDto? GetExploreItemById(int exploreId);
        (bool Success, string Message, int? NewExploreId) SaveExploreItem(CreateExploreItemRequest request, int exploreId = 0);
        (bool Success, string Message) DeleteExploreItem(int exploreId);

        // Transport
        List<TransportDto> GetAllTransport(bool isActiveOnly = true, string? category = null);
        TransportDto? GetTransportById(int transportId);
        (bool Success, string Message, int? NewTransportId) SaveTransport(CreateTransportRequest request, int transportId = 0);
        (bool Success, string Message) DeleteTransport(int transportId);

        // City Settings & Stats
        object GetPublicCityInfo();
        List<CitySettingDto> GetAllCitySettings();
        (bool Success, string Message) SaveCitySetting(UpdateCitySettingRequest request);

        // Home Sections
        List<HomeSectionDto> GetAllHomeSections(bool isActiveOnly = true);
        (bool Success, string Message) SaveHomeSection(UpdateHomeSectionRequest request);
    }
}
