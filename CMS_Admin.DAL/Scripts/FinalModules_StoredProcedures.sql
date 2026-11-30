-- =========================================================================
-- FINAL 4 MODULES: CATEGORIES, BUSINESS DIRECTORY, PRODUCTS, CONTACT ENQUIRIES
-- Database: Mahesh_CMS
-- Server:   172.22.8.250
-- =========================================================================

-- =========================================================================
-- 1. MODULE: MASTER CATEGORIES (tblCategory)
-- =========================================================================

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblCategory')
BEGIN
    CREATE TABLE [dbo].[tblCategory] (
        [CategoryId]        INT IDENTITY(1,1) NOT NULL,
        [CompanyId]         BIGINT NOT NULL DEFAULT 1,
        [SiteId]            INT NULL DEFAULT 1,
        [CategoryName]      NVARCHAR(120) NOT NULL,
        [CategoryCode]      NVARCHAR(60) NOT NULL,
        [ModuleType]        NVARCHAR(50) NOT NULL DEFAULT 'General', -- 'Directory', 'Product', 'General'
        [ParentCategoryId]  INT NULL,
        [Description]       NVARCHAR(500) NULL,
        [Icon]              NVARCHAR(100) NULL,
        [ImageUrl]          NVARCHAR(500) NULL,
        [DisplayOrder]      INT NOT NULL DEFAULT 0,
        [Status]            NVARCHAR(50) NOT NULL DEFAULT 'Active',
        [IsActive]          BIT NOT NULL DEFAULT 1,
        [IPAddress]         NVARCHAR(64) NOT NULL DEFAULT '127.0.0.1',
        [CreatedBy]         NVARCHAR(128) NOT NULL DEFAULT 'ADMIN',
        [DateCreated]       DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        [UpdatedBy]         NVARCHAR(128) NULL,
        [LastUpdated]       DATETIME2 NULL,
        [IsDeleted]         BIT NOT NULL DEFAULT 0,
        [DeletedBy]         NVARCHAR(128) NULL,
        [DateDeleted]       DATETIME2 NULL,
        [Id]                NVARCHAR(64) NOT NULL DEFAULT NEWID(),

        CONSTRAINT [PK_tblCategory] PRIMARY KEY CLUSTERED ([CategoryId] ASC)
    );

    CREATE NONCLUSTERED INDEX [IX_tblCategory_Filters] 
    ON [dbo].[tblCategory] ([IsDeleted], [ModuleType], [IsActive], [DisplayOrder]);
END;
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[tblCategory])
BEGIN
    INSERT INTO [dbo].[tblCategory] 
    ([CategoryName], [CategoryCode], [ModuleType], [Description], [Icon], [DisplayOrder], [Status], [IsActive], [CreatedBy])
    VALUES
        ('Restaurants & Cafes', 'FOOD_DINING', 'Directory', 'Food, restaurants, and eateries in Anand Nagar', 'bi-cup-hot', 1, 'Active', 1, 'SEED'),
        ('Healthcare & Hospitals', 'HEALTHCARE', 'Directory', 'Hospitals, clinics, and pharmacies', 'bi-hospital', 2, 'Active', 1, 'SEED'),
        ('Shopping & Retail', 'RETAIL', 'Directory', 'Supermarkets, apparel, and retail shops', 'bi-shop', 3, 'Active', 1, 'SEED'),
        ('Education & Schools', 'EDUCATION', 'Directory', 'Schools, colleges, and training institutes', 'bi-mortarboard', 4, 'Active', 1, 'SEED'),
        ('Automobile & Transport', 'AUTOMOBILE', 'Directory', 'Vehicle service, rentals, and spare parts', 'bi-car-front', 5, 'Active', 1, 'SEED'),
        ('Electronics & Gadgets', 'ELECTRONICS', 'Product', 'Smartphones, home appliances, and gadgets', 'bi-laptop', 6, 'Active', 1, 'SEED'),
        ('Groceries & Essentials', 'GROCERIES', 'Product', 'Fresh produce, daily groceries, and organic food', 'bi-basket', 7, 'Active', 1, 'SEED'),
        ('Home & Furniture', 'HOME_FURNITURE', 'Product', 'Home decor, furniture, and kitchenware', 'bi-house-heart', 8, 'Active', 1, 'SEED'),
        ('Services & Consulting', 'SERVICES', 'General', 'Legal, accounting, and professional services', 'bi-briefcase', 9, 'Active', 1, 'SEED');
END;
GO

-- Stored Procedures: Category
CREATE OR ALTER PROCEDURE [dbo].[use_Category_GetAll]
    @SearchText NVARCHAR(100) = NULL,
    @ModuleType NVARCHAR(50) = NULL,
    @Status NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        c.[CategoryId], c.[CompanyId], c.[SiteId], c.[CategoryName], c.[CategoryCode],
        c.[ModuleType], c.[ParentCategoryId], c.[Description], c.[Icon], c.[ImageUrl],
        c.[DisplayOrder], c.[Status], c.[IsActive], c.[DateCreated], c.[LastUpdated], c.[Id]
    FROM [dbo].[tblCategory] c WITH (NOLOCK)
    WHERE c.[IsDeleted] = 0
      AND (@SearchText IS NULL OR LTRIM(RTRIM(@SearchText)) = '' 
           OR c.[CategoryName] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
           OR c.[CategoryCode] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%')
      AND (@ModuleType IS NULL OR @ModuleType = '' OR @ModuleType = 'All' OR c.[ModuleType] = @ModuleType)
      AND (@Status IS NULL OR @Status = '' OR @Status = 'All' OR c.[Status] = @Status)
    ORDER BY c.[DisplayOrder] ASC, c.[CategoryName] ASC;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Category_GetById]
    @CategoryId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        c.[CategoryId], c.[CompanyId], c.[SiteId], c.[CategoryName], c.[CategoryCode],
        c.[ModuleType], c.[ParentCategoryId], c.[Description], c.[Icon], c.[ImageUrl],
        c.[DisplayOrder], c.[Status], c.[IsActive], c.[DateCreated], c.[CreatedBy],
        c.[LastUpdated], c.[UpdatedBy], c.[Id]
    FROM [dbo].[tblCategory] c WITH (NOLOCK)
    WHERE c.[CategoryId] = @CategoryId AND c.[IsDeleted] = 0;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Category_Create]
    @CompanyId BIGINT = 1,
    @SiteId INT = 1,
    @CategoryName NVARCHAR(120),
    @CategoryCode NVARCHAR(60),
    @ModuleType NVARCHAR(50) = 'General',
    @ParentCategoryId INT = NULL,
    @Description NVARCHAR(500) = NULL,
    @Icon NVARCHAR(100) = NULL,
    @ImageUrl NVARCHAR(500) = NULL,
    @DisplayOrder INT = 0,
    @Status NVARCHAR(50) = 'Active',
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @CreatedBy NVARCHAR(128) = 'ADMIN',
    @NewCategoryId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @IsActive BIT = CASE WHEN @Status = 'Active' THEN 1 ELSE 0 END;

    INSERT INTO [dbo].[tblCategory] (
        [CompanyId], [SiteId], [CategoryName], [CategoryCode], [ModuleType],
        [ParentCategoryId], [Description], [Icon], [ImageUrl], [DisplayOrder],
        [Status], [IsActive], [IPAddress], [CreatedBy], [DateCreated], [Id]
    )
    VALUES (
        @CompanyId, @SiteId, @CategoryName, @CategoryCode, @ModuleType,
        @ParentCategoryId, @Description, @Icon, @ImageUrl, @DisplayOrder,
        @Status, @IsActive, @IPAddress, @CreatedBy, SYSDATETIME(), NEWID()
    );

    SET @NewCategoryId = SCOPE_IDENTITY();
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Category_Update]
    @CategoryId INT,
    @CategoryName NVARCHAR(120),
    @CategoryCode NVARCHAR(60),
    @ModuleType NVARCHAR(50) = 'General',
    @ParentCategoryId INT = NULL,
    @Description NVARCHAR(500) = NULL,
    @Icon NVARCHAR(100) = NULL,
    @ImageUrl NVARCHAR(500) = NULL,
    @DisplayOrder INT = 0,
    @Status NVARCHAR(50) = 'Active',
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @UpdatedBy NVARCHAR(128) = 'ADMIN',
    @RowsAffected INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @IsActive BIT = CASE WHEN @Status = 'Active' THEN 1 ELSE 0 END;

    UPDATE [dbo].[tblCategory]
    SET 
        [CategoryName] = @CategoryName,
        [CategoryCode] = @CategoryCode,
        [ModuleType] = @ModuleType,
        [ParentCategoryId] = @ParentCategoryId,
        [Description] = @Description,
        [Icon] = @Icon,
        [ImageUrl] = @ImageUrl,
        [DisplayOrder] = @DisplayOrder,
        [Status] = @Status,
        [IsActive] = @IsActive,
        [IPAddress] = @IPAddress,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [CategoryId] = @CategoryId AND [IsDeleted] = 0;

    SET @RowsAffected = @@ROWCOUNT;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Category_Delete]
    @CategoryId INT,
    @DeletedBy NVARCHAR(128) = 'ADMIN',
    @RowsAffected INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblCategory]
    SET [IsDeleted] = 1,
        [DeletedBy] = @DeletedBy,
        [DateDeleted] = SYSDATETIME()
    WHERE [CategoryId] = @CategoryId AND [IsDeleted] = 0;

    SET @RowsAffected = @@ROWCOUNT;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Category_ToggleStatus]
    @CategoryId INT,
    @UpdatedBy NVARCHAR(128) = 'ADMIN',
    @NewStatus NVARCHAR(50) OUTPUT,
    @NewIsActive BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CurrentActive BIT;
    SELECT @CurrentActive = [IsActive] FROM [dbo].[tblCategory] WHERE [CategoryId] = @CategoryId;

    IF @CurrentActive = 1
    BEGIN
        SET @NewIsActive = 0;
        SET @NewStatus = 'Inactive';
    END
    ELSE
    BEGIN
        SET @NewIsActive = 1;
        SET @NewStatus = 'Active';
    END

    UPDATE [dbo].[tblCategory]
    SET [IsActive] = @NewIsActive,
        [Status] = @NewStatus,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [CategoryId] = @CategoryId;

    SET NOCOUNT OFF;
END;
GO


-- =========================================================================
-- 2. MODULE: BUSINESS DIRECTORY (tblBusinessDirectory)
-- =========================================================================

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblBusinessDirectory')
BEGIN
    CREATE TABLE [dbo].[tblBusinessDirectory] (
        [BusinessId]        BIGINT IDENTITY(1,1) NOT NULL,
        [CompanyId]         BIGINT NOT NULL DEFAULT 1,
        [SiteId]            INT NULL DEFAULT 1,
        [BusinessName]      NVARCHAR(200) NOT NULL,
        [CategoryId]        INT NOT NULL,
        [CategoryName]      NVARCHAR(100) NULL,
        [ContactPerson]     NVARCHAR(120) NULL,
        [Phone]             NVARCHAR(30) NOT NULL,
        [Email]             NVARCHAR(150) NULL,
        [Website]           NVARCHAR(200) NULL,
        [Address]           NVARCHAR(500) NOT NULL,
        [Area]              NVARCHAR(100) NOT NULL DEFAULT 'Anand Nagar',
        [Pincode]           NVARCHAR(20) NULL DEFAULT '462021',
        [Description]       NVARCHAR(MAX) NULL,
        [OpeningHours]      NVARCHAR(150) NULL DEFAULT '9:00 AM - 9:00 PM',
        [LogoUrl]           NVARCHAR(500) NULL,
        [BannerUrl]         NVARCHAR(500) NULL,
        [Status]            NVARCHAR(50) NOT NULL DEFAULT 'Active',
        [IsVerified]        BIT NOT NULL DEFAULT 1,
        [IsFeatured]        BIT NOT NULL DEFAULT 0,
        [IsActive]          BIT NOT NULL DEFAULT 1,
        [IPAddress]         NVARCHAR(64) NOT NULL DEFAULT '127.0.0.1',
        [CreatedBy]         NVARCHAR(128) NOT NULL DEFAULT 'ADMIN',
        [DateCreated]       DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        [UpdatedBy]         NVARCHAR(128) NULL,
        [LastUpdated]       DATETIME2 NULL,
        [IsDeleted]         BIT NOT NULL DEFAULT 0,
        [DeletedBy]         NVARCHAR(128) NULL,
        [DateDeleted]       DATETIME2 NULL,
        [Id]                NVARCHAR(64) NOT NULL DEFAULT NEWID(),

        CONSTRAINT [PK_tblBusinessDirectory] PRIMARY KEY CLUSTERED ([BusinessId] ASC)
    );

    CREATE NONCLUSTERED INDEX [IX_tblBusinessDirectory_Filters] 
    ON [dbo].[tblBusinessDirectory] ([IsDeleted], [CategoryId], [Status], [IsActive]);
END;
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[tblBusinessDirectory])
BEGIN
    INSERT INTO [dbo].[tblBusinessDirectory]
    (
        [BusinessName], [CategoryId], [CategoryName], [ContactPerson], [Phone], [Email],
        [Website], [Address], [Area], [Pincode], [Description], [OpeningHours], [LogoUrl],
        [Status], [IsVerified], [IsFeatured], [IsActive], [CreatedBy]
    )
    VALUES
    (
        'Anand Sweets & Multi-Cuisine Restaurant', 1, 'Restaurants & Cafes', 'Rajesh Sharma', '+91 98260 12345', 'info@anandsweets.com',
        'https://anandsweets.com', 'Plot 12, Main Market, Anand Nagar', 'Main Market', '462021',
        'Renowned sweet shop and family restaurant serving fresh North & South Indian delicacies, snacks, and traditional desserts.',
        '8:00 AM - 10:30 PM', '/Images/Golden River Valley Sunset.png', 'Active', 1, 1, 1, 'SEED'
    ),
    (
        'City Care Super-Speciality Hospital', 2, 'Healthcare & Hospitals', 'Dr. Priya Verma', '+91 755 2456789', 'care@citycarehospital.org',
        'https://citycarehospital.org', 'Sector 4, Near City Center, Anand Nagar', 'Sector 4', '462021',
        '24/7 emergency care, advanced diagnostics, multi-specialty ICU, pharmacy, and expert doctors.',
        '24 Hours Open', '/Images/Golden River Valley Sunset.png', 'Active', 1, 1, 1, 'SEED'
    ),
    (
        'Anand Nagar Central Supermarket', 3, 'Shopping & Retail', 'Mahesh Patel', '+91 94250 98765', 'contact@anandsupermarket.in',
        'https://anandsupermarket.in', 'Shop 1-4, Community Complex, Anand Nagar', 'Community Center', '462021',
        'One-stop departmental store for fresh vegetables, daily groceries, dairy, and household essentials at affordable prices.',
        '9:00 AM - 10:00 PM', '/Images/Golden River Valley Sunset.png', 'Active', 1, 0, 1, 'SEED'
    ),
    (
        'Apex Global International School', 4, 'Education & Schools', 'Anita Joshi', '+91 755 4012345', 'admissions@apexschool.edu',
        'https://apexschool.edu', 'Knowledge Park, Anand Nagar Bypass', 'Knowledge Park', '462021',
        'CBSE affiliated premier institution offering modern smart classrooms, sports academies, STEM robotics, and holistic learning.',
        '8:00 AM - 4:00 PM', '/Images/Golden River Valley Sunset.png', 'Active', 1, 1, 1, 'SEED'
    );
END;
GO

-- Stored Procedures: Business Directory
CREATE OR ALTER PROCEDURE [dbo].[use_Directory_GetAll]
    @SearchText NVARCHAR(100) = NULL,
    @CategoryId INT = NULL,
    @Status NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        b.[BusinessId], b.[CompanyId], b.[SiteId], b.[BusinessName], b.[CategoryId],
        ISNULL(c.[CategoryName], b.[CategoryName]) AS [CategoryName],
        b.[ContactPerson], b.[Phone], b.[Email], b.[Website], b.[Address], b.[Area],
        b.[Pincode], b.[Description], b.[OpeningHours], b.[LogoUrl], b.[BannerUrl],
        b.[Status], b.[IsVerified], b.[IsFeatured], b.[IsActive], b.[DateCreated],
        b.[LastUpdated], b.[Id]
    FROM [dbo].[tblBusinessDirectory] b WITH (NOLOCK)
    LEFT JOIN [dbo].[tblCategory] c WITH (NOLOCK) ON b.[CategoryId] = c.[CategoryId]
    WHERE b.[IsDeleted] = 0
      AND (@SearchText IS NULL OR LTRIM(RTRIM(@SearchText)) = '' 
           OR b.[BusinessName] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
           OR b.[ContactPerson] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
           OR b.[Area] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%'
           OR b.[Phone] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%')
      AND (@CategoryId IS NULL OR @CategoryId = 0 OR b.[CategoryId] = @CategoryId)
      AND (@Status IS NULL OR @Status = '' OR @Status = 'All' OR b.[Status] = @Status)
    ORDER BY b.[IsFeatured] DESC, b.[BusinessName] ASC;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Directory_GetById]
    @BusinessId BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        b.[BusinessId], b.[CompanyId], b.[SiteId], b.[BusinessName], b.[CategoryId],
        ISNULL(c.[CategoryName], b.[CategoryName]) AS [CategoryName],
        b.[ContactPerson], b.[Phone], b.[Email], b.[Website], b.[Address], b.[Area],
        b.[Pincode], b.[Description], b.[OpeningHours], b.[LogoUrl], b.[BannerUrl],
        b.[Status], b.[IsVerified], b.[IsFeatured], b.[IsActive], b.[DateCreated],
        b.[CreatedBy], b.[LastUpdated], b.[UpdatedBy], b.[Id]
    FROM [dbo].[tblBusinessDirectory] b WITH (NOLOCK)
    LEFT JOIN [dbo].[tblCategory] c WITH (NOLOCK) ON b.[CategoryId] = c.[CategoryId]
    WHERE b.[BusinessId] = @BusinessId AND b.[IsDeleted] = 0;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Directory_Create]
    @CompanyId BIGINT = 1,
    @SiteId INT = 1,
    @BusinessName NVARCHAR(200),
    @CategoryId INT,
    @CategoryName NVARCHAR(100) = NULL,
    @ContactPerson NVARCHAR(120) = NULL,
    @Phone NVARCHAR(30),
    @Email NVARCHAR(150) = NULL,
    @Website NVARCHAR(200) = NULL,
    @Address NVARCHAR(500),
    @Area NVARCHAR(100) = 'Anand Nagar',
    @Pincode NVARCHAR(20) = '462021',
    @Description NVARCHAR(MAX) = NULL,
    @OpeningHours NVARCHAR(150) = '9:00 AM - 9:00 PM',
    @LogoUrl NVARCHAR(500) = NULL,
    @BannerUrl NVARCHAR(500) = NULL,
    @Status NVARCHAR(50) = 'Active',
    @IsVerified BIT = 1,
    @IsFeatured BIT = 0,
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @CreatedBy NVARCHAR(128) = 'ADMIN',
    @NewBusinessId BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @IsActive BIT = CASE WHEN @Status = 'Active' THEN 1 ELSE 0 END;

    IF @CategoryName IS NULL OR @CategoryName = ''
    BEGIN
        SELECT @CategoryName = [CategoryName] FROM [dbo].[tblCategory] WHERE [CategoryId] = @CategoryId;
    END

    INSERT INTO [dbo].[tblBusinessDirectory] (
        [CompanyId], [SiteId], [BusinessName], [CategoryId], [CategoryName],
        [ContactPerson], [Phone], [Email], [Website], [Address], [Area],
        [Pincode], [Description], [OpeningHours], [LogoUrl], [BannerUrl],
        [Status], [IsVerified], [IsFeatured], [IsActive], [IPAddress], [CreatedBy],
        [DateCreated], [Id]
    )
    VALUES (
        @CompanyId, @SiteId, @BusinessName, @CategoryId, @CategoryName,
        @ContactPerson, @Phone, @Email, @Website, @Address, @Area,
        @Pincode, @Description, @OpeningHours, @LogoUrl, @BannerUrl,
        @Status, @IsVerified, @IsFeatured, @IsActive, @IPAddress, @CreatedBy,
        SYSDATETIME(), NEWID()
    );

    SET @NewBusinessId = SCOPE_IDENTITY();
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Directory_Update]
    @BusinessId BIGINT,
    @BusinessName NVARCHAR(200),
    @CategoryId INT,
    @CategoryName NVARCHAR(100) = NULL,
    @ContactPerson NVARCHAR(120) = NULL,
    @Phone NVARCHAR(30),
    @Email NVARCHAR(150) = NULL,
    @Website NVARCHAR(200) = NULL,
    @Address NVARCHAR(500),
    @Area NVARCHAR(100) = 'Anand Nagar',
    @Pincode NVARCHAR(20) = '462021',
    @Description NVARCHAR(MAX) = NULL,
    @OpeningHours NVARCHAR(150) = '9:00 AM - 9:00 PM',
    @LogoUrl NVARCHAR(500) = NULL,
    @BannerUrl NVARCHAR(500) = NULL,
    @Status NVARCHAR(50) = 'Active',
    @IsVerified BIT = 1,
    @IsFeatured BIT = 0,
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @UpdatedBy NVARCHAR(128) = 'ADMIN',
    @RowsAffected INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @IsActive BIT = CASE WHEN @Status = 'Active' THEN 1 ELSE 0 END;

    IF @CategoryName IS NULL OR @CategoryName = ''
    BEGIN
        SELECT @CategoryName = [CategoryName] FROM [dbo].[tblCategory] WHERE [CategoryId] = @CategoryId;
    END

    UPDATE [dbo].[tblBusinessDirectory]
    SET 
        [BusinessName] = @BusinessName,
        [CategoryId] = @CategoryId,
        [CategoryName] = @CategoryName,
        [ContactPerson] = @ContactPerson,
        [Phone] = @Phone,
        [Email] = @Email,
        [Website] = @Website,
        [Address] = @Address,
        [Area] = @Area,
        [Pincode] = @Pincode,
        [Description] = @Description,
        [OpeningHours] = @OpeningHours,
        [LogoUrl] = CASE WHEN @LogoUrl IS NOT NULL THEN @LogoUrl ELSE [LogoUrl] END,
        [BannerUrl] = CASE WHEN @BannerUrl IS NOT NULL THEN @BannerUrl ELSE [BannerUrl] END,
        [Status] = @Status,
        [IsVerified] = @IsVerified,
        [IsFeatured] = @IsFeatured,
        [IsActive] = @IsActive,
        [IPAddress] = @IPAddress,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [BusinessId] = @BusinessId AND [IsDeleted] = 0;

    SET @RowsAffected = @@ROWCOUNT;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Directory_Delete]
    @BusinessId BIGINT,
    @DeletedBy NVARCHAR(128) = 'ADMIN',
    @RowsAffected INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblBusinessDirectory]
    SET [IsDeleted] = 1,
        [DeletedBy] = @DeletedBy,
        [DateDeleted] = SYSDATETIME()
    WHERE [BusinessId] = @BusinessId AND [IsDeleted] = 0;

    SET @RowsAffected = @@ROWCOUNT;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Directory_ToggleStatus]
    @BusinessId BIGINT,
    @UpdatedBy NVARCHAR(128) = 'ADMIN',
    @NewStatus NVARCHAR(50) OUTPUT,
    @NewIsActive BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CurrentActive BIT;
    SELECT @CurrentActive = [IsActive] FROM [dbo].[tblBusinessDirectory] WHERE [BusinessId] = @BusinessId;

    IF @CurrentActive = 1
    BEGIN
        SET @NewIsActive = 0;
        SET @NewStatus = 'Inactive';
    END
    ELSE
    BEGIN
        SET @NewIsActive = 1;
        SET @NewStatus = 'Active';
    END

    UPDATE [dbo].[tblBusinessDirectory]
    SET [IsActive] = @NewIsActive,
        [Status] = @NewStatus,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [BusinessId] = @BusinessId;

    SET NOCOUNT OFF;
END;
GO


-- =========================================================================
-- 3. MODULE: PRODUCTS (tblProduct)
-- =========================================================================

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblProduct')
BEGIN
    CREATE TABLE [dbo].[tblProduct] (
        [ProductId]         BIGINT IDENTITY(1,1) NOT NULL,
        [CompanyId]         BIGINT NOT NULL DEFAULT 1,
        [SiteId]            INT NULL DEFAULT 1,
        [ProductName]       NVARCHAR(200) NOT NULL,
        [ProductCode]       NVARCHAR(60) NOT NULL,
        [CategoryId]        INT NOT NULL,
        [CategoryName]      NVARCHAR(100) NULL,
        [BusinessId]        BIGINT NULL,
        [BusinessName]      NVARCHAR(200) NULL,
        [ShortDescription]  NVARCHAR(500) NULL,
        [Description]       NVARCHAR(MAX) NULL,
        [Price]             DECIMAL(18,2) NOT NULL DEFAULT 0.00,
        [DiscountPrice]     DECIMAL(18,2) NULL,
        [StockQuantity]     INT NOT NULL DEFAULT 0,
        [Unit]              NVARCHAR(50) NOT NULL DEFAULT 'Piece',
        [ImageUrl]          NVARCHAR(500) NULL,
        [Status]            NVARCHAR(50) NOT NULL DEFAULT 'Active',
        [IsFeatured]        BIT NOT NULL DEFAULT 0,
        [IsActive]          BIT NOT NULL DEFAULT 1,
        [IPAddress]         NVARCHAR(64) NOT NULL DEFAULT '127.0.0.1',
        [CreatedBy]         NVARCHAR(128) NOT NULL DEFAULT 'ADMIN',
        [DateCreated]       DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        [UpdatedBy]         NVARCHAR(128) NULL,
        [LastUpdated]       DATETIME2 NULL,
        [IsDeleted]         BIT NOT NULL DEFAULT 0,
        [DeletedBy]         NVARCHAR(128) NULL,
        [DateDeleted]       DATETIME2 NULL,
        [Id]                NVARCHAR(64) NOT NULL DEFAULT NEWID(),

        CONSTRAINT [PK_tblProduct] PRIMARY KEY CLUSTERED ([ProductId] ASC)
    );

    CREATE NONCLUSTERED INDEX [IX_tblProduct_Filters] 
    ON [dbo].[tblProduct] ([IsDeleted], [CategoryId], [Status], [IsActive]);
END;
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[tblProduct])
BEGIN
    INSERT INTO [dbo].[tblProduct]
    (
        [ProductName], [ProductCode], [CategoryId], [CategoryName], [BusinessId], [BusinessName],
        [ShortDescription], [Description], [Price], [DiscountPrice], [StockQuantity], [Unit],
        [ImageUrl], [Status], [IsFeatured], [IsActive], [CreatedBy]
    )
    VALUES
    (
        'Anand Special Desi Ghee Ladoo (1 Kg)', 'PRD_SWT_001', 1, 'Restaurants & Cafes', 1, 'Anand Sweets',
        'Pure cow ghee traditional besan and motichoor ladoo made with dry fruits and saffron.',
        'Handcrafted authentic Indian sweets made with 100% pure cow ghee, premium cashews, and pistachios. Perfect for festivals and family celebrations.',
        550.00, 499.00, 150, 'Box', '/Images/Golden River Valley Sunset.png', 'Active', 1, 1, 'SEED'
    ),
    (
        'Organic A2 Whole Cow Milk (1 Litre)', 'PRD_MLK_002', 7, 'Groceries & Essentials', 3, 'Anand Nagar Central Supermarket',
        'Fresh unadulterated pasture-fed organic cow milk delivered daily.',
        'Direct from local Anand Nagar dairy farms. 100% pure, unpasteurized, and rich in natural nutrients.',
        75.00, 70.00, 200, 'Litre', '/Images/Golden River Valley Sunset.png', 'Active', 1, 1, 'SEED'
    ),
    (
        'Smart Wireless Air Purifier Pro', 'PRD_ELC_003', 6, 'Electronics & Gadgets', NULL, NULL,
        'High-efficiency HEPA filter air purifier with real-time AQI display and mobile app control.',
        'Covers up to 500 sq ft room. 3-stage filtration removes 99.97% allergens, dust, smoke, and fine particles.',
        12999.00, 9999.00, 45, 'Piece', '/Images/Golden River Valley Sunset.png', 'Active', 0, 1, 'SEED'
    ),
    (
        'Solid Teakwood Study Table with Bookshelf', 'PRD_FUR_004', 8, 'Home & Furniture', NULL, NULL,
        'Ergonomic handcrafted solid wood study desk with 3 utility drawers and top shelf.',
        'Durable, termite-resistant natural teakwood with smooth walnut polish and cable organizer.',
        8500.00, 7499.00, 20, 'Piece', '/Images/Golden River Valley Sunset.png', 'Active', 1, 1, 'SEED'
    );
END;
GO

-- Stored Procedures: Products
CREATE OR ALTER PROCEDURE [dbo].[use_Product_GetAll]
    @SearchText NVARCHAR(100) = NULL,
    @CategoryId INT = NULL,
    @Status NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.[ProductId], p.[CompanyId], p.[SiteId], p.[ProductName], p.[ProductCode],
        p.[CategoryId], ISNULL(c.[CategoryName], p.[CategoryName]) AS [CategoryName],
        p.[BusinessId], p.[BusinessName], p.[ShortDescription], p.[Description],
        p.[Price], p.[DiscountPrice], p.[StockQuantity], p.[Unit], p.[ImageUrl],
        p.[Status], p.[IsFeatured], p.[IsActive], p.[DateCreated], p.[LastUpdated], p.[Id]
    FROM [dbo].[tblProduct] p WITH (NOLOCK)
    LEFT JOIN [dbo].[tblCategory] c WITH (NOLOCK) ON p.[CategoryId] = c.[CategoryId]
    WHERE p.[IsDeleted] = 0
      AND (@SearchText IS NULL OR LTRIM(RTRIM(@SearchText)) = '' 
           OR p.[ProductName] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
           OR p.[ProductCode] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
           OR p.[ShortDescription] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%')
      AND (@CategoryId IS NULL OR @CategoryId = 0 OR p.[CategoryId] = @CategoryId)
      AND (@Status IS NULL OR @Status = '' OR @Status = 'All' OR p.[Status] = @Status)
    ORDER BY p.[IsFeatured] DESC, p.[ProductId] DESC;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Product_GetById]
    @ProductId BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.[ProductId], p.[CompanyId], p.[SiteId], p.[ProductName], p.[ProductCode],
        p.[CategoryId], ISNULL(c.[CategoryName], p.[CategoryName]) AS [CategoryName],
        p.[BusinessId], p.[BusinessName], p.[ShortDescription], p.[Description],
        p.[Price], p.[DiscountPrice], p.[StockQuantity], p.[Unit], p.[ImageUrl],
        p.[Status], p.[IsFeatured], p.[IsActive], p.[DateCreated], p.[CreatedBy],
        p.[LastUpdated], p.[UpdatedBy], p.[Id]
    FROM [dbo].[tblProduct] p WITH (NOLOCK)
    LEFT JOIN [dbo].[tblCategory] c WITH (NOLOCK) ON p.[CategoryId] = c.[CategoryId]
    WHERE p.[ProductId] = @ProductId AND p.[IsDeleted] = 0;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Product_Create]
    @CompanyId BIGINT = 1,
    @SiteId INT = 1,
    @ProductName NVARCHAR(200),
    @ProductCode NVARCHAR(60),
    @CategoryId INT,
    @CategoryName NVARCHAR(100) = NULL,
    @BusinessId BIGINT = NULL,
    @BusinessName NVARCHAR(200) = NULL,
    @ShortDescription NVARCHAR(500) = NULL,
    @Description NVARCHAR(MAX) = NULL,
    @Price DECIMAL(18,2) = 0.00,
    @DiscountPrice DECIMAL(18,2) = NULL,
    @StockQuantity INT = 0,
    @Unit NVARCHAR(50) = 'Piece',
    @ImageUrl NVARCHAR(500) = NULL,
    @Status NVARCHAR(50) = 'Active',
    @IsFeatured BIT = 0,
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @CreatedBy NVARCHAR(128) = 'ADMIN',
    @NewProductId BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @IsActive BIT = CASE WHEN @Status = 'Active' THEN 1 ELSE 0 END;

    IF @CategoryName IS NULL OR @CategoryName = ''
    BEGIN
        SELECT @CategoryName = [CategoryName] FROM [dbo].[tblCategory] WHERE [CategoryId] = @CategoryId;
    END

    IF @BusinessId IS NOT NULL AND (@BusinessName IS NULL OR @BusinessName = '')
    BEGIN
        SELECT @BusinessName = [BusinessName] FROM [dbo].[tblBusinessDirectory] WHERE [BusinessId] = @BusinessId;
    END

    INSERT INTO [dbo].[tblProduct] (
        [CompanyId], [SiteId], [ProductName], [ProductCode], [CategoryId],
        [CategoryName], [BusinessId], [BusinessName], [ShortDescription],
        [Description], [Price], [DiscountPrice], [StockQuantity], [Unit],
        [ImageUrl], [Status], [IsFeatured], [IsActive], [IPAddress], [CreatedBy],
        [DateCreated], [Id]
    )
    VALUES (
        @CompanyId, @SiteId, @ProductName, @ProductCode, @CategoryId,
        @CategoryName, @BusinessId, @BusinessName, @ShortDescription,
        @Description, @Price, @DiscountPrice, @StockQuantity, @Unit,
        @ImageUrl, @Status, @IsFeatured, @IsActive, @IPAddress, @CreatedBy,
        SYSDATETIME(), NEWID()
    );

    SET @NewProductId = SCOPE_IDENTITY();
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Product_Update]
    @ProductId BIGINT,
    @ProductName NVARCHAR(200),
    @ProductCode NVARCHAR(60),
    @CategoryId INT,
    @CategoryName NVARCHAR(100) = NULL,
    @BusinessId BIGINT = NULL,
    @BusinessName NVARCHAR(200) = NULL,
    @ShortDescription NVARCHAR(500) = NULL,
    @Description NVARCHAR(MAX) = NULL,
    @Price DECIMAL(18,2) = 0.00,
    @DiscountPrice DECIMAL(18,2) = NULL,
    @StockQuantity INT = 0,
    @Unit NVARCHAR(50) = 'Piece',
    @ImageUrl NVARCHAR(500) = NULL,
    @Status NVARCHAR(50) = 'Active',
    @IsFeatured BIT = 0,
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @UpdatedBy NVARCHAR(128) = 'ADMIN',
    @RowsAffected INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @IsActive BIT = CASE WHEN @Status = 'Active' THEN 1 ELSE 0 END;

    IF @CategoryName IS NULL OR @CategoryName = ''
    BEGIN
        SELECT @CategoryName = [CategoryName] FROM [dbo].[tblCategory] WHERE [CategoryId] = @CategoryId;
    END

    IF @BusinessId IS NOT NULL AND (@BusinessName IS NULL OR @BusinessName = '')
    BEGIN
        SELECT @BusinessName = [BusinessName] FROM [dbo].[tblBusinessDirectory] WHERE [BusinessId] = @BusinessId;
    END

    UPDATE [dbo].[tblProduct]
    SET 
        [ProductName] = @ProductName,
        [ProductCode] = @ProductCode,
        [CategoryId] = @CategoryId,
        [CategoryName] = @CategoryName,
        [BusinessId] = @BusinessId,
        [BusinessName] = @BusinessName,
        [ShortDescription] = @ShortDescription,
        [Description] = @Description,
        [Price] = @Price,
        [DiscountPrice] = @DiscountPrice,
        [StockQuantity] = @StockQuantity,
        [Unit] = @Unit,
        [ImageUrl] = CASE WHEN @ImageUrl IS NOT NULL THEN @ImageUrl ELSE [ImageUrl] END,
        [Status] = @Status,
        [IsFeatured] = @IsFeatured,
        [IsActive] = @IsActive,
        [IPAddress] = @IPAddress,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [ProductId] = @ProductId AND [IsDeleted] = 0;

    SET @RowsAffected = @@ROWCOUNT;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Product_Delete]
    @ProductId BIGINT,
    @DeletedBy NVARCHAR(128) = 'ADMIN',
    @RowsAffected INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblProduct]
    SET [IsDeleted] = 1,
        [DeletedBy] = @DeletedBy,
        [DateDeleted] = SYSDATETIME()
    WHERE [ProductId] = @ProductId AND [IsDeleted] = 0;

    SET @RowsAffected = @@ROWCOUNT;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Product_ToggleStatus]
    @ProductId BIGINT,
    @UpdatedBy NVARCHAR(128) = 'ADMIN',
    @NewStatus NVARCHAR(50) OUTPUT,
    @NewIsActive BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CurrentActive BIT;
    SELECT @CurrentActive = [IsActive] FROM [dbo].[tblProduct] WHERE [ProductId] = @ProductId;

    IF @CurrentActive = 1
    BEGIN
        SET @NewIsActive = 0;
        SET @NewStatus = 'Inactive';
    END
    ELSE
    BEGIN
        SET @NewIsActive = 1;
        SET @NewStatus = 'Active';
    END

    UPDATE [dbo].[tblProduct]
    SET [IsActive] = @NewIsActive,
        [Status] = @NewStatus,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [ProductId] = @ProductId;

    SET NOCOUNT OFF;
END;
GO


-- =========================================================================
-- 4. MODULE: CONTACT ENQUIRIES (tblContactEnquiry)
-- =========================================================================

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblContactEnquiry')
BEGIN
    CREATE TABLE [dbo].[tblContactEnquiry] (
        [EnquiryId]         BIGINT IDENTITY(1,1) NOT NULL,
        [CompanyId]         BIGINT NOT NULL DEFAULT 1,
        [SiteId]            INT NULL DEFAULT 1,
        [FullName]          NVARCHAR(150) NOT NULL,
        [Email]             NVARCHAR(150) NOT NULL,
        [MobileNumber]      NVARCHAR(30) NULL,
        [Subject]           NVARCHAR(250) NOT NULL,
        [Message]           NVARCHAR(MAX) NOT NULL,
        [EnquiryType]       NVARCHAR(50) NOT NULL DEFAULT 'General', -- 'General', 'Feedback', 'Business', 'Complaint'
        [Status]            NVARCHAR(50) NOT NULL DEFAULT 'New', -- 'New', 'In Progress', 'Resolved', 'Closed'
        [Priority]          NVARCHAR(50) NOT NULL DEFAULT 'Normal', -- 'Low', 'Normal', 'High', 'Urgent'
        [AdminNotes]        NVARCHAR(MAX) NULL,
        [RepliedBy]         NVARCHAR(128) NULL,
        [DateReplied]       DATETIME2 NULL,
        [IPAddress]         NVARCHAR(64) NOT NULL DEFAULT '127.0.0.1',
        [DateCreated]       DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        [UpdatedBy]         NVARCHAR(128) NULL,
        [LastUpdated]       DATETIME2 NULL,
        [IsDeleted]         BIT NOT NULL DEFAULT 0,
        [DeletedBy]         NVARCHAR(128) NULL,
        [DateDeleted]       DATETIME2 NULL,
        [Id]                NVARCHAR(64) NOT NULL DEFAULT NEWID(),

        CONSTRAINT [PK_tblContactEnquiry] PRIMARY KEY CLUSTERED ([EnquiryId] ASC)
    );

    CREATE NONCLUSTERED INDEX [IX_tblContactEnquiry_Filters] 
    ON [dbo].[tblContactEnquiry] ([IsDeleted], [Status], [EnquiryType], [DateCreated] DESC);
END;
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[tblContactEnquiry])
BEGIN
    INSERT INTO [dbo].[tblContactEnquiry]
    (
        [FullName], [Email], [MobileNumber], [Subject], [Message],
        [EnquiryType], [Status], [Priority], [AdminNotes]
    )
    VALUES
    (
        'Suresh Chandra', 'suresh.c@gmail.com', '+91 98930 11223', 'Inquiry regarding Commercial Space Lease',
        'Hello, I would like to inquire about commercial shop lease vacancies in the new Anand Nagar Market Complex Sector 2. Please provide application details.',
        'Business', 'New', 'Normal', NULL
    ),
    (
        'Dr. Meenakshi Sundaram', 'meenakshi.s@outlook.com', '+91 94255 44332', 'City Cleanliness and Waste Management Feedback',
        'Appreciation for the recent community cleanup drive! Suggesting regular morning garbage collection vans along Green Avenue.',
        'Feedback', 'In Progress', 'High', 'Forwarded to Municipal Sanitation division.'
    ),
    (
        'Vikas Tiwari', 'vikas.tiwari@gmail.com', '+91 97520 88776', 'Streetlight Maintenance on Ward 8 Cross Road',
        'Two streetlights near the community park in Ward 8 have not been functional for 3 days. Kindly look into this.',
        'Complaint', 'Resolved', 'High', 'Technician dispatched and both LED fixtures replaced.'
    );
END;
GO

-- Stored Procedures: Contact Enquiries
CREATE OR ALTER PROCEDURE [dbo].[use_Enquiry_GetAll]
    @SearchText NVARCHAR(100) = NULL,
    @EnquiryType NVARCHAR(50) = NULL,
    @Status NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        e.[EnquiryId], e.[CompanyId], e.[SiteId], e.[FullName], e.[Email],
        e.[MobileNumber], e.[Subject], e.[Message], e.[EnquiryType], e.[Status],
        e.[Priority], e.[AdminNotes], e.[RepliedBy], e.[DateReplied],
        e.[DateCreated], e.[LastUpdated], e.[Id]
    FROM [dbo].[tblContactEnquiry] e WITH (NOLOCK)
    WHERE e.[IsDeleted] = 0
      AND (@SearchText IS NULL OR LTRIM(RTRIM(@SearchText)) = '' 
           OR e.[FullName] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
           OR e.[Email] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
           OR e.[Subject] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%'
           OR e.[Message] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%')
      AND (@EnquiryType IS NULL OR @EnquiryType = '' OR @EnquiryType = 'All' OR e.[EnquiryType] = @EnquiryType)
      AND (@Status IS NULL OR @Status = '' OR @Status = 'All' OR e.[Status] = @Status)
    ORDER BY e.[DateCreated] DESC, e.[EnquiryId] DESC;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Enquiry_GetById]
    @EnquiryId BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        e.[EnquiryId], e.[CompanyId], e.[SiteId], e.[FullName], e.[Email],
        e.[MobileNumber], e.[Subject], e.[Message], e.[EnquiryType], e.[Status],
        e.[Priority], e.[AdminNotes], e.[RepliedBy], e.[DateReplied],
        e.[IPAddress], e.[DateCreated], e.[UpdatedBy], e.[LastUpdated], e.[Id]
    FROM [dbo].[tblContactEnquiry] e WITH (NOLOCK)
    WHERE e.[EnquiryId] = @EnquiryId AND e.[IsDeleted] = 0;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Enquiry_Create]
    @CompanyId BIGINT = 1,
    @SiteId INT = 1,
    @FullName NVARCHAR(150),
    @Email NVARCHAR(150),
    @MobileNumber NVARCHAR(30) = NULL,
    @Subject NVARCHAR(250),
    @Message NVARCHAR(MAX),
    @EnquiryType NVARCHAR(50) = 'General',
    @Priority NVARCHAR(50) = 'Normal',
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @NewEnquiryId BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO [dbo].[tblContactEnquiry] (
        [CompanyId], [SiteId], [FullName], [Email], [MobileNumber],
        [Subject], [Message], [EnquiryType], [Status], [Priority],
        [IPAddress], [DateCreated], [Id]
    )
    VALUES (
        @CompanyId, @SiteId, @FullName, @Email, @MobileNumber,
        @Subject, @Message, @EnquiryType, 'New', @Priority,
        @IPAddress, SYSDATETIME(), NEWID()
    );

    SET @NewEnquiryId = SCOPE_IDENTITY();
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Enquiry_UpdateStatus]
    @EnquiryId BIGINT,
    @Status NVARCHAR(50),
    @AdminNotes NVARCHAR(MAX) = NULL,
    @RepliedBy NVARCHAR(128) = 'ADMIN',
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @RowsAffected INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblContactEnquiry]
    SET 
        [Status] = @Status,
        [AdminNotes] = @AdminNotes,
        [RepliedBy] = @RepliedBy,
        [DateReplied] = CASE WHEN [DateReplied] IS NULL THEN SYSDATETIME() ELSE [DateReplied] END,
        [IPAddress] = @IPAddress,
        [UpdatedBy] = @RepliedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [EnquiryId] = @EnquiryId AND [IsDeleted] = 0;

    SET @RowsAffected = @@ROWCOUNT;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Enquiry_Delete]
    @EnquiryId BIGINT,
    @DeletedBy NVARCHAR(128) = 'ADMIN',
    @RowsAffected INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblContactEnquiry]
    SET [IsDeleted] = 1,
        [DeletedBy] = @DeletedBy,
        [DateDeleted] = SYSDATETIME()
    WHERE [EnquiryId] = @EnquiryId AND [IsDeleted] = 0;

    SET @RowsAffected = @@ROWCOUNT;
    SET NOCOUNT OFF;
END;
GO
