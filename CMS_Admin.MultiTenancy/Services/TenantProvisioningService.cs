using System;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using CMS_Admin.MultiTenancy.Factories;
using CMS_Admin.MultiTenancy.Models;

namespace CMS_Admin.MultiTenancy.Services
{
    public interface ITenantProvisioningService
    {
        (bool Success, string Message, int SiteId, string DatabaseName) ProvisionTenant(CreateSiteApiRequest request);
    }

    public class TenantProvisioningService : ITenantProvisioningService
    {
        private readonly IMasterDbConnectionFactory _masterDb;
        private readonly IConfiguration _config;
        private readonly ITenantResolutionService _tenantResolution;

        public TenantProvisioningService(
            IMasterDbConnectionFactory masterDb,
            IConfiguration config,
            ITenantResolutionService tenantResolution)
        {
            _masterDb = masterDb;
            _config = config;
            _tenantResolution = tenantResolution;
        }

        public (bool Success, string Message, int SiteId, string DatabaseName) ProvisionTenant(CreateSiteApiRequest request)
        {
            // 1. Validate & Sanitize Site Code (Strict alphanumeric and safe underscores/hyphens)
            if (string.IsNullOrWhiteSpace(request.SiteCode) || !Regex.IsMatch(request.SiteCode, "^[a-zA-Z0-9_-]+$"))
            {
                return (false, "Site Code must contain only alphanumeric characters, underscores or hyphens.", 0, string.Empty);
            }

            var cleanSiteCode = request.SiteCode.Trim().ToLower();
            // Prefix database name with "Mahesh"
            var cleanDbCode = cleanSiteCode.Replace("-", "_");
            var targetDbName = $"Mahesh_{cleanDbCode}_CMS";
            var server = _config["ConnectionStrings:TenantDbServer"] ?? "172.22.8.250";

            int siteId = 0;

            try
            {
                // 2. Register in Master DB: Mahesh_Master_CMS (status: 'PROVISIONING')
                using (var masterConn = _masterDb.CreateConnection())
                {
                    using var cmd = new SqlCommand("dbo.use_Master_SaveSite", masterConn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.Add("@SiteId", SqlDbType.Int).Value = 0;
                    cmd.Parameters.Add("@SiteCode", SqlDbType.NVarChar, 50).Value = cleanSiteCode;
                    cmd.Parameters.Add("@SiteName", SqlDbType.NVarChar, 200).Value = request.SiteName;
                    cmd.Parameters.Add("@ContactName", SqlDbType.NVarChar, 150).Value = request.ContactName;
                    cmd.Parameters.Add("@ContactEmail", SqlDbType.NVarChar, 150).Value = request.ContactEmail;
                    cmd.Parameters.Add("@ContactMobile", SqlDbType.NVarChar, 50).Value = (object?)request.ContactMobile ?? DBNull.Value;
                    cmd.Parameters.Add("@SiteDescription", SqlDbType.NVarChar, 500).Value = (object?)request.SiteDescription ?? DBNull.Value;
                    cmd.Parameters.Add("@TemplateId", SqlDbType.Int).Value = request.TemplateId;
                    cmd.Parameters.Add("@ThemeId", SqlDbType.Int).Value = request.ThemeId;
                    cmd.Parameters.Add("@DatabaseServer", SqlDbType.NVarChar, 150).Value = server;
                    cmd.Parameters.Add("@DatabaseName", SqlDbType.NVarChar, 150).Value = targetDbName;
                    cmd.Parameters.Add("@ProvisioningStatus", SqlDbType.NVarChar, 50).Value = "PROVISIONING";
                    cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = true;

                    masterConn.Open();
                    var idResult = cmd.ExecuteScalar();
                    siteId = Convert.ToInt32(idResult);

                    // Assign Selected Modules in Master DB (filtering to valid existing master modules)
                    if (request.AssignedModuleIds != null)
                    {
                        foreach (var moduleId in request.AssignedModuleIds)
                        {
                            using var modCmd = new SqlCommand(@"
                                IF EXISTS (SELECT 1 FROM [dbo].[tblMasterModule] WHERE [ModuleId] = @ModuleId)
                                BEGIN
                                    EXEC dbo.use_Master_AssignSiteModule @SiteId = @SiteId, @ModuleId = @ModuleId, @IsEnabled = @IsEnabled;
                                END", masterConn);
                            modCmd.Parameters.Add("@SiteId", SqlDbType.Int).Value = siteId;
                            modCmd.Parameters.Add("@ModuleId", SqlDbType.Int).Value = moduleId;
                            modCmd.Parameters.Add("@IsEnabled", SqlDbType.Bit).Value = true;
                            modCmd.ExecuteNonQuery();
                        }
                    }

                    // Save Custom Domain / Subdomain if provided in Master DB
                    if (!string.IsNullOrWhiteSpace(request.Domain))
                    {
                        var rawDomain = request.Domain.Trim();
                        var cleanDomain = rawDomain.Replace("https://", "").Replace("http://", "").TrimEnd('/');
                        using var domainCmd = new SqlCommand(@"
                            IF NOT EXISTS (SELECT 1 FROM [dbo].[tblTenantDomain] WHERE [Hostname] = @Hostname)
                            BEGIN
                                INSERT INTO [dbo].[tblTenantDomain] ([SiteId], [Hostname], [IsPrimary])
                                VALUES (@SiteId, @Hostname, 1);
                            END
                            ELSE
                            BEGIN
                                UPDATE [dbo].[tblTenantDomain]
                                SET [SiteId] = @SiteId, [IsPrimary] = 1
                                WHERE [Hostname] = @Hostname;
                            END", masterConn);
                        domainCmd.Parameters.Add("@SiteId", SqlDbType.Int).Value = siteId;
                        domainCmd.Parameters.Add("@Hostname", SqlDbType.NVarChar, 255).Value = cleanDomain;
                        domainCmd.ExecuteNonQuery();
                    }
                }

                // 3. Create Database on SQL Server: 172.22.8.250
                var masterConnStr = _masterDb.GetMasterConnectionString();
                var masterBuilder = new SqlConnectionStringBuilder(masterConnStr)
                {
                    InitialCatalog = "master" // Connect to master DB to execute CREATE DATABASE
                };

                using (var serverConn = new SqlConnection(masterBuilder.ConnectionString))
                {
                    serverConn.Open();
                    // Check if DB exists
                    var checkSql = "SELECT COUNT(1) FROM sys.databases WHERE name = @DbName";
                    using var checkCmd = new SqlCommand(checkSql, serverConn);
                    checkCmd.Parameters.Add("@DbName", SqlDbType.NVarChar, 150).Value = targetDbName;
                    var exists = (int)(checkCmd.ExecuteScalar() ?? 0) > 0;

                    if (!exists)
                    {
                        // Use bracket-quoted identifier to prevent injection
                        var createSql = $"CREATE DATABASE [{targetDbName}]";
                        using var createCmd = new SqlCommand(createSql, serverConn)
                        {
                            CommandTimeout = 180
                        };
                        createCmd.ExecuteNonQuery();
                    }
                }

                // 4. Initialize Database Schema & Seed
                var tenantConnStr = new SqlConnectionStringBuilder(masterConnStr)
                {
                    InitialCatalog = targetDbName
                }.ConnectionString;

                InitializeTenantDatabase(tenantConnStr, targetDbName, request);

                // 5. Update Status in Master DB to 'READY'
                using (var masterConn = _masterDb.CreateConnection())
                {
                    using var updateCmd = new SqlCommand("dbo.use_Master_UpdateProvisioningStatus", masterConn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    updateCmd.Parameters.Add("@SiteId", SqlDbType.Int).Value = siteId;
                    updateCmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = "READY";
                    updateCmd.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar).Value = DBNull.Value;

                    masterConn.Open();
                    updateCmd.ExecuteNonQuery();
                }

                _tenantResolution.InvalidateCache(cleanSiteCode);

                return (true, $"Tenant database [{targetDbName}] created and provisioned successfully on server {server}!", siteId, targetDbName);
            }
            catch (Exception ex)
            {
                // Mark as failed in Master DB
                if (siteId > 0)
                {
                    try
                    {
                        using var masterConn = _masterDb.CreateConnection();
                        using var updateCmd = new SqlCommand("dbo.use_Master_UpdateProvisioningStatus", masterConn)
                        {
                            CommandType = CommandType.StoredProcedure
                        };
                        updateCmd.Parameters.Add("@SiteId", SqlDbType.Int).Value = siteId;
                        updateCmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = "FAILED";
                        updateCmd.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar).Value = ex.Message;

                        masterConn.Open();
                        updateCmd.ExecuteNonQuery();
                    }
                    catch { }
                }

                return (false, $"Provisioning failed for [{targetDbName}]: {ex.Message}", siteId, targetDbName);
            }
        }

        private void InitializeTenantDatabase(string tenantConnStr, string dbName, CreateSiteApiRequest request)
        {
            using var conn = new SqlConnection(tenantConnStr);
            conn.Open();

            // 1. Hash custom registered admin password using PBKDF2 (matching PasswordSecurity.VerifyPassword)
            var adminUser = string.IsNullOrWhiteSpace(request.AdminEmail) ? request.ContactEmail : request.AdminEmail;
            var adminPassword = string.IsNullOrWhiteSpace(request.AdminPassword) ? "Admin@123" : request.AdminPassword;
            var (adminHash, adminSalt) = HashPasswordPbkdf2(adminPassword);

            // 2. Hash default fallback admin account ('admin' / 'Admin@123')
            var (defaultAdminHash, defaultAdminSalt) = HashPasswordPbkdf2("Admin@123");

            // Load template script from Database_Scripts
            string scriptContent = string.Empty;
            var candidatePaths = new[]
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "Database_Scripts", "03_NEW_TENANT_DB_Template_Schema.sql"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "..", "Database_Scripts", "03_NEW_TENANT_DB_Template_Schema.sql"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database_Scripts", "03_NEW_TENANT_DB_Template_Schema.sql"),
                @"d:\home\Anand Nagar City\Database_Scripts\03_NEW_TENANT_DB_Template_Schema.sql"
            };

            foreach (var path in candidatePaths)
            {
                var full = Path.GetFullPath(path);
                if (File.Exists(full))
                {
                    scriptContent = File.ReadAllText(full);
                    break;
                }
            }

            if (string.IsNullOrWhiteSpace(scriptContent))
            {
                scriptContent = GetInlineProvisioningSql();
            }

            // Replace parameters
            scriptContent = scriptContent
                .Replace("{TENANT_DB_NAME}", dbName)
                .Replace("{SITE_NAME}", request.SiteName.Replace("'", "''"))
                .Replace("{SITE_CODE}", request.SiteCode.Replace("'", "''"))
                .Replace("{ADMIN_USER}", adminUser.Replace("'", "''"))
                .Replace("{ADMIN_PASSWORD}", adminHash)
                .Replace("{ADMIN_SALT}", adminSalt)
                .Replace("{DEFAULT_ADMIN_PASSWORD}", defaultAdminHash)
                .Replace("{DEFAULT_ADMIN_SALT}", defaultAdminSalt);

            // Execute batches separated by GO
            var batches = Regex.Split(scriptContent, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
            foreach (var batch in batches)
            {
                var trimmed = batch.Trim();
                if (!string.IsNullOrWhiteSpace(trimmed))
                {
                    if (trimmed.StartsWith("USE ", StringComparison.OrdinalIgnoreCase)) continue;

                    using var cmd = new SqlCommand(trimmed, conn)
                    {
                        CommandTimeout = 120
                    };
                    cmd.ExecuteNonQuery();
                }
            }

            var shortUser = adminUser;
            if (adminUser.Contains('@'))
            {
                shortUser = adminUser.Split('@')[0].Trim();
            }

            // 3. Guarantee that BOTH the registered user and default admin are securely present in [tblUser]
            var ensureUsersSql = @"
                DECLARE @CompId BIGINT, @StId INT, @AdminRoleId BIGINT;
                SELECT TOP 1 @CompId = [CompanyId] FROM [dbo].[tblCompany] WHERE [CompanyCode] = @SiteCode;
                IF @CompId IS NULL SELECT TOP 1 @CompId = [CompanyId] FROM [dbo].[tblCompany];
                IF @CompId IS NULL SET @CompId = 1;

                SELECT TOP 1 @StId = [SiteId] FROM [dbo].[tblSite] WHERE [SiteCode] = @SiteCode;
                IF @StId IS NULL SELECT TOP 1 @StId = [SiteId] FROM [dbo].[tblSite];
                IF @StId IS NULL SET @StId = 1;

                SELECT TOP 1 @AdminRoleId = [RoleId] FROM [dbo].[tblRole] WHERE [RoleCode] = 'ADMIN_STANDARD';
                IF @AdminRoleId IS NULL SELECT TOP 1 @AdminRoleId = [RoleId] FROM [dbo].[tblRole];
                IF @AdminRoleId IS NULL
                BEGIN
                    INSERT INTO [dbo].[tblRole] ([CompanyId], [SiteId], [RoleName], [RoleCode], [Description], [IsActive], [SortOrder], [IsDeleted])
                    VALUES (@CompId, @StId, 'Administrator', 'ADMIN_STANDARD', 'Full site administrator', 1, 1, 0);
                    SET @AdminRoleId = SCOPE_IDENTITY();
                END;

                -- Ensure all module permissions for AdminRoleId
                IF NOT EXISTS (SELECT 1 FROM [dbo].[tblRolePermission] WHERE [RoleId] = @AdminRoleId)
                BEGIN
                    INSERT INTO [dbo].[tblRolePermission] ([RoleId], [ModuleId], [PermissionId], [IsAllowed], [IsDeleted])
                    SELECT @AdminRoleId, m.[ModuleId], p.[PermissionId], 1, 0
                    FROM [dbo].[tblModule] m
                    CROSS JOIN [dbo].[tblPermission] p
                    WHERE p.[IsDeleted] = 0;
                END;

                -- Ensure Registered Admin User
                IF NOT EXISTS (SELECT 1 FROM [dbo].[tblUser] WHERE [UserName] = @AdminUser OR [Email] = @AdminEmail)
                BEGIN
                    INSERT INTO [dbo].[tblUser] ([CompanyId], [SiteId], [RoleId], [UserName], [Email], [PasswordHash], [PasswordSalt], [IsActive], [IsDeleted], [IsLocked], [FailedLoginAttempts])
                    VALUES (@CompId, @StId, @AdminRoleId, @AdminUser, @AdminEmail, @AdminPasswordHash, @AdminPasswordSalt, 1, 0, 0, 0);
                END
                ELSE
                BEGIN
                    UPDATE [dbo].[tblUser]
                    SET [PasswordHash] = @AdminPasswordHash, [PasswordSalt] = @AdminPasswordSalt, [IsActive] = 1, [IsDeleted] = 0, [IsLocked] = 0, [FailedLoginAttempts] = 0
                    WHERE [UserName] = @AdminUser OR [Email] = @AdminEmail;
                END;

                -- Ensure Fallback Default Admin ('admin' / 'Admin@123')
                IF NOT EXISTS (SELECT 1 FROM [dbo].[tblUser] WHERE [UserName] = 'admin')
                BEGIN
                    INSERT INTO [dbo].[tblUser] ([CompanyId], [SiteId], [RoleId], [UserName], [Email], [PasswordHash], [PasswordSalt], [IsActive], [IsDeleted], [IsLocked], [FailedLoginAttempts])
                    VALUES (@CompId, @StId, @AdminRoleId, 'admin', 'admin@' + @SiteCode + '.local', @DefaultAdminPasswordHash, @DefaultAdminPasswordSalt, 1, 0, 0, 0);
                END
                ELSE
                BEGIN
                    UPDATE [dbo].[tblUser]
                    SET [PasswordHash] = @DefaultAdminPasswordHash, [PasswordSalt] = @DefaultAdminPasswordSalt, [IsActive] = 1, [IsDeleted] = 0, [IsLocked] = 0, [FailedLoginAttempts] = 0
                    WHERE [UserName] = 'admin';
                END;

                -- STRICT REQUIREMENT: Ensure ONLY these 2 users exist in [tblUser] (admin and the registered admin)
                DELETE FROM [dbo].[tblUser] 
                WHERE [UserName] NOT IN ('admin', @AdminUser) 
                  AND [Email] NOT IN ('admin@' + @SiteCode + '.local', @AdminEmail);

                -- Update Site Domain and City Settings
                IF @Domain IS NOT NULL AND @Domain <> ''
                BEGIN
                    UPDATE [dbo].[tblSite]
                    SET [Domain] = @Domain
                    WHERE [SiteCode] = @SiteCode;
                END;

                IF EXISTS (SELECT 1 FROM [dbo].[tblCitySetting] WHERE [SettingKey] = 'CityName')
                BEGIN
                    UPDATE [dbo].[tblCitySetting]
                    SET [SettingValueEn] = @SiteName, [SettingValueHi] = @SiteName
                    WHERE [SettingKey] = 'CityName';
                END
                ELSE
                BEGIN
                    INSERT INTO [dbo].[tblCitySetting] ([SettingKey], [SettingValueEn], [SettingValueHi], [Category])
                    VALUES ('CityName', @SiteName, @SiteName, 'General');
                END;

                IF EXISTS (SELECT 1 FROM [dbo].[tblCitySetting] WHERE [SettingKey] = 'ContactEmail')
                BEGIN
                    UPDATE [dbo].[tblCitySetting]
                    SET [SettingValueEn] = @AdminEmail, [SettingValueHi] = @AdminEmail
                    WHERE [SettingKey] = 'ContactEmail';
                END
                ELSE
                BEGIN
                    INSERT INTO [dbo].[tblCitySetting] ([SettingKey], [SettingValueEn], [SettingValueHi], [Category])
                    VALUES ('ContactEmail', @AdminEmail, @AdminEmail, 'Contact');
                END;

                IF EXISTS (SELECT 1 FROM [dbo].[tblCitySetting] WHERE [SettingKey] = 'ThemeId')
                BEGIN
                    UPDATE [dbo].[tblCitySetting]
                    SET [SettingValueEn] = @ThemeId, [SettingValueHi] = @ThemeId
                    WHERE [SettingKey] = 'ThemeId';
                END
                ELSE
                BEGIN
                    INSERT INTO [dbo].[tblCitySetting] ([SettingKey], [SettingValueEn], [SettingValueHi], [Category])
                    VALUES ('ThemeId', @ThemeId, @ThemeId, 'Theme');
                END;
            ";

            using var ensureCmd = new SqlCommand(ensureUsersSql, conn);
            ensureCmd.Parameters.Add("@SiteCode", SqlDbType.NVarChar, 64).Value = request.SiteCode.Trim().ToLower();
            ensureCmd.Parameters.Add("@SiteName", SqlDbType.NVarChar, 200).Value = request.SiteName;
            ensureCmd.Parameters.Add("@Domain", SqlDbType.NVarChar, 250).Value = (object?)request.Domain ?? DBNull.Value;
            ensureCmd.Parameters.Add("@ThemeId", SqlDbType.NVarChar, 50).Value = request.ThemeId.ToString();
            ensureCmd.Parameters.Add("@AdminUser", SqlDbType.NVarChar, 128).Value = adminUser;
            ensureCmd.Parameters.Add("@ShortUser", SqlDbType.NVarChar, 128).Value = shortUser;
            ensureCmd.Parameters.Add("@AdminEmail", SqlDbType.NVarChar, 256).Value = adminUser;
            ensureCmd.Parameters.Add("@AdminPasswordHash", SqlDbType.NVarChar, 512).Value = adminHash;
            ensureCmd.Parameters.Add("@AdminPasswordSalt", SqlDbType.NVarChar, 256).Value = adminSalt;
            ensureCmd.Parameters.Add("@DefaultAdminPasswordHash", SqlDbType.NVarChar, 512).Value = defaultAdminHash;
            ensureCmd.Parameters.Add("@DefaultAdminPasswordSalt", SqlDbType.NVarChar, 256).Value = defaultAdminSalt;
            ensureCmd.ExecuteNonQuery();
        }

        private static (string Hash, string Salt) HashPasswordPbkdf2(string password)
        {
            const int SaltSize = 16;
            const int KeySize = 32;
            const int Iterations = 100000;

            byte[] saltBytes = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hashBytes = Rfc2898DeriveBytes.Pbkdf2(
                password,
                saltBytes,
                Iterations,
                HashAlgorithmName.SHA256,
                KeySize
            );

            var saltStr = Convert.ToBase64String(saltBytes);
            var hashStr = $"{saltStr}.{Convert.ToBase64String(hashBytes)}";
            return (hashStr, saltStr);
        }

        private string GetInlineProvisioningSql()
        {
            // Core fallback DDL if SQL file is not found
            return @"
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblCompany')
            BEGIN
                CREATE TABLE [dbo].[tblCompany](
                    [CompanyId] [bigint] IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    [CompanyName] [nvarchar](200) NOT NULL,
                    [CompanyCode] [nvarchar](64) NOT NULL UNIQUE,
                    [IsActive] [bit] NOT NULL DEFAULT 1
                );
            END;
            GO
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblSite')
            BEGIN
                CREATE TABLE [dbo].[tblSite](
                    [SiteId] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    [CompanyId] [bigint] NOT NULL,
                    [SiteName] [nvarchar](200) NOT NULL,
                    [SiteCode] [nvarchar](64) NOT NULL,
                    [IsActive] [bit] NOT NULL DEFAULT 1
                );
            END;
            GO
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblRole')
            BEGIN
                CREATE TABLE [dbo].[tblRole](
                    [RoleId] [bigint] IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    [CompanyId] [bigint] NOT NULL,
                    [SiteId] [int] NULL,
                    [RoleName] [nvarchar](128) NOT NULL,
                    [RoleCode] [nvarchar](64) NOT NULL,
                    [IsActive] [bit] NOT NULL DEFAULT 1
                );
            END;
            GO
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblUser')
            BEGIN
                CREATE TABLE [dbo].[tblUser](
                    [UserId] [bigint] IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    [CompanyId] [bigint] NOT NULL,
                    [SiteId] [int] NULL,
                    [RoleId] [bigint] NOT NULL,
                    [UserName] [nvarchar](128) NOT NULL,
                    [PasswordHash] [nvarchar](512) NOT NULL,
                    [PasswordSalt] [nvarchar](256) NOT NULL,
                    [Email] [nvarchar](256) NOT NULL,
                    [IsActive] [bit] NOT NULL DEFAULT 1
                );
            END;
            ";
        }
    }
}
