using System;
using System.Collections.Generic;
using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public class PublicPortalDal : IPublicPortalDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public PublicPortalDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // ==========================================
        // 1. MENU
        // ==========================================
        public List<PublicMenuDto> GetAllMenus(bool isActiveOnly = true)
        {
            var list = new List<PublicMenuDto>();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_PublicMenu_GetAll", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@IsActiveOnly", SqlDbType.Bit).Value = isActiveOnly;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new PublicMenuDto
                {
                    MenuId = reader.GetInt32(reader.GetOrdinal("MenuId")),
                    TitleEn = reader.GetString(reader.GetOrdinal("TitleEn")),
                    TitleHi = reader.GetString(reader.GetOrdinal("TitleHi")),
                    RouteOrUrl = reader.GetString(reader.GetOrdinal("RouteOrUrl")),
                    ParentMenuId = reader.IsDBNull(reader.GetOrdinal("ParentMenuId")) ? null : reader.GetInt32(reader.GetOrdinal("ParentMenuId")),
                    DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    IsPublished = reader.IsDBNull(reader.GetOrdinal("IsPublished")) ? true : reader.GetBoolean(reader.GetOrdinal("IsPublished")),
                    Target = reader.GetString(reader.GetOrdinal("Target")),
                    IsSystem = reader.GetBoolean(reader.GetOrdinal("IsSystem")),
                    ModuleType = reader.IsDBNull(reader.GetOrdinal("ModuleType")) ? "CUSTOM" : reader.GetString(reader.GetOrdinal("ModuleType")),
                    Icon = reader.IsDBNull(reader.GetOrdinal("Icon")) ? null : reader.GetString(reader.GetOrdinal("Icon")),
                    PageId = reader.IsDBNull(reader.GetOrdinal("PageId")) ? null : reader.GetInt32(reader.GetOrdinal("PageId")),
                    MappedPageTitle = reader.IsDBNull(reader.GetOrdinal("MappedPageTitle")) ? null : reader.GetString(reader.GetOrdinal("MappedPageTitle")),
                    MappedPageSlug = reader.IsDBNull(reader.GetOrdinal("MappedPageSlug")) ? null : reader.GetString(reader.GetOrdinal("MappedPageSlug")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated"))
                });
            }

            return list;
        }

        public int SaveMenu(PublicMenuDto menu)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_PublicMenu_Save", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@MenuId", SqlDbType.Int).Value = menu.MenuId;
            cmd.Parameters.Add("@TitleEn", SqlDbType.NVarChar, 100).Value = menu.TitleEn;
            cmd.Parameters.Add("@TitleHi", SqlDbType.NVarChar, 100).Value = menu.TitleHi;
            cmd.Parameters.Add("@RouteOrUrl", SqlDbType.NVarChar, 250).Value = menu.RouteOrUrl;
            cmd.Parameters.Add("@ParentMenuId", SqlDbType.Int).Value = (object?)menu.ParentMenuId ?? DBNull.Value;
            cmd.Parameters.Add("@DisplayOrder", SqlDbType.Int).Value = menu.DisplayOrder;
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = menu.IsActive;
            cmd.Parameters.Add("@IsPublished", SqlDbType.Bit).Value = menu.IsPublished;
            cmd.Parameters.Add("@Target", SqlDbType.NVarChar, 20).Value = menu.Target;
            cmd.Parameters.Add("@IsSystem", SqlDbType.Bit).Value = menu.IsSystem;
            cmd.Parameters.Add("@ModuleType", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(menu.ModuleType) ? "CUSTOM" : menu.ModuleType;
            cmd.Parameters.Add("@Icon", SqlDbType.NVarChar, 50).Value = (object?)menu.Icon ?? DBNull.Value;
            cmd.Parameters.Add("@PageId", SqlDbType.Int).Value = (object?)menu.PageId ?? DBNull.Value;

            conn.Open();
            var result = cmd.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        public bool DeleteMenu(int menuId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_PublicMenu_Delete", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@MenuId", SqlDbType.Int).Value = menuId;

            conn.Open();
            cmd.ExecuteNonQuery();
            return true;
        }

        // ==========================================
        // 2. EXPLORE
        // ==========================================
        public List<ExploreItemDto> GetAllExploreItems(bool isActiveOnly = true, string? searchText = null)
        {
            var list = new List<ExploreItemDto>();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Explore_GetAll", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@IsActiveOnly", SqlDbType.Bit).Value = isActiveOnly;
            cmd.Parameters.Add("@SearchText", SqlDbType.NVarChar, 100).Value = (object?)searchText ?? DBNull.Value;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ExploreItemDto
                {
                    ExploreId = reader.GetInt32(reader.GetOrdinal("ExploreId")),
                    Slug = reader.GetString(reader.GetOrdinal("Slug")),
                    TitleEn = reader.GetString(reader.GetOrdinal("TitleEn")),
                    TitleHi = reader.IsDBNull(reader.GetOrdinal("TitleHi")) ? null : reader.GetString(reader.GetOrdinal("TitleHi")),
                    CategoryLabelEn = reader.GetString(reader.GetOrdinal("CategoryLabelEn")),
                    CategoryLabelHi = reader.IsDBNull(reader.GetOrdinal("CategoryLabelHi")) ? null : reader.GetString(reader.GetOrdinal("CategoryLabelHi")),
                    LocationEn = reader.GetString(reader.GetOrdinal("LocationEn")),
                    LocationHi = reader.IsDBNull(reader.GetOrdinal("LocationHi")) ? null : reader.GetString(reader.GetOrdinal("LocationHi")),
                    SummaryEn = reader.GetString(reader.GetOrdinal("SummaryEn")),
                    SummaryHi = reader.IsDBNull(reader.GetOrdinal("SummaryHi")) ? null : reader.GetString(reader.GetOrdinal("SummaryHi")),
                    HistoryEn = reader.IsDBNull(reader.GetOrdinal("HistoryEn")) ? null : reader.GetString(reader.GetOrdinal("HistoryEn")),
                    HistoryHi = reader.IsDBNull(reader.GetOrdinal("HistoryHi")) ? null : reader.GetString(reader.GetOrdinal("HistoryHi")),
                    Image = reader.GetString(reader.GetOrdinal("Image")),
                    OfficialLink = reader.IsDBNull(reader.GetOrdinal("OfficialLink")) ? null : reader.GetString(reader.GetOrdinal("OfficialLink")),
                    DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated"))
                });
            }

            return list;
        }

        public ExploreItemDto? GetExploreItemById(int exploreId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Explore_GetById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@ExploreId", SqlDbType.Int).Value = exploreId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new ExploreItemDto
                {
                    ExploreId = reader.GetInt32(reader.GetOrdinal("ExploreId")),
                    Slug = reader.GetString(reader.GetOrdinal("Slug")),
                    TitleEn = reader.GetString(reader.GetOrdinal("TitleEn")),
                    TitleHi = reader.IsDBNull(reader.GetOrdinal("TitleHi")) ? null : reader.GetString(reader.GetOrdinal("TitleHi")),
                    CategoryLabelEn = reader.GetString(reader.GetOrdinal("CategoryLabelEn")),
                    CategoryLabelHi = reader.IsDBNull(reader.GetOrdinal("CategoryLabelHi")) ? null : reader.GetString(reader.GetOrdinal("CategoryLabelHi")),
                    LocationEn = reader.GetString(reader.GetOrdinal("LocationEn")),
                    LocationHi = reader.IsDBNull(reader.GetOrdinal("LocationHi")) ? null : reader.GetString(reader.GetOrdinal("LocationHi")),
                    SummaryEn = reader.GetString(reader.GetOrdinal("SummaryEn")),
                    SummaryHi = reader.IsDBNull(reader.GetOrdinal("SummaryHi")) ? null : reader.GetString(reader.GetOrdinal("SummaryHi")),
                    HistoryEn = reader.IsDBNull(reader.GetOrdinal("HistoryEn")) ? null : reader.GetString(reader.GetOrdinal("HistoryEn")),
                    HistoryHi = reader.IsDBNull(reader.GetOrdinal("HistoryHi")) ? null : reader.GetString(reader.GetOrdinal("HistoryHi")),
                    Image = reader.GetString(reader.GetOrdinal("Image")),
                    OfficialLink = reader.IsDBNull(reader.GetOrdinal("OfficialLink")) ? null : reader.GetString(reader.GetOrdinal("OfficialLink")),
                    DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated"))
                };
            }

            return null;
        }

        public int SaveExploreItem(ExploreItemDto item)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Explore_Save", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@ExploreId", SqlDbType.Int).Value = item.ExploreId;
            cmd.Parameters.Add("@Slug", SqlDbType.NVarChar, 100).Value = item.Slug;
            cmd.Parameters.Add("@TitleEn", SqlDbType.NVarChar, 200).Value = item.TitleEn;
            cmd.Parameters.Add("@TitleHi", SqlDbType.NVarChar, 200).Value = (object?)item.TitleHi ?? DBNull.Value;
            cmd.Parameters.Add("@CategoryLabelEn", SqlDbType.NVarChar, 100).Value = item.CategoryLabelEn;
            cmd.Parameters.Add("@CategoryLabelHi", SqlDbType.NVarChar, 100).Value = (object?)item.CategoryLabelHi ?? DBNull.Value;
            cmd.Parameters.Add("@LocationEn", SqlDbType.NVarChar, 250).Value = item.LocationEn;
            cmd.Parameters.Add("@LocationHi", SqlDbType.NVarChar, 250).Value = (object?)item.LocationHi ?? DBNull.Value;
            cmd.Parameters.Add("@SummaryEn", SqlDbType.NVarChar, 1000).Value = item.SummaryEn;
            cmd.Parameters.Add("@SummaryHi", SqlDbType.NVarChar, 1000).Value = (object?)item.SummaryHi ?? DBNull.Value;
            cmd.Parameters.Add("@HistoryEn", SqlDbType.NVarChar, -1).Value = (object?)item.HistoryEn ?? DBNull.Value;
            cmd.Parameters.Add("@HistoryHi", SqlDbType.NVarChar, -1).Value = (object?)item.HistoryHi ?? DBNull.Value;
            cmd.Parameters.Add("@Image", SqlDbType.NVarChar, 500).Value = item.Image;
            cmd.Parameters.Add("@OfficialLink", SqlDbType.NVarChar, 500).Value = (object?)item.OfficialLink ?? DBNull.Value;
            cmd.Parameters.Add("@DisplayOrder", SqlDbType.Int).Value = item.DisplayOrder;
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = item.IsActive;

            conn.Open();
            var result = cmd.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        public bool DeleteExploreItem(int exploreId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Explore_Delete", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@ExploreId", SqlDbType.Int).Value = exploreId;

            conn.Open();
            cmd.ExecuteNonQuery();
            return true;
        }

        // ==========================================
        // 3. TRANSPORT
        // ==========================================
        public List<TransportDto> GetAllTransport(bool isActiveOnly = true, string? category = null)
        {
            var list = new List<TransportDto>();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Transport_GetAll", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@IsActiveOnly", SqlDbType.Bit).Value = isActiveOnly;
            cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value = (object?)category ?? DBNull.Value;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var enJson = reader.GetString(reader.GetOrdinal("DetailsEnJson"));
                var hiJson = reader.IsDBNull(reader.GetOrdinal("DetailsHiJson")) ? null : reader.GetString(reader.GetOrdinal("DetailsHiJson"));

                List<string> detailsEnList;
                try { detailsEnList = JsonSerializer.Deserialize<List<string>>(enJson) ?? new List<string>(); }
                catch { detailsEnList = new List<string>(); }

                List<string> detailsHiList;
                try { detailsHiList = string.IsNullOrEmpty(hiJson) ? new List<string>() : (JsonSerializer.Deserialize<List<string>>(hiJson) ?? new List<string>()); }
                catch { detailsHiList = new List<string>(); }

                list.Add(new TransportDto
                {
                    TransportId = reader.GetInt32(reader.GetOrdinal("TransportId")),
                    Category = reader.GetString(reader.GetOrdinal("Category")),
                    CategoryLabelEn = reader.GetString(reader.GetOrdinal("CategoryLabelEn")),
                    CategoryLabelHi = reader.IsDBNull(reader.GetOrdinal("CategoryLabelHi")) ? null : reader.GetString(reader.GetOrdinal("CategoryLabelHi")),
                    TitleEn = reader.GetString(reader.GetOrdinal("TitleEn")),
                    TitleHi = reader.IsDBNull(reader.GetOrdinal("TitleHi")) ? null : reader.GetString(reader.GetOrdinal("TitleHi")),
                    BadgeEn = reader.IsDBNull(reader.GetOrdinal("BadgeEn")) ? null : reader.GetString(reader.GetOrdinal("BadgeEn")),
                    BadgeHi = reader.IsDBNull(reader.GetOrdinal("BadgeHi")) ? null : reader.GetString(reader.GetOrdinal("BadgeHi")),
                    Icon = reader.GetString(reader.GetOrdinal("Icon")),
                    SummaryEn = reader.GetString(reader.GetOrdinal("SummaryEn")),
                    SummaryHi = reader.IsDBNull(reader.GetOrdinal("SummaryHi")) ? null : reader.GetString(reader.GetOrdinal("SummaryHi")),
                    DetailsEnJson = enJson,
                    DetailsHiJson = hiJson,
                    DetailsEn = detailsEnList,
                    DetailsHi = detailsHiList,
                    MapLink = reader.IsDBNull(reader.GetOrdinal("MapLink")) ? null : reader.GetString(reader.GetOrdinal("MapLink")),
                    DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated"))
                });
            }

            return list;
        }

        public TransportDto? GetTransportById(int transportId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Transport_GetById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@TransportId", SqlDbType.Int).Value = transportId;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var enJson = reader.GetString(reader.GetOrdinal("DetailsEnJson"));
                var hiJson = reader.IsDBNull(reader.GetOrdinal("DetailsHiJson")) ? null : reader.GetString(reader.GetOrdinal("DetailsHiJson"));

                List<string> detailsEnList;
                try { detailsEnList = JsonSerializer.Deserialize<List<string>>(enJson) ?? new List<string>(); }
                catch { detailsEnList = new List<string>(); }

                List<string> detailsHiList;
                try { detailsHiList = string.IsNullOrEmpty(hiJson) ? new List<string>() : (JsonSerializer.Deserialize<List<string>>(hiJson) ?? new List<string>()); }
                catch { detailsHiList = new List<string>(); }

                return new TransportDto
                {
                    TransportId = reader.GetInt32(reader.GetOrdinal("TransportId")),
                    Category = reader.GetString(reader.GetOrdinal("Category")),
                    CategoryLabelEn = reader.GetString(reader.GetOrdinal("CategoryLabelEn")),
                    CategoryLabelHi = reader.IsDBNull(reader.GetOrdinal("CategoryLabelHi")) ? null : reader.GetString(reader.GetOrdinal("CategoryLabelHi")),
                    TitleEn = reader.GetString(reader.GetOrdinal("TitleEn")),
                    TitleHi = reader.IsDBNull(reader.GetOrdinal("TitleHi")) ? null : reader.GetString(reader.GetOrdinal("TitleHi")),
                    BadgeEn = reader.IsDBNull(reader.GetOrdinal("BadgeEn")) ? null : reader.GetString(reader.GetOrdinal("BadgeEn")),
                    BadgeHi = reader.IsDBNull(reader.GetOrdinal("BadgeHi")) ? null : reader.GetString(reader.GetOrdinal("BadgeHi")),
                    Icon = reader.GetString(reader.GetOrdinal("Icon")),
                    SummaryEn = reader.GetString(reader.GetOrdinal("SummaryEn")),
                    SummaryHi = reader.IsDBNull(reader.GetOrdinal("SummaryHi")) ? null : reader.GetString(reader.GetOrdinal("SummaryHi")),
                    DetailsEnJson = enJson,
                    DetailsHiJson = hiJson,
                    DetailsEn = detailsEnList,
                    DetailsHi = detailsHiList,
                    MapLink = reader.IsDBNull(reader.GetOrdinal("MapLink")) ? null : reader.GetString(reader.GetOrdinal("MapLink")),
                    DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated"))
                };
            }

            return null;
        }

        public int SaveTransport(TransportDto transport)
        {
            var enJson = transport.DetailsEn != null && transport.DetailsEn.Count > 0 
                ? JsonSerializer.Serialize(transport.DetailsEn) 
                : transport.DetailsEnJson;

            var hiJson = transport.DetailsHi != null && transport.DetailsHi.Count > 0 
                ? JsonSerializer.Serialize(transport.DetailsHi) 
                : transport.DetailsHiJson;

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Transport_Save", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@TransportId", SqlDbType.Int).Value = transport.TransportId;
            cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value = transport.Category;
            cmd.Parameters.Add("@CategoryLabelEn", SqlDbType.NVarChar, 100).Value = transport.CategoryLabelEn;
            cmd.Parameters.Add("@CategoryLabelHi", SqlDbType.NVarChar, 100).Value = (object?)transport.CategoryLabelHi ?? DBNull.Value;
            cmd.Parameters.Add("@TitleEn", SqlDbType.NVarChar, 200).Value = transport.TitleEn;
            cmd.Parameters.Add("@TitleHi", SqlDbType.NVarChar, 200).Value = (object?)transport.TitleHi ?? DBNull.Value;
            cmd.Parameters.Add("@BadgeEn", SqlDbType.NVarChar, 100).Value = (object?)transport.BadgeEn ?? DBNull.Value;
            cmd.Parameters.Add("@BadgeHi", SqlDbType.NVarChar, 100).Value = (object?)transport.BadgeHi ?? DBNull.Value;
            cmd.Parameters.Add("@Icon", SqlDbType.NVarChar, 50).Value = transport.Icon;
            cmd.Parameters.Add("@SummaryEn", SqlDbType.NVarChar, 1000).Value = transport.SummaryEn;
            cmd.Parameters.Add("@SummaryHi", SqlDbType.NVarChar, 1000).Value = (object?)transport.SummaryHi ?? DBNull.Value;
            cmd.Parameters.Add("@DetailsEnJson", SqlDbType.NVarChar, -1).Value = enJson;
            cmd.Parameters.Add("@DetailsHiJson", SqlDbType.NVarChar, -1).Value = (object?)hiJson ?? DBNull.Value;
            cmd.Parameters.Add("@MapLink", SqlDbType.NVarChar, 500).Value = (object?)transport.MapLink ?? DBNull.Value;
            cmd.Parameters.Add("@DisplayOrder", SqlDbType.Int).Value = transport.DisplayOrder;
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = transport.IsActive;

            conn.Open();
            var result = cmd.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        public bool DeleteTransport(int transportId)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_Transport_Delete", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@TransportId", SqlDbType.Int).Value = transportId;

            conn.Open();
            cmd.ExecuteNonQuery();
            return true;
        }

        // ==========================================
        // 4. CITY SETTINGS
        // ==========================================
        public List<CitySettingDto> GetAllCitySettings()
        {
            var list = new List<CitySettingDto>();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_CitySetting_GetAll", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new CitySettingDto
                {
                    SettingKey = reader.GetString(reader.GetOrdinal("SettingKey")),
                    SettingValueEn = reader.GetString(reader.GetOrdinal("SettingValueEn")),
                    SettingValueHi = reader.IsDBNull(reader.GetOrdinal("SettingValueHi")) ? null : reader.GetString(reader.GetOrdinal("SettingValueHi")),
                    Category = reader.GetString(reader.GetOrdinal("Category")),
                    LastUpdated = reader.GetDateTime(reader.GetOrdinal("LastUpdated"))
                });
            }

            return list;
        }

        public CitySettingDto? GetCitySettingByKey(string key)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_CitySetting_GetByKey", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@SettingKey", SqlDbType.NVarChar, 100).Value = key;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new CitySettingDto
                {
                    SettingKey = reader.GetString(reader.GetOrdinal("SettingKey")),
                    SettingValueEn = reader.GetString(reader.GetOrdinal("SettingValueEn")),
                    SettingValueHi = reader.IsDBNull(reader.GetOrdinal("SettingValueHi")) ? null : reader.GetString(reader.GetOrdinal("SettingValueHi")),
                    Category = reader.GetString(reader.GetOrdinal("Category")),
                    LastUpdated = reader.GetDateTime(reader.GetOrdinal("LastUpdated"))
                };
            }

            return null;
        }

        public void SaveCitySetting(string key, string valueEn, string? valueHi, string category)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_CitySetting_Save", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@SettingKey", SqlDbType.NVarChar, 100).Value = key;
            cmd.Parameters.Add("@SettingValueEn", SqlDbType.NVarChar, -1).Value = valueEn;
            cmd.Parameters.Add("@SettingValueHi", SqlDbType.NVarChar, -1).Value = (object?)valueHi ?? DBNull.Value;
            cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value = category;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ==========================================
        // 5. HOME SECTIONS
        // ==========================================
        public List<HomeSectionDto> GetAllHomeSections(bool isActiveOnly = true)
        {
            var list = new List<HomeSectionDto>();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_HomeSection_GetAll", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@IsActiveOnly", SqlDbType.Bit).Value = isActiveOnly;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new HomeSectionDto
                {
                    SectionId = reader.GetInt32(reader.GetOrdinal("SectionId")),
                    SectionCode = reader.GetString(reader.GetOrdinal("SectionCode")),
                    TitleEn = reader.GetString(reader.GetOrdinal("TitleEn")),
                    TitleHi = reader.IsDBNull(reader.GetOrdinal("TitleHi")) ? null : reader.GetString(reader.GetOrdinal("TitleHi")),
                    SubtitleEn = reader.IsDBNull(reader.GetOrdinal("SubtitleEn")) ? null : reader.GetString(reader.GetOrdinal("SubtitleEn")),
                    SubtitleHi = reader.IsDBNull(reader.GetOrdinal("SubtitleHi")) ? null : reader.GetString(reader.GetOrdinal("SubtitleHi")),
                    DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    IsPublished = reader.GetBoolean(reader.GetOrdinal("IsPublished")),
                    CustomConfigJson = reader.IsDBNull(reader.GetOrdinal("CustomConfigJson")) ? null : reader.GetString(reader.GetOrdinal("CustomConfigJson")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    LastUpdated = reader.IsDBNull(reader.GetOrdinal("LastUpdated")) ? null : reader.GetDateTime(reader.GetOrdinal("LastUpdated"))
                });
            }

            return list;
        }

        public int SaveHomeSection(HomeSectionDto section)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("use_HomeSection_Save", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@SectionId", SqlDbType.Int).Value = section.SectionId;
            cmd.Parameters.Add("@TitleEn", SqlDbType.NVarChar, 200).Value = section.TitleEn;
            cmd.Parameters.Add("@TitleHi", SqlDbType.NVarChar, 200).Value = (object?)section.TitleHi ?? DBNull.Value;
            cmd.Parameters.Add("@SubtitleEn", SqlDbType.NVarChar, 500).Value = (object?)section.SubtitleEn ?? DBNull.Value;
            cmd.Parameters.Add("@SubtitleHi", SqlDbType.NVarChar, 500).Value = (object?)section.SubtitleHi ?? DBNull.Value;
            cmd.Parameters.Add("@DisplayOrder", SqlDbType.Int).Value = section.DisplayOrder;
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = section.IsActive;
            cmd.Parameters.Add("@IsPublished", SqlDbType.Bit).Value = section.IsPublished;
            cmd.Parameters.Add("@CustomConfigJson", SqlDbType.NVarChar, -1).Value = (object?)section.CustomConfigJson ?? DBNull.Value;

            conn.Open();
            var result = cmd.ExecuteScalar();
            return Convert.ToInt32(result);
        }
    }
}
