-- =========================================================================================
-- DATABASE SETUP SCRIPT (DROP & RECREATE - PRODUCTION STANDARD)
-- Project: Anand Nagar City Portal
-- Phase: 1 - Authentication, Authorization (RBAC), Multi-Site, Modules & JWT
-- Schema Standards Adopted:
--   1. Primary Key: [<Entity>Id] [bigint] IDENTITY(1,1) NOT NULL PRIMARY KEY CLUSTERED
--      (Except master lookups/site using standard [int]/[bigint] matching FKs)
--   2. Unique Identifier GUID: [Id] [nvarchar](64) NOT NULL DEFAULT (newid())
--   3. Foreign Keys:
--        - CompanyId [bigint]
--        - SiteId [int]
--        - RoleId [bigint]
--        - ModuleId [bigint]
--        - PermissionId [int]
--        - UserId [bigint]
--   4. Audit & Publishing Columns:
--        - [IsPublished] [bit] NOT NULL DEFAULT ((1))
--        - [PublishedBy] [nvarchar](128) NULL
--        - [DatePublished] [datetime2](7) NULL
--        - [DisplayOnWeb] [bit] NOT NULL DEFAULT ((1))
--        - [SortOrder] [int] NOT NULL DEFAULT ((0))
--        - [Tag] [nvarchar](64) NULL
--        - [Comments] [nvarchar](256) NULL
--        - [IPAddress] [nvarchar](64) NOT NULL DEFAULT ('127.0.0.1')
--        - [CreatedByUserId] [bigint] NULL
--        - [CreatedBy] [nvarchar](128) NOT NULL DEFAULT ('ADMIN')
--        - [DateCreated] [datetime2](7) NOT NULL DEFAULT (getdate())
--        - [UpdatedByUserId] [bigint] NULL
--        - [UpdatedBy] [nvarchar](128) NULL
--        - [LastUpdated] [datetime2](7) NULL
--        - [IsDeleted] [bit] NOT NULL DEFAULT ((0))
--        - [DeletedBy] [nvarchar](128) NULL
--        - [DateDeleted] [datetime2](7) NULL
--        - [Id] [nvarchar](64) NOT NULL DEFAULT (newid())
-- =========================================================================================

-- =========================================================================================
-- SECTION 1: DROP CONSTRAINTS AND TABLES (Reverse Dependency Order)
-- =========================================================================================

IF OBJECT_ID('dbo.tblLoginHistory', 'U') IS NOT NULL DROP TABLE dbo.tblLoginHistory;
IF OBJECT_ID('dbo.tblRefreshToken', 'U') IS NOT NULL DROP TABLE dbo.tblRefreshToken;
IF OBJECT_ID('dbo.tblRolePermission', 'U') IS NOT NULL DROP TABLE dbo.tblRolePermission;
IF OBJECT_ID('dbo.tblUser', 'U') IS NOT NULL DROP TABLE dbo.tblUser;
IF OBJECT_ID('dbo.tblPermission', 'U') IS NOT NULL DROP TABLE dbo.tblPermission;
IF OBJECT_ID('dbo.tblModule', 'U') IS NOT NULL DROP TABLE dbo.tblModule;
IF OBJECT_ID('dbo.tblRole', 'U') IS NOT NULL DROP TABLE dbo.tblRole;
IF OBJECT_ID('dbo.tblSite', 'U') IS NOT NULL DROP TABLE dbo.tblSite;
IF OBJECT_ID('dbo.tblCompany', 'U') IS NOT NULL DROP TABLE dbo.tblCompany;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =========================================================================================
-- SECTION 2: CREATE TABLES & DEFAULTS
-- =========================================================================================

-- ---------------------------------------------------------
-- 1. tblCompany
-- ---------------------------------------------------------
CREATE TABLE [dbo].[tblCompany](
	[CompanyId] [bigint] IDENTITY(1,1) NOT NULL,
	[CompanyName] [nvarchar](200) NOT NULL,
	[CompanyCode] [nvarchar](64) NOT NULL,
	[Description] [nvarchar](500) NULL,
	[IsActive] [bit] NOT NULL,
	[IsPublished] [bit] NOT NULL,
	[PublishedBy] [nvarchar](128) NULL,
	[DatePublished] [datetime2](7) NULL,
	[DisplayOnWeb] [bit] NOT NULL,
	[SortOrder] [int] NOT NULL,
	[Tag] [nvarchar](64) NULL,
	[Comments] [nvarchar](256) NULL,
	[IPAddress] [nvarchar](64) NOT NULL,
	[CreatedByUserId] [bigint] NULL,
	[CreatedBy] [nvarchar](128) NOT NULL,
	[DateCreated] [datetime2](7) NOT NULL,
	[UpdatedByUserId] [bigint] NULL,
	[UpdatedBy] [nvarchar](128) NULL,
	[LastUpdated] [datetime2](7) NULL,
	[IsDeleted] [bit] NOT NULL,
	[DeletedBy] [nvarchar](128) NULL,
	[DateDeleted] [datetime2](7) NULL,
	[Id] [nvarchar](64) NOT NULL,
 CONSTRAINT [PK_tblCompany_CompanyId] PRIMARY KEY CLUSTERED ([CompanyId] ASC)
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[tblCompany] ADD CONSTRAINT [DF_tblCompany_IsActive] DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[tblCompany] ADD CONSTRAINT [DF_tblCompany_IsPublished] DEFAULT ((1)) FOR [IsPublished]
GO
ALTER TABLE [dbo].[tblCompany] ADD CONSTRAINT [DF_tblCompany_DisplayOnWeb] DEFAULT ((1)) FOR [DisplayOnWeb]
GO
ALTER TABLE [dbo].[tblCompany] ADD CONSTRAINT [DF_tblCompany_SortOrder] DEFAULT ((0)) FOR [SortOrder]
GO
ALTER TABLE [dbo].[tblCompany] ADD CONSTRAINT [DF_tblCompany_IPAddress] DEFAULT ('127.0.0.1') FOR [IPAddress]
GO
ALTER TABLE [dbo].[tblCompany] ADD CONSTRAINT [DF_tblCompany_CreatedBy] DEFAULT ('ADMIN') FOR [CreatedBy]
GO
ALTER TABLE [dbo].[tblCompany] ADD CONSTRAINT [DF_tblCompany_DateCreated] DEFAULT (getdate()) FOR [DateCreated]
GO
ALTER TABLE [dbo].[tblCompany] ADD CONSTRAINT [DF_tblCompany_IsDeleted] DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[tblCompany] ADD CONSTRAINT [DF_tblCompany_Id] DEFAULT (newid()) FOR [Id]
GO
ALTER TABLE [dbo].[tblCompany] ADD CONSTRAINT [UQ_tblCompany_CompanyCode] UNIQUE ([CompanyCode])
GO

-- ---------------------------------------------------------
-- 2. tblSite
-- ---------------------------------------------------------
CREATE TABLE [dbo].[tblSite](
	[SiteId] [int] IDENTITY(1,1) NOT NULL,
	[CompanyId] [bigint] NOT NULL,
	[SiteName] [nvarchar](200) NOT NULL,
	[SiteCode] [nvarchar](64) NOT NULL,
	[Domain] [nvarchar](250) NULL,
	[Description] [nvarchar](500) NULL,
	[IsActive] [bit] NOT NULL,
	[IsPublished] [bit] NOT NULL,
	[PublishedBy] [nvarchar](128) NULL,
	[DatePublished] [datetime2](7) NULL,
	[DisplayOnWeb] [bit] NOT NULL,
	[SortOrder] [int] NOT NULL,
	[Tag] [nvarchar](64) NULL,
	[Comments] [nvarchar](256) NULL,
	[IPAddress] [nvarchar](64) NOT NULL,
	[CreatedByUserId] [bigint] NULL,
	[CreatedBy] [nvarchar](128) NOT NULL,
	[DateCreated] [datetime2](7) NOT NULL,
	[UpdatedByUserId] [bigint] NULL,
	[UpdatedBy] [nvarchar](128) NULL,
	[LastUpdated] [datetime2](7) NULL,
	[IsDeleted] [bit] NOT NULL,
	[DeletedBy] [nvarchar](128) NULL,
	[DateDeleted] [datetime2](7) NULL,
	[Id] [nvarchar](64) NOT NULL,
 CONSTRAINT [PK_tblSite_SiteId] PRIMARY KEY CLUSTERED ([SiteId] ASC)
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[tblSite] ADD CONSTRAINT [DF_tblSite_IsActive] DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[tblSite] ADD CONSTRAINT [DF_tblSite_IsPublished] DEFAULT ((1)) FOR [IsPublished]
GO
ALTER TABLE [dbo].[tblSite] ADD CONSTRAINT [DF_tblSite_DisplayOnWeb] DEFAULT ((1)) FOR [DisplayOnWeb]
GO
ALTER TABLE [dbo].[tblSite] ADD CONSTRAINT [DF_tblSite_SortOrder] DEFAULT ((0)) FOR [SortOrder]
GO
ALTER TABLE [dbo].[tblSite] ADD CONSTRAINT [DF_tblSite_IPAddress] DEFAULT ('127.0.0.1') FOR [IPAddress]
GO
ALTER TABLE [dbo].[tblSite] ADD CONSTRAINT [DF_tblSite_CreatedBy] DEFAULT ('ADMIN') FOR [CreatedBy]
GO
ALTER TABLE [dbo].[tblSite] ADD CONSTRAINT [DF_tblSite_DateCreated] DEFAULT (getdate()) FOR [DateCreated]
GO
ALTER TABLE [dbo].[tblSite] ADD CONSTRAINT [DF_tblSite_IsDeleted] DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[tblSite] ADD CONSTRAINT [DF_tblSite_Id] DEFAULT (newid()) FOR [Id]
GO
ALTER TABLE [dbo].[tblSite] ADD CONSTRAINT [UQ_tblSite_Company_SiteCode] UNIQUE ([CompanyId], [SiteCode])
GO
ALTER TABLE [dbo].[tblSite] WITH CHECK ADD CONSTRAINT [FK_tblSite_CompanyId_tblCompany_CompanyId] FOREIGN KEY([CompanyId])
REFERENCES [dbo].[tblCompany] ([CompanyId])
GO
ALTER TABLE [dbo].[tblSite] CHECK CONSTRAINT [FK_tblSite_CompanyId_tblCompany_CompanyId]
GO

-- ---------------------------------------------------------
-- 3. tblRole
-- ---------------------------------------------------------
CREATE TABLE [dbo].[tblRole](
	[RoleId] [bigint] IDENTITY(1,1) NOT NULL,
	[CompanyId] [bigint] NOT NULL,
	[SiteId] [int] NULL,
	[RoleName] [nvarchar](128) NOT NULL,
	[RoleCode] [nvarchar](64) NOT NULL,
	[Description] [nvarchar](500) NULL,
	[IsActive] [bit] NOT NULL,
	[IsPublished] [bit] NOT NULL,
	[PublishedBy] [nvarchar](128) NULL,
	[DatePublished] [datetime2](7) NULL,
	[DisplayOnWeb] [bit] NOT NULL,
	[SortOrder] [int] NOT NULL,
	[Tag] [nvarchar](64) NULL,
	[Comments] [nvarchar](256) NULL,
	[IPAddress] [nvarchar](64) NOT NULL,
	[CreatedByUserId] [bigint] NULL,
	[CreatedBy] [nvarchar](128) NOT NULL,
	[DateCreated] [datetime2](7) NOT NULL,
	[UpdatedByUserId] [bigint] NULL,
	[UpdatedBy] [nvarchar](128) NULL,
	[LastUpdated] [datetime2](7) NULL,
	[IsDeleted] [bit] NOT NULL,
	[DeletedBy] [nvarchar](128) NULL,
	[DateDeleted] [datetime2](7) NULL,
	[Id] [nvarchar](64) NOT NULL,
 CONSTRAINT [PK_tblRole_RoleId] PRIMARY KEY CLUSTERED ([RoleId] ASC)
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[tblRole] ADD CONSTRAINT [DF_tblRole_IsActive] DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[tblRole] ADD CONSTRAINT [DF_tblRole_IsPublished] DEFAULT ((1)) FOR [IsPublished]
GO
ALTER TABLE [dbo].[tblRole] ADD CONSTRAINT [DF_tblRole_DisplayOnWeb] DEFAULT ((1)) FOR [DisplayOnWeb]
GO
ALTER TABLE [dbo].[tblRole] ADD CONSTRAINT [DF_tblRole_SortOrder] DEFAULT ((0)) FOR [SortOrder]
GO
ALTER TABLE [dbo].[tblRole] ADD CONSTRAINT [DF_tblRole_IPAddress] DEFAULT ('127.0.0.1') FOR [IPAddress]
GO
ALTER TABLE [dbo].[tblRole] ADD CONSTRAINT [DF_tblRole_CreatedBy] DEFAULT ('ADMIN') FOR [CreatedBy]
GO
ALTER TABLE [dbo].[tblRole] ADD CONSTRAINT [DF_tblRole_DateCreated] DEFAULT (getdate()) FOR [DateCreated]
GO
ALTER TABLE [dbo].[tblRole] ADD CONSTRAINT [DF_tblRole_IsDeleted] DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[tblRole] ADD CONSTRAINT [DF_tblRole_Id] DEFAULT (newid()) FOR [Id]
GO
ALTER TABLE [dbo].[tblRole] WITH CHECK ADD CONSTRAINT [FK_tblRole_CompanyId_tblCompany_CompanyId] FOREIGN KEY([CompanyId])
REFERENCES [dbo].[tblCompany] ([CompanyId])
GO
ALTER TABLE [dbo].[tblRole] CHECK CONSTRAINT [FK_tblRole_CompanyId_tblCompany_CompanyId]
GO
ALTER TABLE [dbo].[tblRole] WITH CHECK ADD CONSTRAINT [FK_tblRole_SiteId_tblSite_SiteId] FOREIGN KEY([SiteId])
REFERENCES [dbo].[tblSite] ([SiteId])
GO
ALTER TABLE [dbo].[tblRole] CHECK CONSTRAINT [FK_tblRole_SiteId_tblSite_SiteId]
GO

-- ---------------------------------------------------------
-- 4. tblUser
-- ---------------------------------------------------------
CREATE TABLE [dbo].[tblUser](
	[UserId] [bigint] IDENTITY(1,1) NOT NULL,
	[CompanyId] [bigint] NOT NULL,
	[SiteId] [int] NULL,
	[RoleId] [bigint] NOT NULL,
	[UserName] [nvarchar](128) NOT NULL,
	[Email] [nvarchar](150) NOT NULL,
	[MobileNumber] [nvarchar](20) NULL,
	[PasswordHash] [nvarchar](500) NOT NULL,
	[PasswordSalt] [nvarchar](200) NULL,
	[IsActive] [bit] NOT NULL,
	[IsLocked] [bit] NOT NULL,
	[FailedLoginAttempts] [int] NOT NULL,
	[LockoutUntil] [datetime2](7) NULL,
	[LastLoginDate] [datetime2](7) NULL,
	[PasswordChangedDate] [datetime2](7) NOT NULL,
	[MustChangePassword] [bit] NOT NULL,
	[IsPublished] [bit] NOT NULL,
	[PublishedBy] [nvarchar](128) NULL,
	[DatePublished] [datetime2](7) NULL,
	[DisplayOnWeb] [bit] NOT NULL,
	[SortOrder] [int] NOT NULL,
	[Tag] [nvarchar](64) NULL,
	[Comments] [nvarchar](256) NULL,
	[IPAddress] [nvarchar](64) NOT NULL,
	[CreatedByUserId] [bigint] NULL,
	[CreatedBy] [nvarchar](128) NOT NULL,
	[DateCreated] [datetime2](7) NOT NULL,
	[UpdatedByUserId] [bigint] NULL,
	[UpdatedBy] [nvarchar](128) NULL,
	[LastUpdated] [datetime2](7) NULL,
	[IsDeleted] [bit] NOT NULL,
	[DeletedBy] [nvarchar](128) NULL,
	[DateDeleted] [datetime2](7) NULL,
	[Id] [nvarchar](64) NOT NULL,
 CONSTRAINT [PK_tblUser_UserId] PRIMARY KEY CLUSTERED ([UserId] ASC)
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[tblUser] ADD CONSTRAINT [DF_tblUser_IsActive] DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[tblUser] ADD CONSTRAINT [DF_tblUser_IsLocked] DEFAULT ((0)) FOR [IsLocked]
GO
ALTER TABLE [dbo].[tblUser] ADD CONSTRAINT [DF_tblUser_FailedLoginAttempts] DEFAULT ((0)) FOR [FailedLoginAttempts]
GO
ALTER TABLE [dbo].[tblUser] ADD CONSTRAINT [DF_tblUser_PasswordChangedDate] DEFAULT (getdate()) FOR [PasswordChangedDate]
GO
ALTER TABLE [dbo].[tblUser] ADD CONSTRAINT [DF_tblUser_MustChangePassword] DEFAULT ((0)) FOR [MustChangePassword]
GO
ALTER TABLE [dbo].[tblUser] ADD CONSTRAINT [DF_tblUser_IsPublished] DEFAULT ((1)) FOR [IsPublished]
GO
ALTER TABLE [dbo].[tblUser] ADD CONSTRAINT [DF_tblUser_DisplayOnWeb] DEFAULT ((0)) FOR [DisplayOnWeb]
GO
ALTER TABLE [dbo].[tblUser] ADD CONSTRAINT [DF_tblUser_SortOrder] DEFAULT ((0)) FOR [SortOrder]
GO
ALTER TABLE [dbo].[tblUser] ADD CONSTRAINT [DF_tblUser_IPAddress] DEFAULT ('127.0.0.1') FOR [IPAddress]
GO
ALTER TABLE [dbo].[tblUser] ADD CONSTRAINT [DF_tblUser_CreatedBy] DEFAULT ('ADMIN') FOR [CreatedBy]
GO
ALTER TABLE [dbo].[tblUser] ADD CONSTRAINT [DF_tblUser_DateCreated] DEFAULT (getdate()) FOR [DateCreated]
GO
ALTER TABLE [dbo].[tblUser] ADD CONSTRAINT [DF_tblUser_IsDeleted] DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[tblUser] ADD CONSTRAINT [DF_tblUser_Id] DEFAULT (newid()) FOR [Id]
GO
ALTER TABLE [dbo].[tblUser] WITH CHECK ADD CONSTRAINT [FK_tblUser_CompanyId_tblCompany_CompanyId] FOREIGN KEY([CompanyId])
REFERENCES [dbo].[tblCompany] ([CompanyId])
GO
ALTER TABLE [dbo].[tblUser] CHECK CONSTRAINT [FK_tblUser_CompanyId_tblCompany_CompanyId]
GO
ALTER TABLE [dbo].[tblUser] WITH CHECK ADD CONSTRAINT [FK_tblUser_SiteId_tblSite_SiteId] FOREIGN KEY([SiteId])
REFERENCES [dbo].[tblSite] ([SiteId])
GO
ALTER TABLE [dbo].[tblUser] CHECK CONSTRAINT [FK_tblUser_SiteId_tblSite_SiteId]
GO
ALTER TABLE [dbo].[tblUser] WITH CHECK ADD CONSTRAINT [FK_tblUser_RoleId_tblRole_RoleId] FOREIGN KEY([RoleId])
REFERENCES [dbo].[tblRole] ([RoleId])
GO
ALTER TABLE [dbo].[tblUser] CHECK CONSTRAINT [FK_tblUser_RoleId_tblRole_RoleId]
GO

-- ---------------------------------------------------------
-- 5. tblModule
-- ---------------------------------------------------------
CREATE TABLE [dbo].[tblModule](
	[ModuleId] [bigint] IDENTITY(1,1) NOT NULL,
	[CompanyId] [bigint] NOT NULL,
	[SiteId] [int] NULL,
	[ParentModuleId] [bigint] NULL,
	[ModuleName] [nvarchar](128) NOT NULL,
	[ModuleCode] [nvarchar](64) NOT NULL,
	[Route] [nvarchar](250) NULL,
	[Icon] [nvarchar](100) NULL,
	[IsMenu] [bit] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[IsPublished] [bit] NOT NULL,
	[PublishedBy] [nvarchar](128) NULL,
	[DatePublished] [datetime2](7) NULL,
	[DisplayOnWeb] [bit] NOT NULL,
	[SortOrder] [int] NOT NULL,
	[Tag] [nvarchar](64) NULL,
	[Comments] [nvarchar](256) NULL,
	[IPAddress] [nvarchar](64) NOT NULL,
	[CreatedByUserId] [bigint] NULL,
	[CreatedBy] [nvarchar](128) NOT NULL,
	[DateCreated] [datetime2](7) NOT NULL,
	[UpdatedByUserId] [bigint] NULL,
	[UpdatedBy] [nvarchar](128) NULL,
	[LastUpdated] [datetime2](7) NULL,
	[IsDeleted] [bit] NOT NULL,
	[DeletedBy] [nvarchar](128) NULL,
	[DateDeleted] [datetime2](7) NULL,
	[Id] [nvarchar](64) NOT NULL,
 CONSTRAINT [PK_tblModule_ModuleId] PRIMARY KEY CLUSTERED ([ModuleId] ASC)
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[tblModule] ADD CONSTRAINT [DF_tblModule_IsMenu] DEFAULT ((1)) FOR [IsMenu]
GO
ALTER TABLE [dbo].[tblModule] ADD CONSTRAINT [DF_tblModule_IsActive] DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[tblModule] ADD CONSTRAINT [DF_tblModule_IsPublished] DEFAULT ((1)) FOR [IsPublished]
GO
ALTER TABLE [dbo].[tblModule] ADD CONSTRAINT [DF_tblModule_DisplayOnWeb] DEFAULT ((1)) FOR [DisplayOnWeb]
GO
ALTER TABLE [dbo].[tblModule] ADD CONSTRAINT [DF_tblModule_SortOrder] DEFAULT ((0)) FOR [SortOrder]
GO
ALTER TABLE [dbo].[tblModule] ADD CONSTRAINT [DF_tblModule_IPAddress] DEFAULT ('127.0.0.1') FOR [IPAddress]
GO
ALTER TABLE [dbo].[tblModule] ADD CONSTRAINT [DF_tblModule_CreatedBy] DEFAULT ('ADMIN') FOR [CreatedBy]
GO
ALTER TABLE [dbo].[tblModule] ADD CONSTRAINT [DF_tblModule_DateCreated] DEFAULT (getdate()) FOR [DateCreated]
GO
ALTER TABLE [dbo].[tblModule] ADD CONSTRAINT [DF_tblModule_IsDeleted] DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[tblModule] ADD CONSTRAINT [DF_tblModule_Id] DEFAULT (newid()) FOR [Id]
GO
ALTER TABLE [dbo].[tblModule] WITH CHECK ADD CONSTRAINT [FK_tblModule_CompanyId_tblCompany_CompanyId] FOREIGN KEY([CompanyId])
REFERENCES [dbo].[tblCompany] ([CompanyId])
GO
ALTER TABLE [dbo].[tblModule] CHECK CONSTRAINT [FK_tblModule_CompanyId_tblCompany_CompanyId]
GO
ALTER TABLE [dbo].[tblModule] WITH CHECK ADD CONSTRAINT [FK_tblModule_SiteId_tblSite_SiteId] FOREIGN KEY([SiteId])
REFERENCES [dbo].[tblSite] ([SiteId])
GO
ALTER TABLE [dbo].[tblModule] CHECK CONSTRAINT [FK_tblModule_SiteId_tblSite_SiteId]
GO
ALTER TABLE [dbo].[tblModule] WITH CHECK ADD CONSTRAINT [FK_tblModule_ParentModuleId_tblModule_ModuleId] FOREIGN KEY([ParentModuleId])
REFERENCES [dbo].[tblModule] ([ModuleId])
GO
ALTER TABLE [dbo].[tblModule] CHECK CONSTRAINT [FK_tblModule_ParentModuleId_tblModule_ModuleId]
GO

-- ---------------------------------------------------------
-- 6. tblPermission
-- ---------------------------------------------------------
CREATE TABLE [dbo].[tblPermission](
	[PermissionId] [int] IDENTITY(1,1) NOT NULL,
	[PermissionName] [nvarchar](128) NOT NULL,
	[PermissionCode] [nvarchar](64) NOT NULL,
	[Description] [nvarchar](250) NULL,
	[IsActive] [bit] NOT NULL,
	[IsPublished] [bit] NOT NULL,
	[PublishedBy] [nvarchar](128) NULL,
	[DatePublished] [datetime2](7) NULL,
	[DisplayOnWeb] [bit] NOT NULL,
	[SortOrder] [int] NOT NULL,
	[Tag] [nvarchar](64) NULL,
	[Comments] [nvarchar](256) NULL,
	[IPAddress] [nvarchar](64) NOT NULL,
	[CreatedByUserId] [bigint] NULL,
	[CreatedBy] [nvarchar](128) NOT NULL,
	[DateCreated] [datetime2](7) NOT NULL,
	[UpdatedByUserId] [bigint] NULL,
	[UpdatedBy] [nvarchar](128) NULL,
	[LastUpdated] [datetime2](7) NULL,
	[IsDeleted] [bit] NOT NULL,
	[DeletedBy] [nvarchar](128) NULL,
	[DateDeleted] [datetime2](7) NULL,
	[Id] [nvarchar](64) NOT NULL,
 CONSTRAINT [PK_tblPermission_PermissionId] PRIMARY KEY CLUSTERED ([PermissionId] ASC)
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[tblPermission] ADD CONSTRAINT [DF_tblPermission_IsActive] DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[tblPermission] ADD CONSTRAINT [DF_tblPermission_IsPublished] DEFAULT ((1)) FOR [IsPublished]
GO
ALTER TABLE [dbo].[tblPermission] ADD CONSTRAINT [DF_tblPermission_DisplayOnWeb] DEFAULT ((0)) FOR [DisplayOnWeb]
GO
ALTER TABLE [dbo].[tblPermission] ADD CONSTRAINT [DF_tblPermission_SortOrder] DEFAULT ((0)) FOR [SortOrder]
GO
ALTER TABLE [dbo].[tblPermission] ADD CONSTRAINT [DF_tblPermission_IPAddress] DEFAULT ('127.0.0.1') FOR [IPAddress]
GO
ALTER TABLE [dbo].[tblPermission] ADD CONSTRAINT [DF_tblPermission_CreatedBy] DEFAULT ('ADMIN') FOR [CreatedBy]
GO
ALTER TABLE [dbo].[tblPermission] ADD CONSTRAINT [DF_tblPermission_DateCreated] DEFAULT (getdate()) FOR [DateCreated]
GO
ALTER TABLE [dbo].[tblPermission] ADD CONSTRAINT [DF_tblPermission_IsDeleted] DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[tblPermission] ADD CONSTRAINT [DF_tblPermission_Id] DEFAULT (newid()) FOR [Id]
GO
ALTER TABLE [dbo].[tblPermission] ADD CONSTRAINT [UQ_tblPermission_PermissionCode] UNIQUE ([PermissionCode])
GO

-- ---------------------------------------------------------
-- 7. tblRolePermission
-- ---------------------------------------------------------
CREATE TABLE [dbo].[tblRolePermission](
	[RolePermissionId] [bigint] IDENTITY(1,1) NOT NULL,
	[RoleId] [bigint] NOT NULL,
	[ModuleId] [bigint] NOT NULL,
	[PermissionId] [int] NOT NULL,
	[IsAllowed] [bit] NOT NULL,
	[IsPublished] [bit] NOT NULL,
	[PublishedBy] [nvarchar](128) NULL,
	[DatePublished] [datetime2](7) NULL,
	[DisplayOnWeb] [bit] NOT NULL,
	[SortOrder] [int] NOT NULL,
	[Tag] [nvarchar](64) NULL,
	[Comments] [nvarchar](256) NULL,
	[IPAddress] [nvarchar](64) NOT NULL,
	[CreatedByUserId] [bigint] NULL,
	[CreatedBy] [nvarchar](128) NOT NULL,
	[DateCreated] [datetime2](7) NOT NULL,
	[UpdatedByUserId] [bigint] NULL,
	[UpdatedBy] [nvarchar](128) NULL,
	[LastUpdated] [datetime2](7) NULL,
	[IsDeleted] [bit] NOT NULL,
	[DeletedBy] [nvarchar](128) NULL,
	[DateDeleted] [datetime2](7) NULL,
	[Id] [nvarchar](64) NOT NULL,
 CONSTRAINT [PK_tblRolePermission_RolePermissionId] PRIMARY KEY CLUSTERED ([RolePermissionId] ASC)
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[tblRolePermission] ADD CONSTRAINT [DF_tblRolePermission_IsAllowed] DEFAULT ((1)) FOR [IsAllowed]
GO
ALTER TABLE [dbo].[tblRolePermission] ADD CONSTRAINT [DF_tblRolePermission_IsPublished] DEFAULT ((1)) FOR [IsPublished]
GO
ALTER TABLE [dbo].[tblRolePermission] ADD CONSTRAINT [DF_tblRolePermission_DisplayOnWeb] DEFAULT ((0)) FOR [DisplayOnWeb]
GO
ALTER TABLE [dbo].[tblRolePermission] ADD CONSTRAINT [DF_tblRolePermission_SortOrder] DEFAULT ((0)) FOR [SortOrder]
GO
ALTER TABLE [dbo].[tblRolePermission] ADD CONSTRAINT [DF_tblRolePermission_IPAddress] DEFAULT ('127.0.0.1') FOR [IPAddress]
GO
ALTER TABLE [dbo].[tblRolePermission] ADD CONSTRAINT [DF_tblRolePermission_CreatedBy] DEFAULT ('ADMIN') FOR [CreatedBy]
GO
ALTER TABLE [dbo].[tblRolePermission] ADD CONSTRAINT [DF_tblRolePermission_DateCreated] DEFAULT (getdate()) FOR [DateCreated]
GO
ALTER TABLE [dbo].[tblRolePermission] ADD CONSTRAINT [DF_tblRolePermission_IsDeleted] DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[tblRolePermission] ADD CONSTRAINT [DF_tblRolePermission_Id] DEFAULT (newid()) FOR [Id]
GO
ALTER TABLE [dbo].[tblRolePermission] ADD CONSTRAINT [UQ_tblRolePermission_Composite] UNIQUE ([RoleId], [ModuleId], [PermissionId])
GO
ALTER TABLE [dbo].[tblRolePermission] WITH CHECK ADD CONSTRAINT [FK_tblRolePermission_RoleId_tblRole_RoleId] FOREIGN KEY([RoleId])
REFERENCES [dbo].[tblRole] ([RoleId])
GO
ALTER TABLE [dbo].[tblRolePermission] CHECK CONSTRAINT [FK_tblRolePermission_RoleId_tblRole_RoleId]
GO
ALTER TABLE [dbo].[tblRolePermission] WITH CHECK ADD CONSTRAINT [FK_tblRolePermission_ModuleId_tblModule_ModuleId] FOREIGN KEY([ModuleId])
REFERENCES [dbo].[tblModule] ([ModuleId])
GO
ALTER TABLE [dbo].[tblRolePermission] CHECK CONSTRAINT [FK_tblRolePermission_ModuleId_tblModule_ModuleId]
GO
ALTER TABLE [dbo].[tblRolePermission] WITH CHECK ADD CONSTRAINT [FK_tblRolePermission_PermissionId_tblPermission_PermissionId] FOREIGN KEY([PermissionId])
REFERENCES [dbo].[tblPermission] ([PermissionId])
GO
ALTER TABLE [dbo].[tblRolePermission] CHECK CONSTRAINT [FK_tblRolePermission_PermissionId_tblPermission_PermissionId]
GO

-- ---------------------------------------------------------
-- 8. tblRefreshToken
-- ---------------------------------------------------------
CREATE TABLE [dbo].[tblRefreshToken](
	[RefreshTokenId] [bigint] IDENTITY(1,1) NOT NULL,
	[UserId] [bigint] NOT NULL,
	[Token] [nvarchar](500) NOT NULL,
	[TokenExpiryDate] [datetime2](7) NOT NULL,
	[IsRevoked] [bit] NOT NULL,
	[RevokedDate] [datetime2](7) NULL,
	[ReplacedByToken] [nvarchar](500) NULL,
	[IPAddress] [nvarchar](64) NOT NULL,
	[CreatedByUserId] [bigint] NULL,
	[CreatedBy] [nvarchar](128) NOT NULL,
	[DateCreated] [datetime2](7) NOT NULL,
	[UpdatedByUserId] [bigint] NULL,
	[UpdatedBy] [nvarchar](128) NULL,
	[LastUpdated] [datetime2](7) NULL,
	[IsDeleted] [bit] NOT NULL,
	[DeletedBy] [nvarchar](128) NULL,
	[DateDeleted] [datetime2](7) NULL,
	[Id] [nvarchar](64) NOT NULL,
 CONSTRAINT [PK_tblRefreshToken_RefreshTokenId] PRIMARY KEY CLUSTERED ([RefreshTokenId] ASC)
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[tblRefreshToken] ADD CONSTRAINT [DF_tblRefreshToken_IsRevoked] DEFAULT ((0)) FOR [IsRevoked]
GO
ALTER TABLE [dbo].[tblRefreshToken] ADD CONSTRAINT [DF_tblRefreshToken_IPAddress] DEFAULT ('127.0.0.1') FOR [IPAddress]
GO
ALTER TABLE [dbo].[tblRefreshToken] ADD CONSTRAINT [DF_tblRefreshToken_CreatedBy] DEFAULT ('ADMIN') FOR [CreatedBy]
GO
ALTER TABLE [dbo].[tblRefreshToken] ADD CONSTRAINT [DF_tblRefreshToken_DateCreated] DEFAULT (getdate()) FOR [DateCreated]
GO
ALTER TABLE [dbo].[tblRefreshToken] ADD CONSTRAINT [DF_tblRefreshToken_IsDeleted] DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[tblRefreshToken] ADD CONSTRAINT [DF_tblRefreshToken_Id] DEFAULT (newid()) FOR [Id]
GO
ALTER TABLE [dbo].[tblRefreshToken] ADD CONSTRAINT [UQ_tblRefreshToken_Token] UNIQUE ([Token])
GO
ALTER TABLE [dbo].[tblRefreshToken] WITH CHECK ADD CONSTRAINT [FK_tblRefreshToken_UserId_tblUser_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[tblUser] ([UserId])
GO
ALTER TABLE [dbo].[tblRefreshToken] CHECK CONSTRAINT [FK_tblRefreshToken_UserId_tblUser_UserId]
GO

-- ---------------------------------------------------------
-- 9. tblLoginHistory
-- ---------------------------------------------------------
CREATE TABLE [dbo].[tblLoginHistory](
	[LoginHistoryId] [bigint] IDENTITY(1,1) NOT NULL,
	[UserId] [bigint] NULL,
	[LoginDate] [datetime2](7) NOT NULL,
	[LogoutDate] [datetime2](7) NULL,
	[IPAddress] [nvarchar](64) NOT NULL,
	[UserAgent] [nvarchar](500) NULL,
	[IsSuccessful] [bit] NOT NULL,
	[FailureReason] [nvarchar](250) NULL,
	[CreatedByUserId] [bigint] NULL,
	[CreatedBy] [nvarchar](128) NOT NULL,
	[DateCreated] [datetime2](7) NOT NULL,
	[IsDeleted] [bit] NOT NULL,
	[Id] [nvarchar](64) NOT NULL,
 CONSTRAINT [PK_tblLoginHistory_LoginHistoryId] PRIMARY KEY CLUSTERED ([LoginHistoryId] ASC)
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[tblLoginHistory] ADD CONSTRAINT [DF_tblLoginHistory_LoginDate] DEFAULT (getdate()) FOR [LoginDate]
GO
ALTER TABLE [dbo].[tblLoginHistory] ADD CONSTRAINT [DF_tblLoginHistory_IPAddress] DEFAULT ('127.0.0.1') FOR [IPAddress]
GO
ALTER TABLE [dbo].[tblLoginHistory] ADD CONSTRAINT [DF_tblLoginHistory_CreatedBy] DEFAULT ('ADMIN') FOR [CreatedBy]
GO
ALTER TABLE [dbo].[tblLoginHistory] ADD CONSTRAINT [DF_tblLoginHistory_DateCreated] DEFAULT (getdate()) FOR [DateCreated]
GO
ALTER TABLE [dbo].[tblLoginHistory] ADD CONSTRAINT [DF_tblLoginHistory_IsDeleted] DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[tblLoginHistory] ADD CONSTRAINT [DF_tblLoginHistory_Id] DEFAULT (newid()) FOR [Id]
GO
ALTER TABLE [dbo].[tblLoginHistory] WITH CHECK ADD CONSTRAINT [FK_tblLoginHistory_UserId_tblUser_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[tblUser] ([UserId])
GO
ALTER TABLE [dbo].[tblLoginHistory] CHECK CONSTRAINT [FK_tblLoginHistory_UserId_tblUser_UserId]
GO

-- =========================================================================================
-- SECTION 3: PERFORMANCE INDEXES
-- =========================================================================================

-- tblUser Lookups
CREATE UNIQUE NONCLUSTERED INDEX [UQ_IX_tblUser_UserName] 
ON [dbo].[tblUser]([UserName]) 
WHERE [IsDeleted] = 0;
GO

CREATE UNIQUE NONCLUSTERED INDEX [UQ_IX_tblUser_Email] 
ON [dbo].[tblUser]([Email]) 
WHERE [IsDeleted] = 0;
GO

CREATE NONCLUSTERED INDEX [IX_tblUser_LoginLookup] 
ON [dbo].[tblUser]([IsActive], [IsDeleted]) 
INCLUDE ([UserId], [UserName], [Email], [PasswordHash], [RoleId], [CompanyId], [SiteId], [IsLocked], [FailedLoginAttempts], [LockoutUntil], [Id]);
GO

-- tblRole & tblModule Lookups
CREATE NONCLUSTERED INDEX [IX_tblRole_Company_Site] 
ON [dbo].[tblRole]([CompanyId], [SiteId], [RoleCode]) 
WHERE [IsDeleted] = 0;
GO

CREATE NONCLUSTERED INDEX [IX_tblModule_Hierarchy] 
ON [dbo].[tblModule]([ParentModuleId], [SortOrder], [IsMenu], [IsActive]) 
WHERE [IsDeleted] = 0;
GO

-- tblRolePermission Fast Matrix Retrieval
CREATE NONCLUSTERED INDEX [IX_tblRolePermission_Lookup] 
ON [dbo].[tblRolePermission]([RoleId], [IsAllowed], [IsDeleted]) 
INCLUDE ([ModuleId], [PermissionId]);
GO

-- tblRefreshToken Validation
CREATE NONCLUSTERED INDEX [IX_tblRefreshToken_Validation] 
ON [dbo].[tblRefreshToken]([UserId], [IsRevoked], [TokenExpiryDate]);
GO

-- Guid Id Index on all tables for external lookups
CREATE NONCLUSTERED INDEX [IX_tblCompany_Id] ON [dbo].[tblCompany]([Id]);
CREATE NONCLUSTERED INDEX [IX_tblSite_Id] ON [dbo].[tblSite]([Id]);
CREATE NONCLUSTERED INDEX [IX_tblRole_Id] ON [dbo].[tblRole]([Id]);
CREATE NONCLUSTERED INDEX [IX_tblUser_Id] ON [dbo].[tblUser]([Id]);
CREATE NONCLUSTERED INDEX [IX_tblModule_Id] ON [dbo].[tblModule]([Id]);
CREATE NONCLUSTERED INDEX [IX_tblPermission_Id] ON [dbo].[tblPermission]([Id]);
CREATE NONCLUSTERED INDEX [IX_tblRolePermission_Id] ON [dbo].[tblRolePermission]([Id]);
CREATE NONCLUSTERED INDEX [IX_tblRefreshToken_Id] ON [dbo].[tblRefreshToken]([Id]);
CREATE NONCLUSTERED INDEX [IX_tblLoginHistory_Id] ON [dbo].[tblLoginHistory]([Id]);
GO

-- =========================================================================================
-- SECTION 4: SEED DATA INSERTION
-- =========================================================================================

-- 1. Company: Anand Nagar City
INSERT INTO [dbo].[tblCompany] ([CompanyName], [CompanyCode], [Description], [IsActive], [DisplayOnWeb], [SortOrder])
VALUES (N'Anand Nagar City', N'ANC', N'Anand Nagar (Pharenda), Maharajganj, UP', 1, 1, 1);

DECLARE @CompanyId BIGINT = SCOPE_IDENTITY();

-- 2. Site: Anand Nagar City Portal
INSERT INTO [dbo].[tblSite] ([CompanyId], [SiteName], [SiteCode], [Domain], [Description], [IsActive], [DisplayOnWeb], [SortOrder])
VALUES (@CompanyId, N'Anand Nagar City Portal', N'ANC_PORTAL', N'anandnagar.city', N'Main Official Portal', 1, 1, 1);

DECLARE @SiteId INT = SCOPE_IDENTITY();

-- 3. Core Permissions (VIEW, ADD, EDIT, DELETE, EXPORT)
INSERT INTO [dbo].[tblPermission] ([PermissionName], [PermissionCode], [Description], [IsActive], [SortOrder]) VALUES
(N'View',   N'VIEW',   N'Read and view module records', 1, 1),
(N'Add',    N'ADD',    N'Create new records', 1, 2),
(N'Edit',   N'EDIT',   N'Update existing records', 1, 3),
(N'Delete', N'DELETE', N'Soft-delete records', 1, 4),
(N'Export', N'EXPORT', N'Export data to Excel/PDF', 1, 5);

-- 4. Foundation Modules
INSERT INTO [dbo].[tblModule] ([CompanyId], [SiteId], [ParentModuleId], [ModuleName], [ModuleCode], [Route], [Icon], [SortOrder], [IsMenu], [IsActive]) VALUES
(@CompanyId, @SiteId, NULL, N'Dashboard',     N'DASHBOARD',  N'/admin/dashboard',  N'bi-speedometer2',       1, 1, 1),
(@CompanyId, @SiteId, NULL, N'Users',         N'USERS',      N'/admin/users',      N'bi-people',             2, 1, 1),
(@CompanyId, @SiteId, NULL, N'Roles',         N'ROLES',      N'/admin/roles',      N'bi-shield-check',       3, 1, 1),
(@CompanyId, @SiteId, NULL, N'Banners',       N'BANNERS',    N'/admin/banners',    N'bi-images',             4, 1, 1),
(@CompanyId, @SiteId, NULL, N'Pages',         N'PAGES',      N'/admin/pages',      N'bi-file-earmark-text',  5, 1, 1),
(@CompanyId, @SiteId, NULL, N'News',          N'NEWS',       N'/admin/news',       N'bi-newspaper',          6, 1, 1),
(@CompanyId, @SiteId, NULL, N'Events',        N'EVENTS',     N'/admin/events',     N'bi-calendar-event',     7, 1, 1),
(@CompanyId, @SiteId, NULL, N'Directory',     N'DIRECTORY',  N'/admin/directory',  N'bi-journal-bookmark',   8, 1, 1),
(@CompanyId, @SiteId, NULL, N'Categories',    N'CATEGORIES', N'/admin/categories', N'bi-tags',               9, 1, 1),
(@CompanyId, @SiteId, NULL, N'Albums',        N'ALBUMS',     N'/admin/albums',     N'bi-collection',        10, 1, 1),
(@CompanyId, @SiteId, NULL, N'Media Library', N'MEDIA',      N'/admin/media',      N'bi-film',              11, 1, 1),
(@CompanyId, @SiteId, NULL, N'Products',      N'PRODUCTS',   N'/admin/products',   N'bi-box-seam',          12, 1, 1),
(@CompanyId, @SiteId, NULL, N'Enquiries',     N'ENQUIRIES',  N'/admin/enquiries',  N'bi-envelope',          13, 1, 1),
(@CompanyId, @SiteId, NULL, N'Settings',      N'SETTINGS',   N'/admin/settings',   N'bi-gear',              14, 1, 1);

-- 5. Administrator Role
INSERT INTO [dbo].[tblRole] ([CompanyId], [SiteId], [RoleName], [RoleCode], [Description], [IsActive], [SortOrder])
VALUES (@CompanyId, @SiteId, N'Administrator', N'ADMIN', N'Full System Administrative Access', 1, 1);

DECLARE @RoleId BIGINT = SCOPE_IDENTITY();

-- 6. Grant Administrator All Permissions Across All Modules
INSERT INTO [dbo].[tblRolePermission] ([RoleId], [ModuleId], [PermissionId], [IsAllowed], [SortOrder])
SELECT 
    @RoleId,
    m.[ModuleId],
    p.[PermissionId],
    1,
    0
FROM [dbo].[tblModule] m
CROSS JOIN [dbo].[tblPermission] p
WHERE m.[CompanyId] = @CompanyId;
GO

