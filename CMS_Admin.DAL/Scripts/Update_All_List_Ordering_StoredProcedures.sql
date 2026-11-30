-- =========================================================================
-- Update Stored Procedures to always list Newest / Recently Updated records first
-- ORDER BY COALESCE(LastUpdated, DateCreated) DESC
-- =========================================================================

-- 1. Events
CREATE OR ALTER PROCEDURE [dbo].[use_Event_GetAll]
    @SearchText NVARCHAR(100) = NULL,
    @Category NVARCHAR(100) = NULL,
    @Status NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        e.[EventId],
        e.[CompanyId],
        e.[SiteId],
        e.[Title],
        e.[Description],
        e.[CategoryId],
        ISNULL(c.[CategoryName], e.[CategoryName]) AS [Category],
        e.[EventDate],
        e.[StartTime],
        e.[EndTime],
        e.[Location],
        e.[Organizer],
        e.[Image],
        e.[StatusId],
        e.[Status],
        e.[IsActive],
        e.[DateCreated],
        e.[LastUpdated],
        e.[Id]
    FROM [dbo].[tblEvent] e WITH (NOLOCK)
    LEFT JOIN [dbo].[tblEventCategory] c WITH (NOLOCK) ON e.[CategoryId] = c.[CategoryId]
    WHERE e.[IsDeleted] = 0
      AND (
          @SearchText IS NULL 
          OR LTRIM(RTRIM(@SearchText)) = '' 
          OR e.[Title] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
          OR e.[Description] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%'
          OR e.[Location] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%'
          OR e.[Organizer] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%'
      )
      AND (
          @Category IS NULL 
          OR @Category = 'All' 
          OR e.[CategoryName] = @Category
          OR c.[CategoryName] = @Category
      )
      AND (
          @Status IS NULL 
          OR @Status = 'All' 
          OR e.[Status] = @Status
      )
    ORDER BY COALESCE(e.[LastUpdated], e.[DateCreated]) DESC, e.[EventId] DESC;
END;
GO

-- 2. News
CREATE OR ALTER PROCEDURE [dbo].[use_News_GetAll]
    @SearchText NVARCHAR(100) = NULL,
    @Category NVARCHAR(100) = NULL,
    @Language NVARCHAR(50) = NULL,
    @Status NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        n.[NewsId], n.[CompanyId], n.[SiteId], n.[Title], n.[Summary], n.[Content],
        n.[CategoryId], ISNULL(c.[CategoryName], n.[CategoryName]) AS [Category],
        n.[Language], n.[Author], n.[PublishDate], n.[Status], n.[Featured],
        n.[Image], n.[IsActive], n.[DateCreated], n.[LastUpdated], n.[Id]
    FROM [dbo].[tblNews] n WITH (NOLOCK)
    LEFT JOIN [dbo].[tblNewsCategory] c WITH (NOLOCK) ON n.[CategoryId] = c.[CategoryId]
    WHERE n.[IsDeleted] = 0
      AND (@SearchText IS NULL OR LTRIM(RTRIM(@SearchText)) = '' 
           OR n.[Title] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
           OR n.[Summary] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%')
      AND (@Category IS NULL OR @Category = '' OR @Category = 'All' 
           OR n.[CategoryName] = @Category OR c.[CategoryName] = @Category)
      AND (@Language IS NULL OR @Language = '' OR @Language = 'All' OR n.[Language] = @Language)
      AND (@Status IS NULL OR @Status = '' OR @Status = 'All' OR n.[Status] = @Status)
    ORDER BY COALESCE(n.[LastUpdated], n.[DateCreated]) DESC, n.[NewsId] DESC;
    SET NOCOUNT OFF;
END;
GO

-- 3. Pages
CREATE OR ALTER PROCEDURE [dbo].[use_Page_GetAll]
    @SearchText NVARCHAR(100) = NULL,
    @Language NVARCHAR(50) = NULL,
    @Status NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.[PageId], p.[CompanyId], p.[SiteId], p.[Title], p.[Slug], p.[Summary], p.[Content],
        p.[Language], p.[Author], p.[PublishDate], p.[Status], p.[Featured],
        p.[CoverImage], p.[IsActive], p.[DateCreated], p.[LastUpdated], p.[Id]
    FROM [dbo].[tblPage] p WITH (NOLOCK)
    WHERE p.[IsDeleted] = 0
      AND (@SearchText IS NULL OR LTRIM(RTRIM(@SearchText)) = '' 
           OR p.[Title] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
           OR p.[Slug] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%'
           OR p.[Summary] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%')
      AND (@Language IS NULL OR @Language = '' OR @Language = 'All' OR p.[Language] = @Language)
      AND (@Status IS NULL OR @Status = '' OR @Status = 'All' OR p.[Status] = @Status)
    ORDER BY COALESCE(p.[LastUpdated], p.[DateCreated]) DESC, p.[PageId] DESC;
    SET NOCOUNT OFF;
END;
GO

-- 4. Products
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
    ORDER BY COALESCE(p.[LastUpdated], p.[DateCreated]) DESC, p.[ProductId] DESC;
    SET NOCOUNT OFF;
END;
GO

-- 5. Business Directory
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
    ORDER BY COALESCE(b.[LastUpdated], b.[DateCreated]) DESC, b.[BusinessId] DESC;
    SET NOCOUNT OFF;
END;
GO

-- 6. Banners
CREATE OR ALTER PROCEDURE [dbo].[use_Banner_GetAll]
    @SearchText NVARCHAR(100) = NULL,
    @Status NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        b.[BannerId],
        b.[CompanyId],
        b.[SiteId],
        b.[Title],
        b.[Description],
        b.[Image],
        b.[ButtonText],
        b.[ButtonLink],
        b.[StartDate],
        b.[EndDate],
        b.[IsActive],
        b.[SortOrder],
        b.[DateCreated],
        b.[LastUpdated],
        b.[Id]
    FROM [dbo].[tblBanner] b WITH (NOLOCK)
    WHERE b.[IsDeleted] = 0
      AND (
          @SearchText IS NULL 
          OR LTRIM(RTRIM(@SearchText)) = '' 
          OR b.[Title] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
          OR b.[Description] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%'
      )
      AND (
          @Status IS NULL 
          OR @Status = 'All' 
          OR (@Status = 'Active' AND b.[IsActive] = 1)
          OR (@Status = 'Inactive' AND b.[IsActive] = 0)
      )
    ORDER BY COALESCE(b.[LastUpdated], b.[DateCreated]) DESC, b.[BannerId] DESC;

    SET NOCOUNT OFF;
END;
GO

-- 7. Categories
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
    ORDER BY COALESCE(c.[LastUpdated], c.[DateCreated]) DESC, c.[CategoryId] DESC;
    SET NOCOUNT OFF;
END;
GO

-- 8. Albums
CREATE OR ALTER PROCEDURE [dbo].[use_Album_GetAll]
    @SearchText NVARCHAR(100) = NULL,
    @Language NVARCHAR(50) = NULL,
    @Status NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        a.[AlbumId], a.[CompanyId], a.[SiteId], a.[Title], a.[Slug], a.[Description],
        a.[Language], a.[CoverImage], a.[PhotoCount], a.[PublishDate], a.[Author],
        a.[Status], a.[Featured], a.[IsActive], a.[DateCreated], a.[LastUpdated], a.[Id]
    FROM [dbo].[tblAlbum] a WITH (NOLOCK)
    WHERE a.[IsDeleted] = 0
      AND (@SearchText IS NULL OR LTRIM(RTRIM(@SearchText)) = '' 
           OR a.[Title] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
           OR a.[Slug] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%'
           OR a.[Description] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%')
      AND (@Language IS NULL OR @Language = '' OR @Language = 'All' OR a.[Language] = @Language)
      AND (@Status IS NULL OR @Status = '' OR @Status = 'All' OR a.[Status] = @Status)
    ORDER BY COALESCE(a.[LastUpdated], a.[DateCreated]) DESC, a.[AlbumId] DESC;
    SET NOCOUNT OFF;
END;
GO

-- 9. Media
CREATE OR ALTER PROCEDURE [dbo].[use_Media_GetAll]
    @SearchText NVARCHAR(100) = NULL,
    @FileType NVARCHAR(50) = NULL,
    @Category NVARCHAR(100) = NULL,
    @Status NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        m.[MediaId], m.[CompanyId], m.[SiteId], m.[FileName], m.[FileType],
        m.[FileUrl], m.[Thumbnail], m.[FileSize], m.[AltText],
        m.[CategoryId], ISNULL(c.[CategoryName], m.[CategoryName]) AS [Category],
        m.[UploadedBy], m.[UploadDate], m.[Status], m.[IsActive],
        m.[DateCreated], m.[LastUpdated], m.[Id]
    FROM [dbo].[tblMedia] m WITH (NOLOCK)
    LEFT JOIN [dbo].[tblMediaCategory] c WITH (NOLOCK) ON m.[CategoryId] = c.[CategoryId]
    WHERE m.[IsDeleted] = 0
      AND (@SearchText IS NULL OR LTRIM(RTRIM(@SearchText)) = '' 
           OR m.[FileName] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
           OR m.[AltText] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%')
      AND (@FileType IS NULL OR @FileType = '' OR @FileType = 'All' OR m.[FileType] = @FileType)
      AND (@Category IS NULL OR @Category = '' OR @Category = 'All' 
           OR m.[CategoryName] = @Category OR c.[CategoryName] = @Category)
      AND (@Status IS NULL OR @Status = '' OR @Status = 'All' OR m.[Status] = @Status)
    ORDER BY COALESCE(m.[LastUpdated], m.[DateCreated], m.[UploadDate]) DESC, m.[MediaId] DESC;
    SET NOCOUNT OFF;
END;
GO

-- 10. Contact Enquiries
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
    ORDER BY COALESCE(e.[LastUpdated], e.[DateCreated]) DESC, e.[EnquiryId] DESC;
    SET NOCOUNT OFF;
END;
GO

-- 11. Users
CREATE OR ALTER PROCEDURE [dbo].[use_User_GetAll]
(
    @SearchText NVARCHAR(150) = NULL,
    @Status NVARCHAR(20) = NULL,
    @RoleId BIGINT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        u.[UserId],
        u.[CompanyId],
        u.[SiteId],
        u.[RoleId],
        ISNULL(r.[RoleName], 'Unassigned') AS [RoleName],
        ISNULL(r.[RoleCode], 'NONE') AS [RoleCode],
        u.[UserName],
        u.[Email],
        u.[MobileNumber],
        u.[IsActive],
        u.[IsLocked],
        u.[LastLoginDate],
        u.[ProfileImage],
        u.[DateCreated],
        u.[LastUpdated],
        u.[Id]
    FROM [dbo].[tblUser] u WITH (NOLOCK)
    LEFT JOIN [dbo].[tblRole] r WITH (NOLOCK) ON u.[RoleId] = r.[RoleId] AND r.[IsDeleted] = 0
    WHERE u.[IsDeleted] = 0
      AND (@SearchText IS NULL OR @SearchText = '' 
           OR u.[UserName] LIKE '%' + @SearchText + '%' 
           OR u.[Email] LIKE '%' + @SearchText + '%' 
           OR u.[MobileNumber] LIKE '%' + @SearchText + '%'
           OR r.[RoleName] LIKE '%' + @SearchText + '%')
      AND (@Status IS NULL OR @Status = '' OR @Status = 'All' 
           OR (@Status = 'Active' AND u.[IsActive] = 1) 
           OR (@Status = 'Inactive' AND u.[IsActive] = 0))
      AND (@RoleId IS NULL OR @RoleId <= 0 OR u.[RoleId] = @RoleId)
    ORDER BY COALESCE(u.[LastUpdated], u.[DateCreated]) DESC, u.[UserId] DESC;

    SET NOCOUNT OFF;
END;
GO
