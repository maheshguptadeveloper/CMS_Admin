-- =========================================================================
-- DATABASE SCRIPT: MAKE ENTIRE ANAND NAGAR CITY WEBSITE DYNAMIC
-- TABLES: tblPublicMenu, tblExploreItem, tblTransport, tblCitySetting
-- SEED DATA: Menu, Explore, Transport, Directory, News, About Page, City Settings
-- =========================================================================

-- 1. TABLE: tblPublicMenu
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblPublicMenu')
BEGIN
    CREATE TABLE [dbo].[tblPublicMenu] (
        [MenuId]        INT IDENTITY(1,1) NOT NULL,
        [TitleEn]       NVARCHAR(100) NOT NULL,
        [TitleHi]       NVARCHAR(100) NOT NULL,
        [RouteOrUrl]    NVARCHAR(250) NOT NULL,
        [ParentMenuId]  INT NULL,
        [DisplayOrder]  INT NOT NULL DEFAULT 0,
        [IsActive]      BIT NOT NULL DEFAULT 1,
        [Target]        NVARCHAR(20) NOT NULL DEFAULT '_self',
        [IsSystem]      BIT NOT NULL DEFAULT 0,
        [DateCreated]   DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        [LastUpdated]   DATETIME2 NULL,
        CONSTRAINT [PK_tblPublicMenu] PRIMARY KEY CLUSTERED ([MenuId] ASC)
    );
END;
GO

-- Stored Procedures for tblPublicMenu
CREATE OR ALTER PROCEDURE [dbo].[use_PublicMenu_GetAll]
    @IsActiveOnly BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        [MenuId], [TitleEn], [TitleHi], [RouteOrUrl], [ParentMenuId],
        [DisplayOrder], [IsActive], [Target], [IsSystem], [DateCreated], [LastUpdated]
    FROM [dbo].[tblPublicMenu] WITH (NOLOCK)
    WHERE (@IsActiveOnly = 0 OR [IsActive] = 1)
    ORDER BY [DisplayOrder] ASC, [MenuId] ASC;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_PublicMenu_Save]
    @MenuId INT = 0,
    @TitleEn NVARCHAR(100),
    @TitleHi NVARCHAR(100),
    @RouteOrUrl NVARCHAR(250),
    @ParentMenuId INT = NULL,
    @DisplayOrder INT = 0,
    @IsActive BIT = 1,
    @Target NVARCHAR(20) = '_self',
    @IsSystem BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    IF @MenuId > 0 AND EXISTS (SELECT 1 FROM [dbo].[tblPublicMenu] WHERE [MenuId] = @MenuId)
    BEGIN
        UPDATE [dbo].[tblPublicMenu]
        SET [TitleEn] = @TitleEn,
            [TitleHi] = @TitleHi,
            [RouteOrUrl] = @RouteOrUrl,
            [ParentMenuId] = @ParentMenuId,
            [DisplayOrder] = @DisplayOrder,
            [IsActive] = @IsActive,
            [Target] = @Target,
            [IsSystem] = @IsSystem,
            [LastUpdated] = SYSDATETIME()
        WHERE [MenuId] = @MenuId;

        SELECT @MenuId AS [MenuId];
    END
    ELSE
    BEGIN
        INSERT INTO [dbo].[tblPublicMenu]
        ([TitleEn], [TitleHi], [RouteOrUrl], [ParentMenuId], [DisplayOrder], [IsActive], [Target], [IsSystem], [DateCreated])
        VALUES
        (@TitleEn, @TitleHi, @RouteOrUrl, @ParentMenuId, @DisplayOrder, @IsActive, @Target, @IsSystem, SYSDATETIME());

        SELECT SCOPE_IDENTITY() AS [MenuId];
    END
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_PublicMenu_Delete]
    @MenuId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM [dbo].[tblPublicMenu] WHERE [MenuId] = @MenuId;
    SELECT 1 AS [Success];
END;
GO

-- Seed tblPublicMenu if empty
IF NOT EXISTS (SELECT 1 FROM [dbo].[tblPublicMenu])
BEGIN
    INSERT INTO [dbo].[tblPublicMenu] ([TitleEn], [TitleHi], [RouteOrUrl], [ParentMenuId], [DisplayOrder], [IsActive], [Target], [IsSystem])
    VALUES
    ('Home', N'होम', '/', NULL, 1, 1, '_self', 1),
    ('About', N'परिचय', '/about', NULL, 2, 1, '_self', 1),
    ('Explore', N'दर्शन', '/explore', NULL, 3, 1, '_self', 1),
    ('Events', N'आयोजन', '/events', NULL, 4, 1, '_self', 1),
    ('Directory', N'निर्देशिका', '/directory', NULL, 5, 1, '_self', 1),
    ('Transport', N'परिवहन', '/transport', NULL, 6, 1, '_self', 1),
    ('Updates', N'समाचार', '/news', NULL, 7, 1, '_self', 1),
    ('Contact', N'संपर्क', '/contact', NULL, 8, 1, '_self', 1);
END;
GO

-- 2. TABLE: tblExploreItem
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblExploreItem')
BEGIN
    CREATE TABLE [dbo].[tblExploreItem] (
        [ExploreId]         INT IDENTITY(1,1) NOT NULL,
        [Slug]              NVARCHAR(100) NOT NULL,
        [TitleEn]           NVARCHAR(200) NOT NULL,
        [TitleHi]           NVARCHAR(200) NULL,
        [CategoryLabelEn]   NVARCHAR(100) NOT NULL,
        [CategoryLabelHi]   NVARCHAR(100) NULL,
        [LocationEn]        NVARCHAR(250) NOT NULL,
        [LocationHi]        NVARCHAR(250) NULL,
        [SummaryEn]         NVARCHAR(1000) NOT NULL,
        [SummaryHi]         NVARCHAR(1000) NULL,
        [HistoryEn]         NVARCHAR(MAX) NULL,
        [HistoryHi]         NVARCHAR(MAX) NULL,
        [Image]             NVARCHAR(500) NOT NULL,
        [OfficialLink]      NVARCHAR(500) NULL,
        [DisplayOrder]      INT NOT NULL DEFAULT 0,
        [IsActive]          BIT NOT NULL DEFAULT 1,
        [IsDeleted]         BIT NOT NULL DEFAULT 0,
        [DateCreated]       DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        [LastUpdated]       DATETIME2 NULL,
        CONSTRAINT [PK_tblExploreItem] PRIMARY KEY CLUSTERED ([ExploreId] ASC)
    );
END;
GO

-- Stored Procedures for tblExploreItem
CREATE OR ALTER PROCEDURE [dbo].[use_Explore_GetAll]
    @IsActiveOnly BIT = 1,
    @SearchText NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        [ExploreId], [Slug], [TitleEn], [TitleHi], [CategoryLabelEn], [CategoryLabelHi],
        [LocationEn], [LocationHi], [SummaryEn], [SummaryHi], [HistoryEn], [HistoryHi],
        [Image], [OfficialLink], [DisplayOrder], [IsActive], [DateCreated], [LastUpdated]
    FROM [dbo].[tblExploreItem] WITH (NOLOCK)
    WHERE [IsDeleted] = 0
      AND (@IsActiveOnly = 0 OR [IsActive] = 1)
      AND (@SearchText IS NULL OR [TitleEn] LIKE '%' + @SearchText + '%' OR [LocationEn] LIKE '%' + @SearchText + '%')
    ORDER BY [DisplayOrder] ASC, [ExploreId] ASC;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Explore_GetById]
    @ExploreId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        [ExploreId], [Slug], [TitleEn], [TitleHi], [CategoryLabelEn], [CategoryLabelHi],
        [LocationEn], [LocationHi], [SummaryEn], [SummaryHi], [HistoryEn], [HistoryHi],
        [Image], [OfficialLink], [DisplayOrder], [IsActive], [DateCreated], [LastUpdated]
    FROM [dbo].[tblExploreItem] WITH (NOLOCK)
    WHERE [ExploreId] = @ExploreId AND [IsDeleted] = 0;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Explore_Save]
    @ExploreId INT = 0,
    @Slug NVARCHAR(100),
    @TitleEn NVARCHAR(200),
    @TitleHi NVARCHAR(200) = NULL,
    @CategoryLabelEn NVARCHAR(100),
    @CategoryLabelHi NVARCHAR(100) = NULL,
    @LocationEn NVARCHAR(250),
    @LocationHi NVARCHAR(250) = NULL,
    @SummaryEn NVARCHAR(1000),
    @SummaryHi NVARCHAR(1000) = NULL,
    @HistoryEn NVARCHAR(MAX) = NULL,
    @HistoryHi NVARCHAR(MAX) = NULL,
    @Image NVARCHAR(500),
    @OfficialLink NVARCHAR(500) = NULL,
    @DisplayOrder INT = 0,
    @IsActive BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF @ExploreId > 0 AND EXISTS (SELECT 1 FROM [dbo].[tblExploreItem] WHERE [ExploreId] = @ExploreId)
    BEGIN
        UPDATE [dbo].[tblExploreItem]
        SET [Slug] = @Slug,
            [TitleEn] = @TitleEn,
            [TitleHi] = @TitleHi,
            [CategoryLabelEn] = @CategoryLabelEn,
            [CategoryLabelHi] = @CategoryLabelHi,
            [LocationEn] = @LocationEn,
            [LocationHi] = @LocationHi,
            [SummaryEn] = @SummaryEn,
            [SummaryHi] = @SummaryHi,
            [HistoryEn] = @HistoryEn,
            [HistoryHi] = @HistoryHi,
            [Image] = @Image,
            [OfficialLink] = @OfficialLink,
            [DisplayOrder] = @DisplayOrder,
            [IsActive] = @IsActive,
            [LastUpdated] = SYSDATETIME()
        WHERE [ExploreId] = @ExploreId;

        SELECT @ExploreId AS [ExploreId];
    END
    ELSE
    BEGIN
        INSERT INTO [dbo].[tblExploreItem]
        ([Slug], [TitleEn], [TitleHi], [CategoryLabelEn], [CategoryLabelHi], [LocationEn], [LocationHi],
         [SummaryEn], [SummaryHi], [HistoryEn], [HistoryHi], [Image], [OfficialLink], [DisplayOrder], [IsActive], [DateCreated])
        VALUES
        (@Slug, @TitleEn, @TitleHi, @CategoryLabelEn, @CategoryLabelHi, @LocationEn, @LocationHi,
         @SummaryEn, @SummaryHi, @HistoryEn, @HistoryHi, @Image, @OfficialLink, @DisplayOrder, @IsActive, SYSDATETIME());

        SELECT SCOPE_IDENTITY() AS [ExploreId];
    END
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Explore_Delete]
    @ExploreId INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblExploreItem]
    SET [IsDeleted] = 1, [LastUpdated] = SYSDATETIME()
    WHERE [ExploreId] = @ExploreId;
    SELECT 1 AS [Success];
END;
GO

-- Seed tblExploreItem if empty
IF NOT EXISTS (SELECT 1 FROM [dbo].[tblExploreItem])
BEGIN
    INSERT INTO [dbo].[tblExploreItem]
    ([Slug], [TitleEn], [TitleHi], [CategoryLabelEn], [CategoryLabelHi], [LocationEn], [LocationHi], [SummaryEn], [SummaryHi], [HistoryEn], [HistoryHi], [Image], [OfficialLink], [DisplayOrder], [IsActive])
    VALUES
    (
        'lehda-devi',
        'Lehda Devi Temple',
        N'लेहड़ा देवी मंदिर',
        'Heritage & Pilgrimage',
        N'विरासत और तीर्थस्थल',
        'Adrauna area, near Pharenda, Maharajganj',
        N'अदरौना क्षेत्र, फरेंदा के निकट, महाराजगंज',
        'A notable pilgrimage site dedicated to Goddess Durga, associated with the area''s forest traditions and local religious heritage.',
        N'माँ दुर्गा को समर्पित एक प्रसिद्ध तीर्थस्थल, जिसका संबंध क्षेत्र की वन-परंपराओं और स्थानीय धार्मिक विरासत से है।',
        'The Maharajganj district administration describes the temple as being located in an area once covered by a dense forest known as Adravan, near the Pahh river. According to local religious belief, the Pandavas spent part of their exile in this forest region, where Arjuna worshipped Vanadevi. Tradition says Goddess Durga blessed Arjuna and a shrine was established at the site.',
        N'महाराजगंज जिला प्रशासन के अनुसार यह मंदिर पहले आद्रवन नामक घने जंगल वाले क्षेत्र में, पवह नदी के पास स्थित था। स्थानीय धार्मिक मान्यताओं के अनुसार पांडवों ने अपने अज्ञातवास का कुछ समय इस वन क्षेत्र में बिताया था, जहाँ अर्जुन ने वनदेवी की उपासना की थी। मान्यता है कि माँ दुर्गा ने अर्जुन को आशीर्वाद दिया और इस स्थान पर एक पावन धाम स्थापित हुआ।',
        'Images/Ornate Hindu Goddess Shrine with Garlands.png',
        'https://maharajganj.nic.in/tourist-place/temple-of-goddess-lehda/',
        1,
        1
    ),
    (
        'railway-junction',
        'Anand Nagar Junction',
        N'आनंद नगर जंक्शन',
        'Heritage & Transport',
        N'विरासत और परिवहन',
        'Pharenda Town Centre, Maharajganj',
        N'फरेंदा नगर केंद्र, महाराजगंज',
        'The historic railway junction connecting Pharenda with Gorakhpur, Gonda, and the border town of Nautanwa near Nepal.',
        N'ऐतिहासिक रेलवे जंक्शन जो फरेंदा को गोरखपुर, गोंडा और नेपाल सीमा के निकट नौतनवा से जोड़ता है।',
        'Anand Nagar Junction is a vital hub for north-eastern railway connectivity. Established early in the 20th century, it has fostered trade, education, and pilgrims journeying towards Lumbini and Nepal.',
        N'आनंद नगर जंक्शन पूर्वोत्तर रेलवे का एक प्रमुख केंद्र है। 20वीं शताब्दी के प्रारंभ में स्थापित यह स्टेशन व्यापार, शिक्षा और लुम्बिनी व नेपाल जाने वाले यात्रियों के लिए महत्वपूर्ण केंद्र रहा है।',
        'Images/Anand Nagar Junction Station Entrance.png',
        NULL,
        2,
        1
    ),
    (
        'local-markets',
        'Bustling Local Markets',
        N'स्थानीय बाज़ार और जनजीवन',
        'Culture & Commerce',
        N'संस्कृति और व्यापार',
        'Main Road & Station Market, Pharenda',
        N'मुख्य मार्ग एवं स्टेशन बाज़ार, फरेंदा',
        'Experience everyday life in Anand Nagar with vibrant vegetable markets, sweet shops, textiles, and traditional crafts.',
        N'सब्जी मंडी, पारंपरिक मिष्ठान भंडारों, वस्त्रों और स्थानीय कारीगरी से सजे आनंद नगर के बाज़ारों का जीवंत अनुभव।',
        'Pharenda market has long served as the primary trading and commercial exchange center for surrounding agricultural villages in Maharajganj district.',
        N'फरेंदा का बाज़ार महाराजगंज जिले के आसपास के सभी कृषि प्रधान गाँवों के लिए सदियों से मुख्य व्यापारिक केंद्र रहा है।',
        'Images/Vibrant Indian Street Market.png',
        NULL,
        3,
        1
    );
END;
GO

-- 3. TABLE: tblTransport
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblTransport')
BEGIN
    CREATE TABLE [dbo].[tblTransport] (
        [TransportId]       INT IDENTITY(1,1) NOT NULL,
        [Category]          NVARCHAR(50) NOT NULL, -- railway, bus, road, nearby, airport
        [CategoryLabelEn]   NVARCHAR(100) NOT NULL,
        [CategoryLabelHi]   NVARCHAR(100) NULL,
        [TitleEn]           NVARCHAR(200) NOT NULL,
        [TitleHi]           NVARCHAR(200) NULL,
        [BadgeEn]           NVARCHAR(100) NULL,
        [BadgeHi]           NVARCHAR(100) NULL,
        [Icon]              NVARCHAR(50) NOT NULL DEFAULT '🚆',
        [SummaryEn]         NVARCHAR(1000) NOT NULL,
        [SummaryHi]         NVARCHAR(1000) NULL,
        [DetailsEnJson]     NVARCHAR(MAX) NOT NULL,
        [DetailsHiJson]     NVARCHAR(MAX) NULL,
        [MapLink]           NVARCHAR(500) NULL,
        [DisplayOrder]      INT NOT NULL DEFAULT 0,
        [IsActive]          BIT NOT NULL DEFAULT 1,
        [IsDeleted]         BIT NOT NULL DEFAULT 0,
        [DateCreated]       DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        [LastUpdated]       DATETIME2 NULL,
        CONSTRAINT [PK_tblTransport] PRIMARY KEY CLUSTERED ([TransportId] ASC)
    );
END;
GO

-- Stored Procedures for tblTransport
CREATE OR ALTER PROCEDURE [dbo].[use_Transport_GetAll]
    @IsActiveOnly BIT = 1,
    @Category NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        [TransportId], [Category], [CategoryLabelEn], [CategoryLabelHi],
        [TitleEn], [TitleHi], [BadgeEn], [BadgeHi], [Icon],
        [SummaryEn], [SummaryHi], [DetailsEnJson], [DetailsHiJson],
        [MapLink], [DisplayOrder], [IsActive], [DateCreated], [LastUpdated]
    FROM [dbo].[tblTransport] WITH (NOLOCK)
    WHERE [IsDeleted] = 0
      AND (@IsActiveOnly = 0 OR [IsActive] = 1)
      AND (@Category IS NULL OR @Category = '' OR @Category = 'all' OR [Category] = @Category)
    ORDER BY [DisplayOrder] ASC, [TransportId] ASC;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Transport_GetById]
    @TransportId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        [TransportId], [Category], [CategoryLabelEn], [CategoryLabelHi],
        [TitleEn], [TitleHi], [BadgeEn], [BadgeHi], [Icon],
        [SummaryEn], [SummaryHi], [DetailsEnJson], [DetailsHiJson],
        [MapLink], [DisplayOrder], [IsActive], [DateCreated], [LastUpdated]
    FROM [dbo].[tblTransport] WITH (NOLOCK)
    WHERE [TransportId] = @TransportId AND [IsDeleted] = 0;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Transport_Save]
    @TransportId INT = 0,
    @Category NVARCHAR(50),
    @CategoryLabelEn NVARCHAR(100),
    @CategoryLabelHi NVARCHAR(100) = NULL,
    @TitleEn NVARCHAR(200),
    @TitleHi NVARCHAR(200) = NULL,
    @BadgeEn NVARCHAR(100) = NULL,
    @BadgeHi NVARCHAR(100) = NULL,
    @Icon NVARCHAR(50) = '🚆',
    @SummaryEn NVARCHAR(1000),
    @SummaryHi NVARCHAR(1000) = NULL,
    @DetailsEnJson NVARCHAR(MAX),
    @DetailsHiJson NVARCHAR(MAX) = NULL,
    @MapLink NVARCHAR(500) = NULL,
    @DisplayOrder INT = 0,
    @IsActive BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF @TransportId > 0 AND EXISTS (SELECT 1 FROM [dbo].[tblTransport] WHERE [TransportId] = @TransportId)
    BEGIN
        UPDATE [dbo].[tblTransport]
        SET [Category] = @Category,
            [CategoryLabelEn] = @CategoryLabelEn,
            [CategoryLabelHi] = @CategoryLabelHi,
            [TitleEn] = @TitleEn,
            [TitleHi] = @TitleHi,
            [BadgeEn] = @BadgeEn,
            [BadgeHi] = @BadgeHi,
            [Icon] = @Icon,
            [SummaryEn] = @SummaryEn,
            [SummaryHi] = @SummaryHi,
            [DetailsEnJson] = @DetailsEnJson,
            [DetailsHiJson] = @DetailsHiJson,
            [MapLink] = @MapLink,
            [DisplayOrder] = @DisplayOrder,
            [IsActive] = @IsActive,
            [LastUpdated] = SYSDATETIME()
        WHERE [TransportId] = @TransportId;

        SELECT @TransportId AS [TransportId];
    END
    ELSE
    BEGIN
        INSERT INTO [dbo].[tblTransport]
        ([Category], [CategoryLabelEn], [CategoryLabelHi], [TitleEn], [TitleHi], [BadgeEn], [BadgeHi],
         [Icon], [SummaryEn], [SummaryHi], [DetailsEnJson], [DetailsHiJson], [MapLink], [DisplayOrder], [IsActive], [DateCreated])
        VALUES
        (@Category, @CategoryLabelEn, @CategoryLabelHi, @TitleEn, @TitleHi, @BadgeEn, @BadgeHi,
         @Icon, @SummaryEn, @SummaryHi, @DetailsEnJson, @DetailsHiJson, @MapLink, @DisplayOrder, @IsActive, SYSDATETIME());

        SELECT SCOPE_IDENTITY() AS [TransportId];
    END
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Transport_Delete]
    @TransportId INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblTransport]
    SET [IsDeleted] = 1, [LastUpdated] = SYSDATETIME()
    WHERE [TransportId] = @TransportId;
    SELECT 1 AS [Success];
END;
GO

-- Seed tblTransport if empty
IF NOT EXISTS (SELECT 1 FROM [dbo].[tblTransport])
BEGIN
    INSERT INTO [dbo].[tblTransport]
    ([Category], [CategoryLabelEn], [CategoryLabelHi], [TitleEn], [TitleHi], [BadgeEn], [BadgeHi], [Icon], [SummaryEn], [SummaryHi], [DetailsEnJson], [DetailsHiJson], [MapLink], [DisplayOrder], [IsActive])
    VALUES
    (
        'railway',
        'Railway',
        N'रेल सेवा',
        'Anand Nagar Junction (Station Code: ANDN)',
        N'आनंद नगर जंक्शन (स्टेशन कोड: ANDN)',
        'Major Hub',
        N'प्रमुख स्टेशन',
        '🚆',
        'Crucial North Eastern Railway junction connecting the town with Gorakhpur, Gonda, and the international border route toward Nautanwa and Nepal.',
        N'पूर्वोत्तर रेलवे का महत्वपूर्ण जंक्शन जो शहर को गोरखपुर, गोंडा और नौतनवा व नेपाल सीमा से जोड़ता है।',
        '["Direct train links to Gorakhpur (approx. 1 hour travel time)","Branch line to Nautanwa for pilgrims traveling to Lumbini, Nepal","Direct expresses toward Gonda, Lucknow, Kanpur, and Delhi","Equipped with waiting halls, computerized PRS booking, and tea stalls"]',
        N'["गोरखपुर के लिए निरंतर ट्रेन सुविधा (लगभग 1 घंटे का समय)","नेपाल/लुम्बिनी जाने वाले यात्रियों के लिए नौतनवा शाखा लाइन","गोंडा, लखनऊ, कानपुर और दिल्ली के लिए रेल सेवा","प्रतीक्षालय, कंप्यूटरीकृत आरक्षण केंद्र और खानपान सुविधाएँ उपलब्ध"]',
        'https://www.google.com/maps/search/?api=1&query=Anand+Nagar+Junction+Railway+Station+Pharenda',
        1,
        1
    ),
    (
        'bus',
        'Bus Service',
        N'बस सेवा',
        'Pharenda Bus Station (UPSRTC & Private)',
        N'फरेंदा बस स्टेशन (रोडवेज एवं निजी)',
        'Frequent Departs',
        N'नियमित बसें',
        '🚌',
        'Regular state roadways buses (UPSRTC) and private coaches operate throughout the day connecting Pharenda with major eastern UP towns.',
        N'उत्तर प्रदेश राज्य सड़क परिवहन निगम (UPSRTC) और निजी बसें दिन भर फरेंदा से आसपास के शहरों के लिए उपलब्ध रहती हैं।',
        '["Frequent bus shuttles to Gorakhpur every 15-20 minutes","Direct routes to Maharajganj district headquarters","Connecting buses to Siddharthnagar, Bansi, and Nautanwa","Boarding points located conveniently on the main crossing"]',
        N'["गोरखपुर के लिए हर 15-20 मिनट में बस सेवा उपलब्ध","महाराजगंज जिला मुख्यालय के लिए सीधी बसें","सिद्धार्थनगर, बांसी और नौतनवा के लिए सुगम कनेक्टिविटी","मुख्य चौराहे के निकट सुविधाजनक बस ठहराव"]',
        NULL,
        2,
        1
    ),
    (
        'road',
        'Road & Highway',
        N'सड़क मार्ग',
        'Road Connectivity & Gorakhpur Highway',
        N'सड़क मार्ग एवं गोरखपुर हाईवे',
        'NH-24 Route',
        N'राष्ट्रीय राजमार्ग मार्ग',
        '🚗',
        'Well-paved, multi-lane road connectivity connects Pharenda directly to Gorakhpur (44 km south) and Sonauli border (45 km north).',
        N'उत्कृष्ट सड़कों और राष्ट्रीय राजमार्ग संपर्क द्वारा फरेंदा दक्षिण में गोरखपुर (44 किमी) तथा उत्तर में सोनौली सीमा (45 किमी) से जुड़ा है।',
        '["Gorakhpur to Anand Nagar: 44 km (~1 hr by car/taxi)","Maharajganj district HQ: ~30 km east","Sonauli (Nepal Border): ~45 km north","Direct state highway route to Siddharthnagar and Naugarh"]',
        N'["गोरखपुर से आनंद नगर: 44 किमी (कार/टैक्सी से ~1 घंटा)","महाराजगंज जिला मुख्यालय: ~30 किमी पूर्व","सोनौली (नेपाल सीमा): ~45 किमी उत्तर","सिद्धार्थनगर और नौगढ़ के लिए सीधा राज्य मार्ग संपर्क"]',
        NULL,
        3,
        1
    ),
    (
        'airport',
        'Airport Access',
        N'हवाई संपर्क',
        'Gorakhpur Airport (Mahayogi Gorakhnath Airport - GOP)',
        N'गोरखपुर हवाई अड्डा (महायोगी गोरखनाथ एयरपोर्ट - GOP)',
        'Nearest Airport (~52 km)',
        N'निकटतम हवाई अड्डा (~52 किमी)',
        '✈️',
        'The nearest commercial civil airport providing daily domestic flights to Delhi, Mumbai, Kolkata, Bengaluru, and Hyderabad.',
        N'निकटतम नागरिक हवाई अड्डा जो दिल्ली, मुंबई, कोलकाता, बेंगलुरु और हैदराबाद के लिए दैनिक उड़ानें प्रदान करता है।',
        '["Distance from Pharenda: ~52 km (approx. 1 hr 15 mins via car)","Direct connections to Delhi, Mumbai, Kolkata, Bengaluru, Hyderabad","Prepaid taxi and car rental booths available at terminal","Connected via four-lane Gorakhpur bypass highway"]',
        N'["फरेंदा से दूरी: ~52 किमी (कार द्वारा लगभग 1 घंटा 15 मिनट)","दिल्ली, मुंबई, कोलकाता, बेंगलुरु, हैदराबाद के लिए सीधी उड़ानें","टर्मिनल पर प्रीपेड टैक्सी और रेंटल कार सेवा उपलब्ध","चार लेन गोरखपुर बाईपास हाईवे से सुगम संपर्क"]',
        NULL,
        4,
        1
    ),
    (
        'nearby',
        'Local Transit & Taxi',
        N'स्थानीय टैक्सी एवं ऑटो',
        'Local Auto-Rickshaw & Taxi Stands',
        N'स्थानीय ऑटो-रिक्शा एवं टैक्सी स्टैंड',
        'Local Mobility',
        N'स्थानीय आवागमन',
        '🛺',
        'E-rickshaws, shared autos, and private app-based/local cabs provide point-to-point mobility throughout Anand Nagar and nearby tehsils.',
        N'ई-रिक्शा, शेयरिंग ऑटो और निजी टैक्सियाँ पूरे आनंद नगर और नजदीकी ग्रामीण क्षेत्रों में सुलभ आवागमन प्रदान करती हैं।',
        '["E-rickshaw stands outside Railway Station and Bus Depot","Shared auto routes to Campierganj, Nautanwa, and Lehra Mandir","24x7 local taxi rentals available on call","Fair fixed fares regulated for common local routes"]',
        N'["रेलवे स्टेशन और बस डिपो के बाहर ई-रिक्शा स्टैंड उपलब्ध","कैंपियरगंज, नौतनवा और लेहड़ा मंदिर के लिए साझा ऑटो सेवा","मांग पर 24 घंटे स्थानीय टैक्सी सेवा उपलब्ध","प्रमुख स्थानीय मार्गों के लिए निर्धारित सुलभ किराया"]',
        NULL,
        5,
        1
    );
END;
GO

-- 4. TABLE: tblCitySetting
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblCitySetting')
BEGIN
    CREATE TABLE [dbo].[tblCitySetting] (
        [SettingKey]        NVARCHAR(100) NOT NULL,
        [SettingValueEn]    NVARCHAR(MAX) NOT NULL,
        [SettingValueHi]    NVARCHAR(MAX) NULL,
        [Category]          NVARCHAR(50) NOT NULL DEFAULT 'General',
        [LastUpdated]       DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        CONSTRAINT [PK_tblCitySetting] PRIMARY KEY CLUSTERED ([SettingKey] ASC)
    );
END;
GO

-- Stored Procedures for tblCitySetting
CREATE OR ALTER PROCEDURE [dbo].[use_CitySetting_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [SettingKey], [SettingValueEn], [SettingValueHi], [Category], [LastUpdated]
    FROM [dbo].[tblCitySetting] WITH (NOLOCK);
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_CitySetting_GetByKey]
    @SettingKey NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [SettingKey], [SettingValueEn], [SettingValueHi], [Category], [LastUpdated]
    FROM [dbo].[tblCitySetting] WITH (NOLOCK)
    WHERE [SettingKey] = @SettingKey;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_CitySetting_Save]
    @SettingKey NVARCHAR(100),
    @SettingValueEn NVARCHAR(MAX),
    @SettingValueHi NVARCHAR(MAX) = NULL,
    @Category NVARCHAR(50) = 'General'
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM [dbo].[tblCitySetting] WHERE [SettingKey] = @SettingKey)
    BEGIN
        UPDATE [dbo].[tblCitySetting]
        SET [SettingValueEn] = @SettingValueEn,
            [SettingValueHi] = @SettingValueHi,
            [Category] = @Category,
            [LastUpdated] = SYSDATETIME()
        WHERE [SettingKey] = @SettingKey;
    END
    ELSE
    BEGIN
        INSERT INTO [dbo].[tblCitySetting] ([SettingKey], [SettingValueEn], [SettingValueHi], [Category], [LastUpdated])
        VALUES (@SettingKey, @SettingValueEn, @SettingValueHi, @Category, SYSDATETIME());
    END
END;
GO

-- Seed tblCitySetting
IF NOT EXISTS (SELECT 1 FROM [dbo].[tblCitySetting] WHERE [SettingKey] = 'CityName')
BEGIN
    INSERT INTO [dbo].[tblCitySetting] ([SettingKey], [SettingValueEn], [SettingValueHi], [Category])
    VALUES
    ('CityName', 'Anand Nagar', N'आनंद नगर', 'General'),
    ('AlternateName', 'Pharenda', N'फरेंदा', 'General'),
    ('Tagline', 'Discover · Connect · Belong', N'खोजें · जुड़ें · अपनापन', 'General'),
    ('Announcement', 'Welcome to the Anand Nagar City Portal', N'आनंद नगर सिटी पोर्टल में आपका स्वागत है', 'General'),
    ('District', 'Maharajganj', N'महाराजगंज', 'Location'),
    ('State', 'Uttar Pradesh', N'उत्तर प्रदेश', 'Location'),
    ('Country', 'India', N'भारत', 'Location'),
    ('Pincode', '273155', '273155', 'Location'),
    ('LocationDetail', 'Near Nepal Border, Northern Uttar Pradesh', N'नेपाल सीमा के निकट, उत्तर प्रदेश', 'Location'),
    ('DistanceToGorakhpur', '44 km North', N'गोरखपुर से 44 किमी उत्तर', 'Location'),
    ('Elevation', '88 metres above sea level', N'समुद्र तल से 88 मीटर', 'Location'),
    ('PrimaryRailwayStation', 'Anand Nagar Junction (ANDN)', N'आनंद नगर जंक्शन (ANDN)', 'Transport'),
    ('PoliceStation', 'Farrenda Police Station', N'फरेंदा कोतवाली पुलिस स्टेशन', 'Emergency'),
    ('HealthCenter', 'Community Health Centre Pharenda', N'सामुदायिक स्वास्थ्य केंद्र फरेंदा', 'Civic'),
    ('EmergencyHelpline', '112', '112', 'Emergency'),
    ('HelplineNumber', '+91 85458 35268', '+91 85458 35268', 'Emergency'),
    ('ContactEmail', 'maheshgupta9793@gmail.com', 'maheshgupta9793@gmail.com', 'General'),
    ('QuickStatsJson', '[{"labelEn":"DISTRICT","labelHi":"जिला","value":"Maharajganj","detailEn":"Uttar Pradesh, India","detailHi":"उत्तर प्रदेश, भारत","icon":"⌖"},{"labelEn":"LOCATION","labelHi":"स्थान","value":"Near Nepal","detailEn":"Northern Uttar Pradesh","detailHi":"उत्तरी उत्तर प्रदेश","icon":"↗"},{"labelEn":"APPROX. DISTANCE","labelHi":"लगभग दूरी","value":"44 km","detailEn":"North of Gorakhpur","detailHi":"गोरखपुर से उत्तर","icon":"⇢"},{"labelEn":"ELEVATION","labelHi":"समुद्र तल से ऊँचाई","value":"88 metres","detailEn":"Above sea level","detailHi":"समुद्र तल से","icon":"◉"}]', NULL, 'General');
END;
GO

-- 5. SEED MISSING DIRECTORY LISTINGS
IF NOT EXISTS (SELECT 1 FROM [dbo].[tblBusinessDirectory] WHERE [BusinessName] LIKE '%Community Health Centre%')
BEGIN
    INSERT INTO [dbo].[tblBusinessDirectory]
    ([BusinessName], [CategoryId], [CategoryName], [ContactPerson], [Phone], [Email], [Website], [Address], [Area], [Pincode], [Description], [OpeningHours], [Status], [IsVerified], [IsFeatured], [IsActive], [CreatedBy])
    VALUES
    (
        'Community Health Centre Pharenda', 2, 'Healthcare & Hospitals', 'Chief Medical Officer', '+91 85458 35268',
        'chc.pharenda@up.gov.in', NULL, 'Block Pharenda, Near Railway Crossing, PIN 273155', 'Main Town', '273155',
        'Primary public medical facility providing emergency care, pediatric OPD, immunization, and maternity services.',
        '24x7 Emergency Services | OPD: 08:00 AM - 02:00 PM', 'Approved', 1, 1, 1, 'MIGRATION'
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[tblBusinessDirectory] WHERE [BusinessName] LIKE '%Police Station%')
BEGIN
    INSERT INTO [dbo].[tblBusinessDirectory]
    ([BusinessName], [CategoryId], [CategoryName], [ContactPerson], [Phone], [Email], [Website], [Address], [Area], [Pincode], [Description], [OpeningHours], [Status], [IsVerified], [IsFeatured], [IsActive], [CreatedBy])
    VALUES
    (
        'Pharenda Police Station', 9, 'Emergency & Public Safety', 'Station House Officer (SHO)', '112 / +91 94544 03875',
        NULL, NULL, 'Police Line Road, Pharenda, Maharajganj', 'Police Lines', '273155',
        'Main local law enforcement and civil safety administrative headquarters for Pharenda tehsil.',
        '24x7 Emergency Response', 'Approved', 1, 1, 1, 'MIGRATION'
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[tblBusinessDirectory] WHERE [BusinessName] LIKE '%Tehsil%')
BEGIN
    INSERT INTO [dbo].[tblBusinessDirectory]
    ([BusinessName], [CategoryId], [CategoryName], [ContactPerson], [Phone], [Email], [Website], [Address], [Area], [Pincode], [Description], [OpeningHours], [Status], [IsVerified], [IsFeatured], [IsActive], [CreatedBy])
    VALUES
    (
        'Tehsil Farenda Revenue & Sub-Divisional Office', 9, 'Government Administration', 'Sub-Divisional Magistrate (SDM)', '+91 5523 222123',
        NULL, NULL, 'Tehsil Campus, Civil Lines, Pharenda', 'Civil Lines', '273155',
        'Administrative block handling civic registrations, certificates, land revenue, and government welfare programs.',
        'Mon - Sat: 10:00 AM - 05:00 PM', 'Approved', 1, 0, 1, 'MIGRATION'
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[tblBusinessDirectory] WHERE [BusinessName] LIKE '%Anand Nagar Junction Railway Station%')
BEGIN
    INSERT INTO [dbo].[tblBusinessDirectory]
    ([BusinessName], [CategoryId], [CategoryName], [ContactPerson], [Phone], [Email], [Website], [Address], [Area], [Pincode], [Description], [OpeningHours], [Status], [IsVerified], [IsFeatured], [IsActive], [CreatedBy])
    VALUES
    (
        'Anand Nagar Junction Railway Station (ANDN)', 5, 'Automobile & Transport', 'Station Master', '139 / +91 5523 222450',
        NULL, NULL, 'Railway Station Road, Pharenda, Maharajganj', 'Station Area', '273155',
        'Major railway junction on Gorakhpur-Gonda and Nautanwa branch lines operated by North Eastern Railway.',
        '24 Hours Railway Operations', 'Approved', 1, 1, 1, 'MIGRATION'
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[tblBusinessDirectory] WHERE [BusinessName] LIKE '%Government Inter College%')
BEGIN
    INSERT INTO [dbo].[tblBusinessDirectory]
    ([BusinessName], [CategoryId], [CategoryName], [ContactPerson], [Phone], [Email], [Website], [Address], [Area], [Pincode], [Description], [OpeningHours], [Status], [IsVerified], [IsFeatured], [IsActive], [CreatedBy])
    VALUES
    (
        'Government Inter College Pharenda', 4, 'Education & Schools', 'Principal Office', '+91 94150 12345',
        NULL, NULL, 'College Road, Near Block Office, Pharenda', 'College Road', '273155',
        'Premier government educational institution offering secondary and senior secondary education.',
        'Mon - Sat: 08:00 AM - 02:00 PM', 'Approved', 1, 0, 1, 'MIGRATION'
    );
END;
GO

-- 6. ENSURE ABOUT PAGE HAS COMPLETE DYNAMIC CONTENT AND SLUGS ('about' AND 'about-anand-nagar')
IF NOT EXISTS (SELECT 1 FROM [dbo].[tblPage] WHERE [Slug] = 'about')
BEGIN
    INSERT INTO [dbo].[tblPage]
    ([Title], [Slug], [Summary], [Content], [Language], [Author], [PublishDate], [Status], [Featured], [CoverImage], [CreatedBy])
    VALUES
    (
        'About Anand Nagar', 'about',
        'A town with its own story. Known as Pharenda or Anandnagar, Anand Nagar is a town in Maharajganj district, Uttar Pradesh.',
        '<div class="dynamic-about-page">
           <p class="lead">Pharenda, also known as Anand Nagar, is a town in Maharajganj district of Uttar Pradesh, India. Located in northern India near the Nepal border, it is approximately 44 kilometres north of Gorakhpur.</p>
           <h3>Our Roots & Identity</h3>
           <p>Its identity is intimately connected with surrounding agricultural villages, vibrant local markets, railway heritage, public services, and warm community life.</p>
           <h3>Maharajganj District Heritage</h3>
           <p>Maharajganj district was formally created on 2 October 1989 from Gorakhpur district. Pharenda serves as a prominent administrative tehsil and economic hub for north-eastern Uttar Pradesh.</p>
           <h3>Connectivity & Transport</h3>
           <p>Anand Nagar Junction (ANDN) serves as a vital railway hub connecting with Gorakhpur, Gonda, and the international trade and pilgrimage route leading to Nautanwa, Sonauli, and Lumbini, Nepal.</p>
           <h3>Local Economy & Traditions</h3>
           <p>Agriculture, retail trade, craftsmanship, and local markets drive the economic life of Pharenda. Rich festival celebrations, religious shrines including Lehra Devi Mandir, and seasonal fairs showcase the cultural warmth of our community.</p>
         </div>',
        'English', 'Admin', '2026-10-01', 'Published', 1, '/Images/Vibrant Indian Street Market.png', 'MIGRATION'
    );
END;
GO
