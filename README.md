# UrlShortener_API

# UrlShortener_API

---- =============================================
---- 1. Create Users Table
---- =============================================
----CREATE TABLE [dbo].[Users] (
----    [Id] INT IDENTITY(1,1) PRIMARY KEY,
----    [FirstName] NVARCHAR(100) NOT NULL,
----    [LastName] NVARCHAR(100) NOT NULL,
----    [Email] NVARCHAR(255) NOT NULL UNIQUE,
----    [Username] NVARCHAR(100) NOT NULL UNIQUE,
----    [PasswordHash] NVARCHAR(255) NOT NULL,
----    [DateCreated] DATETIME DEFAULT GETDATE()
----);
----GO

---- =============================================
---- 2. Insert Default Admin User
---- =============================================
---- Hash of "Password123" using SHA-256:
---- 008C70392E3ABFBD0FA47BBC2ED96AA99BD49E159727FCBA0F2E6ABEB3A9D601
--INSERT INTO [dbo].[Users] (
--    [FirstName],
--    [LastName],
--    [Email],
--    [Username],
--    [PasswordHash]
--)
--VALUES (
--    'System',
--    'Admin',
--    'admin@test.com',
--    'admin',
--    '008C70392E3ABFBD0FA47BBC2ED96AA99BD49E159727FCBA0F2E6ABEB3A9D601'
--);
--GO

--CREATE TABLE [dbo].[Urls] (
--    [Id] INT IDENTITY(1,1) PRIMARY KEY,
--	[UserId] INT NOT NULL,
--    [ShortUrl] NVARCHAR(100) NOT NULL,
--    [OriginalUrl] NVARCHAR(100) NOT NULL,
--    [UrlClicks] INT,
--    [SharePercentage] INT,
--    [DateCreated] DATETIME DEFAULT GETDATE(),
--	CONSTRAINT FK_Urls_Users FOREIGN KEY ([UserId])
--        REFERENCES [dbo].[Users]([Id])
--        ON DELETE CASCADE
--);

--CREATE TABLE [dbo].[UrlClicks] (
--    [Id] INT IDENTITY(1,1) PRIMARY KEY,
--    [ShortUrlId] INT NOT NULL,
--    [DateCreated] DATETIME DEFAULT GETDATE(),
--    CONSTRAINT FK_UrlClicks_Urls FOREIGN KEY ([ShortUrlId])
--        REFERENCES [dbo].[Urls]([Id])
--        ON DELETE CASCADE
--);

--CREATE TABLE [dbo].[Wallet] (
--	[Id] INT IDENTITY(1,1) PRIMARY KEY,
--	[UserId] INT NOT NULL,
--    [Amount] DECIMAL(18,2),
--    [DateCreated] DATETIME DEFAULT GETDATE(),
--	CONSTRAINT FK_Wallet_Users FOREIGN KEY ([UserId])
--        REFERENCES [dbo].[Users]([Id])
--        ON DELETE CASCADE
--);

