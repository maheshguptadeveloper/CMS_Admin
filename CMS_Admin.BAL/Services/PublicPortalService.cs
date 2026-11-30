using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.DAL.Repositories;
using CMS_Admin.Models;
using CMS_Admin.MultiTenancy.Context;

namespace CMS_Admin.BAL.Services
{
    public class PublicPortalService : IPublicPortalService
    {
        private readonly IPublicPortalDal _dal;
        private readonly IImageStorageService _imageStorage;
        private readonly IFileLoggerService _logger;
        private readonly ITenantContextAccessor _tenantAccessor;

        public PublicPortalService(
            IPublicPortalDal dal, 
            IImageStorageService imageStorage, 
            IFileLoggerService logger,
            ITenantContextAccessor tenantAccessor)
        {
            _dal = dal;
            _imageStorage = imageStorage;
            _logger = logger;
            _tenantAccessor = tenantAccessor;
        }

        // ==========================================
        // 1. MENU
        // ==========================================
        public List<PublicMenuDto> GetPublicMenuTree()
        {
            try
            {
                var flatList = _dal.GetAllMenus(isActiveOnly: true);
                var rootItems = flatList.Where(m => m.ParentMenuId == null || m.ParentMenuId == 0).OrderBy(m => m.DisplayOrder).ToList();

                foreach (var root in rootItems)
                {
                    root.Children = flatList.Where(m => m.ParentMenuId == root.MenuId).OrderBy(m => m.DisplayOrder).ToList();
                }

                return rootItems;
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicPortalService.GetPublicMenuTree", ex, nameof(PublicPortalService));
                return new List<PublicMenuDto>();
            }
        }

        public List<PublicMenuDto> GetAllMenus(bool isActiveOnly = false)
        {
            try
            {
                return _dal.GetAllMenus(isActiveOnly);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicPortalService.GetAllMenus", ex, nameof(PublicPortalService));
                return new List<PublicMenuDto>();
            }
        }

        public (bool Success, string Message, int? NewMenuId) SaveMenu(CreatePublicMenuRequest request, int menuId = 0)
        {
            if (string.IsNullOrWhiteSpace(request.TitleEn))
                return (false, "English Title is required.", null);

            if (string.IsNullOrWhiteSpace(request.RouteOrUrl))
                return (false, "Route or URL is required.", null);

            try
            {
                var dto = new PublicMenuDto
                {
                    MenuId = menuId,
                    TitleEn = request.TitleEn.Trim(),
                    TitleHi = string.IsNullOrWhiteSpace(request.TitleHi) ? request.TitleEn.Trim() : request.TitleHi.Trim(),
                    RouteOrUrl = request.RouteOrUrl.Trim(),
                    ParentMenuId = request.ParentMenuId,
                    DisplayOrder = request.DisplayOrder,
                    IsActive = request.IsActive,
                    IsPublished = request.IsPublished,
                    Target = string.IsNullOrWhiteSpace(request.Target) ? "_self" : request.Target.Trim(),
                    IsSystem = request.IsSystem,
                    ModuleType = string.IsNullOrWhiteSpace(request.ModuleType) ? "CUSTOM" : request.ModuleType.Trim(),
                    Icon = string.IsNullOrWhiteSpace(request.Icon) ? null : request.Icon.Trim(),
                    PageId = request.PageId
                };

                var savedId = _dal.SaveMenu(dto);
                return (true, "Menu saved successfully.", savedId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception saving menu '{request.TitleEn}'", ex, nameof(PublicPortalService));
                return (false, ex.Message, null);
            }
        }

        public (bool Success, string Message) DeleteMenu(int menuId)
        {
            try
            {
                _dal.DeleteMenu(menuId);
                return (true, "Menu deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception deleting menu ({menuId})", ex, nameof(PublicPortalService));
                return (false, ex.Message);
            }
        }

        // ==========================================
        // 2. EXPLORE
        // ==========================================
        public List<ExploreItemDto> GetAllExploreItems(bool isActiveOnly = true, string? searchText = null)
        {
            try
            {
                return _dal.GetAllExploreItems(isActiveOnly, searchText);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicPortalService.GetAllExploreItems", ex, nameof(PublicPortalService));
                return new List<ExploreItemDto>();
            }
        }

        public ExploreItemDto? GetExploreItemById(int exploreId)
        {
            try
            {
                return _dal.GetExploreItemById(exploreId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in PublicPortalService.GetExploreItemById ({exploreId})", ex, nameof(PublicPortalService));
                return null;
            }
        }

        public (bool Success, string Message, int? NewExploreId) SaveExploreItem(CreateExploreItemRequest request, int exploreId = 0)
        {
            if (string.IsNullOrWhiteSpace(request.TitleEn))
                return (false, "English Title is required.", null);

            if (string.IsNullOrWhiteSpace(request.LocationEn))
                return (false, "Location is required.", null);

            try
            {
                // Save image if base64 data URI
                if (!string.IsNullOrWhiteSpace(request.Image) && request.Image.StartsWith("data:image"))
                {
                    request.Image = _imageStorage.SaveBase64Image(request.Image, "explore") ?? request.Image;
                }

                var slug = string.IsNullOrWhiteSpace(request.Slug) 
                    ? request.TitleEn.ToLower().Replace(" ", "-").Replace("&", "and") 
                    : request.Slug.Trim().ToLower();

                var dto = new ExploreItemDto
                {
                    ExploreId = exploreId,
                    Slug = slug,
                    TitleEn = request.TitleEn.Trim(),
                    TitleHi = request.TitleHi?.Trim(),
                    CategoryLabelEn = request.CategoryLabelEn.Trim(),
                    CategoryLabelHi = request.CategoryLabelHi?.Trim(),
                    LocationEn = request.LocationEn.Trim(),
                    LocationHi = request.LocationHi?.Trim(),
                    SummaryEn = request.SummaryEn.Trim(),
                    SummaryHi = request.SummaryHi?.Trim(),
                    HistoryEn = request.HistoryEn,
                    HistoryHi = request.HistoryHi,
                    Image = request.Image.Trim(),
                    OfficialLink = request.OfficialLink?.Trim(),
                    DisplayOrder = request.DisplayOrder,
                    IsActive = request.IsActive
                };

                var savedId = _dal.SaveExploreItem(dto);
                return (true, "Explore item saved successfully.", savedId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception saving explore item '{request.TitleEn}'", ex, nameof(PublicPortalService));
                return (false, ex.Message, null);
            }
        }

        public (bool Success, string Message) DeleteExploreItem(int exploreId)
        {
            try
            {
                _dal.DeleteExploreItem(exploreId);
                return (true, "Explore item deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception deleting explore item ({exploreId})", ex, nameof(PublicPortalService));
                return (false, ex.Message);
            }
        }

        // ==========================================
        // 3. TRANSPORT
        // ==========================================
        public List<TransportDto> GetAllTransport(bool isActiveOnly = true, string? category = null)
        {
            try
            {
                return _dal.GetAllTransport(isActiveOnly, category);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicPortalService.GetAllTransport", ex, nameof(PublicPortalService));
                return new List<TransportDto>();
            }
        }

        public TransportDto? GetTransportById(int transportId)
        {
            try
            {
                return _dal.GetTransportById(transportId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in PublicPortalService.GetTransportById ({transportId})", ex, nameof(PublicPortalService));
                return null;
            }
        }

        public (bool Success, string Message, int? NewTransportId) SaveTransport(CreateTransportRequest request, int transportId = 0)
        {
            if (string.IsNullOrWhiteSpace(request.TitleEn))
                return (false, "Transport title is required.", null);

            if (string.IsNullOrWhiteSpace(request.Category))
                return (false, "Transport category is required.", null);

            try
            {
                var dto = new TransportDto
                {
                    TransportId = transportId,
                    Category = request.Category.Trim(),
                    CategoryLabelEn = request.CategoryLabelEn.Trim(),
                    CategoryLabelHi = request.CategoryLabelHi?.Trim(),
                    TitleEn = request.TitleEn.Trim(),
                    TitleHi = request.TitleHi?.Trim(),
                    BadgeEn = request.BadgeEn?.Trim(),
                    BadgeHi = request.BadgeHi?.Trim(),
                    Icon = string.IsNullOrWhiteSpace(request.Icon) ? "🚆" : request.Icon.Trim(),
                    SummaryEn = request.SummaryEn.Trim(),
                    SummaryHi = request.SummaryHi?.Trim(),
                    DetailsEn = request.DetailsEn ?? new List<string>(),
                    DetailsHi = request.DetailsHi ?? new List<string>(),
                    DetailsEnJson = request.DetailsEnJson,
                    DetailsHiJson = request.DetailsHiJson,
                    MapLink = request.MapLink?.Trim(),
                    DisplayOrder = request.DisplayOrder,
                    IsActive = request.IsActive
                };

                var savedId = _dal.SaveTransport(dto);
                return (true, "Transport details saved successfully.", savedId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception saving transport '{request.TitleEn}'", ex, nameof(PublicPortalService));
                return (false, ex.Message, null);
            }
        }

        public (bool Success, string Message) DeleteTransport(int transportId)
        {
            try
            {
                _dal.DeleteTransport(transportId);
                return (true, "Transport deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception deleting transport ({transportId})", ex, nameof(PublicPortalService));
                return (false, ex.Message);
            }
        }

        // ==========================================
        // 4. CITY SETTINGS
        // ==========================================
        public List<CitySettingDto> GetAllCitySettings()
        {
            try
            {
                return _dal.GetAllCitySettings();
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicPortalService.GetAllCitySettings", ex, nameof(PublicPortalService));
                return new List<CitySettingDto>();
            }
        }

        public (bool Success, string Message) SaveCitySetting(UpdateCitySettingRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.SettingKey))
                return (false, "Setting Key is required.");

            try
            {
                _dal.SaveCitySetting(request.SettingKey.Trim(), request.SettingValueEn, request.SettingValueHi, request.Category);
                return (true, "City setting updated successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception saving city setting '{request.SettingKey}'", ex, nameof(PublicPortalService));
                return (false, ex.Message);
            }
        }

        public object GetPublicCityInfo()
        {
            var currentTenant = _tenantAccessor.CurrentTenant;
            var isAnandNagar = string.Equals(currentTenant?.SiteCode, "anand-nagar", StringComparison.OrdinalIgnoreCase);
            var tenantSiteName = !string.IsNullOrWhiteSpace(currentTenant?.SiteName) ? currentTenant.SiteName : "Official Portal";

            try
            {
                var settings = _dal.GetAllCitySettings().ToDictionary(s => s.SettingKey, s => s, StringComparer.OrdinalIgnoreCase);

                string GetVal(string key, string fallback) =>
                    settings.TryGetValue(key, out var s) && !string.IsNullOrWhiteSpace(s.SettingValueEn) ? s.SettingValueEn : fallback;

                string GetValHi(string key, string fallback) =>
                    settings.TryGetValue(key, out var s) && !string.IsNullOrWhiteSpace(s.SettingValueHi) ? s.SettingValueHi : fallback;

                object quickStats;
                if (settings.TryGetValue("QuickStatsJson", out var qs) && !string.IsNullOrWhiteSpace(qs.SettingValueEn))
                {
                    try { quickStats = JsonSerializer.Deserialize<object>(qs.SettingValueEn) ?? GetDefaultQuickStats(); }
                    catch { quickStats = GetDefaultQuickStats(); }
                }
                else
                {
                    quickStats = GetDefaultQuickStats();
                }

                var fallbackCityEn = isAnandNagar ? "Anand Nagar" : tenantSiteName;
                var fallbackCityHi = isAnandNagar ? "आनंद नगर" : tenantSiteName;
                var fallbackTagline = isAnandNagar ? "Discover · Connect · Belong" : "Official Online Portal";
                var fallbackTaglineHi = isAnandNagar ? "खोजें · जुड़ें · अपनापन" : "आधिकारिक ऑनलाइन पोर्टल";
                var fallbackAnnouncement = isAnandNagar ? "Welcome to the Anand Nagar City Portal" : $"Welcome to {tenantSiteName}";
                var fallbackAnnouncementHi = isAnandNagar ? "आनंद नगर सिटी पोर्टल में आपका स्वागत है" : $"{tenantSiteName} में आपका स्वागत है";

                return new
                {
                    cityNameEn = GetVal("CityName", fallbackCityEn),
                    cityNameHi = GetValHi("CityName", fallbackCityHi),
                    alternateName = isAnandNagar ? GetVal("AlternateName", "Pharenda") : GetVal("AlternateName", ""),
                    taglineEn = GetVal("Tagline", fallbackTagline),
                    taglineHi = GetValHi("Tagline", fallbackTaglineHi),
                    announcementEn = GetVal("Announcement", fallbackAnnouncement),
                    announcementHi = GetValHi("Announcement", fallbackAnnouncementHi),
                    district = isAnandNagar ? GetVal("District", "Maharajganj") : GetVal("District", ""),
                    state = isAnandNagar ? GetVal("State", "Uttar Pradesh") : GetVal("State", ""),
                    country = GetVal("Country", "India"),
                    pincode = isAnandNagar ? GetVal("Pincode", "273155") : GetVal("Pincode", ""),
                    locationDetailEn = isAnandNagar ? GetVal("LocationDetail", "Near Nepal Border, Northern Uttar Pradesh") : GetVal("LocationDetail", ""),
                    locationDetailHi = isAnandNagar ? GetValHi("LocationDetail", "नेपाल सीमा के निकट, उत्तर प्रदेश") : GetValHi("LocationDetail", ""),
                    distanceToGorakhpur = isAnandNagar ? GetVal("DistanceToGorakhpur", "44 km North") : GetVal("DistanceToGorakhpur", ""),
                    elevation = isAnandNagar ? GetVal("Elevation", "88 metres above sea level") : GetVal("Elevation", ""),
                    primaryRailwayStation = isAnandNagar ? GetVal("PrimaryRailwayStation", "Anand Nagar Junction (ANDN)") : GetVal("PrimaryRailwayStation", ""),
                    policeStation = isAnandNagar ? GetVal("PoliceStation", "Farrenda Police Station") : GetVal("PoliceStation", ""),
                    healthCenter = isAnandNagar ? GetVal("HealthCenter", "Community Health Centre Pharenda") : GetVal("HealthCenter", ""),
                    emergencyHelpline = isAnandNagar ? GetVal("EmergencyHelpline", "112") : GetVal("EmergencyHelpline", ""),
                    helplineNumber = isAnandNagar ? GetVal("HelplineNumber", "+91 85458 35268") : GetVal("HelplineNumber", ""),
                    contactEmail = isAnandNagar ? GetVal("ContactEmail", "maheshgupta9793@gmail.com") : GetVal("ContactEmail", ""),
                    quickStats = quickStats,
                    siteCode = currentTenant?.SiteCode ?? (isAnandNagar ? "anand-nagar" : ""),
                    logoUrl = GetVal("LogoUrl", isAnandNagar ? "/Images/Sustainable Cityscape A Emblem.png" : ""),
                    themeCode = currentTenant?.ThemeCode ?? "GREEN_EMERALD",
                    primaryColor = currentTenant?.PrimaryColor ?? "#0f5132",
                    templateCode = currentTenant?.TemplateCode ?? "PORTAL_CITY"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception generating dynamic city info", ex, nameof(PublicPortalService));
                return new
                {
                    cityNameEn = isAnandNagar ? "Anand Nagar" : tenantSiteName,
                    cityNameHi = isAnandNagar ? "आनंद नगर" : tenantSiteName,
                    alternateName = isAnandNagar ? "Pharenda" : "",
                    taglineEn = isAnandNagar ? "Discover · Connect · Belong" : "Official Online Portal",
                    taglineHi = isAnandNagar ? "खोजें · जुड़ें · अपनापन" : "आधिकारिक ऑनलाइन पोर्टल",
                    district = isAnandNagar ? "Maharajganj" : "",
                    state = isAnandNagar ? "Uttar Pradesh" : "",
                    country = "India",
                    pincode = isAnandNagar ? "273155" : "",
                    primaryRailwayStation = isAnandNagar ? "Anand Nagar Junction (ANDN)" : "",
                    emergencyHelpline = isAnandNagar ? "112" : "",
                    helplineNumber = isAnandNagar ? "+91 85458 35268" : "",
                    contactEmail = isAnandNagar ? "maheshgupta9793@gmail.com" : "",
                    quickStats = GetDefaultQuickStats(),
                    siteCode = currentTenant?.SiteCode ?? (isAnandNagar ? "anand-nagar" : ""),
                    logoUrl = isAnandNagar ? "/Images/Sustainable Cityscape A Emblem.png" : "",
                    themeCode = currentTenant?.ThemeCode ?? "GREEN_EMERALD",
                    primaryColor = currentTenant?.PrimaryColor ?? "#0f5132",
                    templateCode = currentTenant?.TemplateCode ?? "PORTAL_CITY"
                };
            }
        }

        private object[] GetDefaultQuickStats()
        {
            var currentTenant = _tenantAccessor.CurrentTenant;
            if (!string.Equals(currentTenant?.SiteCode, "anand-nagar", StringComparison.OrdinalIgnoreCase))
            {
                return Array.Empty<object>();
            }

            return new[]
            {
                new { labelEn = "DISTRICT", labelHi = "जिला", value = "Maharajganj", detailEn = "Uttar Pradesh, India", detailHi = "उत्तर प्रदेश, भारत", icon = "⌖" },
                new { labelEn = "LOCATION", labelHi = "स्थान", value = "Near Nepal", detailEn = "Northern Uttar Pradesh", detailHi = "उत्तरी उत्तर प्रदेश", icon = "↗" },
                new { labelEn = "APPROX. DISTANCE", labelHi = "लगभग दूरी", value = "44 km", detailEn = "North of Gorakhpur", detailHi = "गोरखपुर से उत्तर", icon = "⇢" },
                new { labelEn = "ELEVATION", labelHi = "समुद्र तल से ऊँचाई", value = "88 metres", detailEn = "Above sea level", detailHi = "समुद्र तल से", icon = "◉" }
            };
        }

        // ==========================================
        // 5. HOME SECTIONS
        // ==========================================
        public List<HomeSectionDto> GetAllHomeSections(bool isActiveOnly = true)
        {
            try
            {
                return _dal.GetAllHomeSections(isActiveOnly);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicPortalService.GetAllHomeSections", ex, nameof(PublicPortalService));
                return new List<HomeSectionDto>();
            }
        }

        public (bool Success, string Message) SaveHomeSection(UpdateHomeSectionRequest request)
        {
            if (request.SectionId <= 0)
                return (false, "Invalid Section ID.");

            if (string.IsNullOrWhiteSpace(request.TitleEn))
                return (false, "Title in English is required.");

            try
            {
                var dto = new HomeSectionDto
                {
                    SectionId = request.SectionId,
                    TitleEn = request.TitleEn.Trim(),
                    TitleHi = string.IsNullOrWhiteSpace(request.TitleHi) ? null : request.TitleHi.Trim(),
                    SubtitleEn = string.IsNullOrWhiteSpace(request.SubtitleEn) ? null : request.SubtitleEn.Trim(),
                    SubtitleHi = string.IsNullOrWhiteSpace(request.SubtitleHi) ? null : request.SubtitleHi.Trim(),
                    DisplayOrder = request.DisplayOrder,
                    IsActive = request.IsActive,
                    IsPublished = request.IsPublished,
                    CustomConfigJson = request.CustomConfigJson
                };

                _dal.SaveHomeSection(dto);
                return (true, "Home section updated successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception saving home section ({request.SectionId})", ex, nameof(PublicPortalService));
                return (false, ex.Message);
            }
        }
    }
}
