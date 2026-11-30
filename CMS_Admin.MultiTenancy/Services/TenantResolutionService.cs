using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using CMS_Admin.MultiTenancy.Factories;
using CMS_Admin.MultiTenancy.Models;

namespace CMS_Admin.MultiTenancy.Services
{
    public interface ITenantResolutionService
    {
        TenantContext ResolveTenant(string? identifier);
        void InvalidateCache(string siteCode);
    }

    public class TenantResolutionService : ITenantResolutionService
    {
        private readonly IMasterDbConnectionFactory _masterDb;
        private readonly IConfiguration _config;
        private static readonly ConcurrentDictionary<string, (TenantContext Context, DateTime ExpiresAt)> _cache = new();

        public TenantResolutionService(IMasterDbConnectionFactory masterDb, IConfiguration config)
        {
            _masterDb = masterDb;
            _config = config;
        }

        public TenantContext ResolveTenant(string? identifier)
        {
            var key = string.IsNullOrWhiteSpace(identifier) ? "anand-nagar" : identifier.Trim().ToLower();

            // 1. Check cache
            if (_cache.TryGetValue(key, out var cached) && cached.ExpiresAt > DateTime.UtcNow)
            {
                return cached.Context;
            }

            // 2. Query Master Database: Mahesh_Master_CMS
            try
            {
                using var conn = _masterDb.CreateConnection();
                using var cmd = new SqlCommand("dbo.use_Master_ResolveTenant", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 10
                };
                cmd.Parameters.Add("@Identifier", SqlDbType.NVarChar, 200).Value = key;

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    var server = reader.GetString(reader.GetOrdinal("DatabaseServer"));
                    var dbName = reader.GetString(reader.GetOrdinal("DatabaseName"));
                    var overrideConn = reader.IsDBNull(reader.GetOrdinal("DbConnectionString")) ? null : reader.GetString(reader.GetOrdinal("DbConnectionString"));

                    var connStr = !string.IsNullOrEmpty(overrideConn)
                        ? overrideConn
                        : BuildConnectionString(server, dbName);

                    var ctx = new TenantContext
                    {
                        SiteId = reader.GetInt32(reader.GetOrdinal("SiteId")),
                        SiteGuid = reader.GetGuid(reader.GetOrdinal("SiteGuid")),
                        SiteCode = reader.GetString(reader.GetOrdinal("SiteCode")),
                        SiteName = reader.GetString(reader.GetOrdinal("SiteName")),
                        DatabaseServer = server,
                        DatabaseName = dbName,
                        ConnectionString = connStr,
                        ProvisioningStatus = reader.GetString(reader.GetOrdinal("ProvisioningStatus")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                        ThemeCode = reader.GetString(reader.GetOrdinal("ThemeCode")),
                        PrimaryColor = reader.GetString(reader.GetOrdinal("PrimaryColor")),
                        TemplateCode = reader.GetString(reader.GetOrdinal("TemplateCode")),
                        AssignedModules = new List<string>()
                    };

                    // Second result set: Assigned Modules
                    if (reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            ctx.AssignedModules.Add(reader.GetString(reader.GetOrdinal("ModuleCode")));
                        }
                    }

                    // Cache for 10 minutes
                    _cache[key] = (ctx, DateTime.UtcNow.AddMinutes(10));
                    return ctx;
                }
            }
            catch
            {
                // Master DB unreachable or being initialized - Fallback safely to default tenant
            }

            // 3. Fallback to default Anand Nagar Tenant (Mahesh_CMS)
            var fallback = CreateDefaultAnandNagarContext();
            _cache[key] = (fallback, DateTime.UtcNow.AddMinutes(2));
            return fallback;
        }

        public void InvalidateCache(string siteCode)
        {
            if (!string.IsNullOrWhiteSpace(siteCode))
            {
                _cache.TryRemove(siteCode.ToLower(), out _);
            }
        }

        private string BuildConnectionString(string server, string databaseName)
        {
            var user = _config["ConnectionStrings:TenantDbUser"] ?? "developers";
            var pwd = _config["ConnectionStrings:TenantDbPassword"] ?? "Password:";

            return $"Data Source={server};Initial Catalog={databaseName};Persist Security Info=True;User ID={user};Password={pwd};MultipleActiveResultSets=False;Packet Size=4096;TrustServerCertificate=True;";
        }

        private TenantContext CreateDefaultAnandNagarContext()
        {
            var defaultConn = _config.GetConnectionString("DefaultConnection") 
                ?? "Data Source=172.22.8.250;Initial Catalog=Mahesh_CMS;Persist Security Info=True;User ID=developers;Password=Password:;TrustServerCertificate=True;";

            return new TenantContext
            {
                SiteId = 1,
                SiteGuid = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890"),
                SiteCode = "anand-nagar",
                SiteName = "Anand Nagar Smart City Portal",
                DatabaseServer = "172.22.8.250",
                DatabaseName = "Mahesh_CMS",
                ConnectionString = defaultConn,
                ProvisioningStatus = "READY",
                IsActive = true,
                ThemeCode = "GREEN_EMERALD",
                PrimaryColor = "#0f5132",
                TemplateCode = "PORTAL_CITY",
                AssignedModules = new List<string>
                {
                    "DASHBOARD", "BANNERS", "PAGES", "MENUS", "NEWS", "EVENTS",
                    "DIRECTORY", "TRANSPORT", "EXPLORE", "ALBUMS", "MEDIA",
                    "CATEGORIES", "PRODUCTS", "ENQUIRIES", "RSS_FEEDS", "KNOWLEDGE_BASE", "SETTINGS", "USERS_ROLES"
                }
            };
        }
    }
}
