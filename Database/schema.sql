-- ============================================================
-- Connect Platform — Full Database Schema
-- Target: SQL Server (SSMS)
-- Generated: 2026-04-09
-- ============================================================

USE master;
GO

-- Create database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'ConnectDb')
BEGIN
    CREATE DATABASE ConnectDb;
END
GO

USE ConnectDb;
GO

-- ============================================================
-- SITES
-- ============================================================
IF OBJECT_ID('dbo.Sites', 'U') IS NULL
CREATE TABLE dbo.Sites (
    SiteId      INT             NOT NULL IDENTITY(1,1),
    Name        NVARCHAR(100)   NOT NULL,
    IsActive    BIT             NOT NULL DEFAULT 1,
    CreatedAt   DATETIME2       NOT NULL DEFAULT GETUTCDATE(),

    CONSTRAINT PK_Sites PRIMARY KEY (SiteId)
);
GO

-- ============================================================
-- USERS
-- ============================================================
IF OBJECT_ID('dbo.Users', 'U') IS NULL
CREATE TABLE dbo.Users (
    UserId              INT             NOT NULL IDENTITY(1,1),
    SiteId              INT             NOT NULL,
    OAuthProvider       TINYINT         NOT NULL,   -- 1=Google, 2=Apple, 3=Facebook
    OAuthSubject        NVARCHAR(256)   NOT NULL,
    Email               NVARCHAR(256)   NOT NULL,
    DisplayName         NVARCHAR(100)   NOT NULL,
    Role                TINYINT         NOT NULL,   -- 1=Viewer, 2=Host, 3=Admin
    Gender              TINYINT         NULL,       -- 1=Male, 2=Female, 3=Other
    DateOfBirth         DATE            NOT NULL,
    AgeVerifiedSelf     BIT             NOT NULL DEFAULT 0,
    CountryCode         CHAR(2)         NOT NULL DEFAULT 'ZA',
    IsActive            BIT             NOT NULL DEFAULT 1,
    CreatedAt           DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    LastLoginAt         DATETIME2       NULL,

    CONSTRAINT PK_Users PRIMARY KEY (UserId),
    CONSTRAINT FK_Users_Sites FOREIGN KEY (SiteId) REFERENCES dbo.Sites (SiteId),
    CONSTRAINT UQ_Users_OAuthProviderSubject UNIQUE (OAuthProvider, OAuthSubject)
);
GO

CREATE INDEX IX_Users_SiteId     ON dbo.Users (SiteId);
CREATE INDEX IX_Users_Email      ON dbo.Users (Email);
CREATE INDEX IX_Users_Role       ON dbo.Users (Role);
GO

-- ============================================================
-- USER PROFILES
-- ============================================================
IF OBJECT_ID('dbo.UserProfiles', 'U') IS NULL
CREATE TABLE dbo.UserProfiles (
    UserProfileId           INT             NOT NULL IDENTITY(1,1),
    UserId                  INT             NOT NULL,
    Bio                     NVARCHAR(500)   NULL,
    IsHostApproved          BIT             NOT NULL DEFAULT 0,
    HostApprovedAt          DATETIME2       NULL,
    HostApprovedByUserId    INT             NULL,
    IdDocumentUrl           NVARCHAR(1000)  NULL,
    IdVerifiedAt            DATETIME2       NULL,
    TokenRatePerMinute      INT             NOT NULL DEFAULT 10,
    UpdatedAt               DATETIME2       NOT NULL DEFAULT GETUTCDATE(),

    CONSTRAINT PK_UserProfiles PRIMARY KEY (UserProfileId),
    CONSTRAINT FK_UserProfiles_Users FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId),
    CONSTRAINT FK_UserProfiles_ApprovedBy FOREIGN KEY (HostApprovedByUserId) REFERENCES dbo.Users (UserId),
    CONSTRAINT UQ_UserProfiles_UserId UNIQUE (UserId)
);
GO

-- ============================================================
-- USER PHOTOS
-- ============================================================
IF OBJECT_ID('dbo.UserPhotos', 'U') IS NULL
CREATE TABLE dbo.UserPhotos (
    UserPhotoId     INT             NOT NULL IDENTITY(1,1),
    UserId          INT             NOT NULL,
    ImageUrl        NVARCHAR(1000)  NOT NULL,
    SortOrder       TINYINT         NOT NULL DEFAULT 1,
    IsProfilePhoto  BIT             NOT NULL DEFAULT 0,
    IsApproved      BIT             NOT NULL DEFAULT 0,
    ApprovedAt      DATETIME2       NULL,
    UploadedAt      DATETIME2       NOT NULL DEFAULT GETUTCDATE(),

    CONSTRAINT PK_UserPhotos PRIMARY KEY (UserPhotoId),
    CONSTRAINT FK_UserPhotos_Users FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId),
    CONSTRAINT CK_UserPhotos_SortOrder CHECK (SortOrder BETWEEN 1 AND 6)
);
GO

CREATE INDEX IX_UserPhotos_UserId ON dbo.UserPhotos (UserId);
GO

-- ============================================================
-- USER SOCIAL LINKS
-- ============================================================
IF OBJECT_ID('dbo.UserSocialLinks', 'U') IS NULL
CREATE TABLE dbo.UserSocialLinks (
    UserSocialLinkId    INT             NOT NULL IDENTITY(1,1),
    UserId              INT             NOT NULL,
    Platform            TINYINT         NOT NULL,   -- 1=Instagram, 2=TikTok, 3=Twitter, 4=YouTube
    Url                 NVARCHAR(500)   NOT NULL,

    CONSTRAINT PK_UserSocialLinks PRIMARY KEY (UserSocialLinkId),
    CONSTRAINT FK_UserSocialLinks_Users FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId),
    CONSTRAINT UQ_UserSocialLinks_UserPlatform UNIQUE (UserId, Platform)
);
GO

-- ============================================================
-- TOKEN PACKAGES
-- ============================================================
IF OBJECT_ID('dbo.TokenPackages', 'U') IS NULL
CREATE TABLE dbo.TokenPackages (
    TokenPackageId  INT             NOT NULL IDENTITY(1,1),
    SiteId          INT             NOT NULL,
    Name            NVARCHAR(100)   NOT NULL,
    TokenAmount     INT             NOT NULL,
    PriceZAR        DECIMAL(10,2)   NOT NULL,
    IsActive        BIT             NOT NULL DEFAULT 1,

    CONSTRAINT PK_TokenPackages PRIMARY KEY (TokenPackageId),
    CONSTRAINT FK_TokenPackages_Sites FOREIGN KEY (SiteId) REFERENCES dbo.Sites (SiteId),
    CONSTRAINT CK_TokenPackages_TokenAmount CHECK (TokenAmount > 0),
    CONSTRAINT CK_TokenPackages_PriceZAR CHECK (PriceZAR > 0)
);
GO

-- ============================================================
-- TOKEN WALLETS
-- ============================================================
IF OBJECT_ID('dbo.TokenWallets', 'U') IS NULL
CREATE TABLE dbo.TokenWallets (
    TokenWalletId   INT         NOT NULL IDENTITY(1,1),
    UserId          INT         NOT NULL,
    Balance         INT         NOT NULL DEFAULT 0,
    UpdatedAt       DATETIME2   NOT NULL DEFAULT GETUTCDATE(),

    CONSTRAINT PK_TokenWallets PRIMARY KEY (TokenWalletId),
    CONSTRAINT FK_TokenWallets_Users FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId),
    CONSTRAINT UQ_TokenWallets_UserId UNIQUE (UserId),
    CONSTRAINT CK_TokenWallets_Balance CHECK (Balance >= 0)
);
GO

-- ============================================================
-- TOKEN PURCHASES
-- ============================================================
IF OBJECT_ID('dbo.TokenPurchases', 'U') IS NULL
CREATE TABLE dbo.TokenPurchases (
    TokenPurchaseId     INT             NOT NULL IDENTITY(1,1),
    UserId              INT             NOT NULL,
    TokenPackageId      INT             NOT NULL,
    TokenAmount         INT             NOT NULL,
    AmountPaidZAR       DECIMAL(10,2)   NOT NULL,
    PaymentProvider     TINYINT         NOT NULL,   -- 1=PayFast, 2=Ozow
    PaymentReference    NVARCHAR(200)   NULL,
    Status              TINYINT         NOT NULL DEFAULT 1, -- 1=Pending, 2=Completed, 3=Failed, 4=Refunded
    CreatedAt           DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    CompletedAt         DATETIME2       NULL,

    CONSTRAINT PK_TokenPurchases PRIMARY KEY (TokenPurchaseId),
    CONSTRAINT FK_TokenPurchases_Users FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId),
    CONSTRAINT FK_TokenPurchases_TokenPackages FOREIGN KEY (TokenPackageId) REFERENCES dbo.TokenPackages (TokenPackageId)
);
GO

CREATE INDEX IX_TokenPurchases_UserId ON dbo.TokenPurchases (UserId);
GO

-- ============================================================
-- TOKEN TRANSACTIONS
-- ============================================================
IF OBJECT_ID('dbo.TokenTransactions', 'U') IS NULL
CREATE TABLE dbo.TokenTransactions (
    TokenTransactionId  INT             NOT NULL IDENTITY(1,1),
    UserId              INT             NOT NULL,
    Type                TINYINT         NOT NULL,   -- 1=Purchase, 2=SessionSpend, 3=Refund, 4=AdminAdjust
    Amount              INT             NOT NULL,   -- Positive=credit, Negative=debit
    BalanceAfter        INT             NOT NULL,
    RelatedEntityId     INT             NULL,       -- FK to TokenPurchaseId or SessionId depending on Type
    Notes               NVARCHAR(500)   NULL,
    CreatedAt           DATETIME2       NOT NULL DEFAULT GETUTCDATE(),

    CONSTRAINT PK_TokenTransactions PRIMARY KEY (TokenTransactionId),
    CONSTRAINT FK_TokenTransactions_Users FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId)
);
GO

CREATE INDEX IX_TokenTransactions_UserId      ON dbo.TokenTransactions (UserId);
CREATE INDEX IX_TokenTransactions_CreatedAt   ON dbo.TokenTransactions (CreatedAt);
GO

-- ============================================================
-- PLATFORM EARNING RULES
-- ============================================================
IF OBJECT_ID('dbo.PlatformEarningRules', 'U') IS NULL
CREATE TABLE dbo.PlatformEarningRules (
    PlatformEarningRuleId   INT             NOT NULL IDENTITY(1,1),
    SiteId                  INT             NOT NULL,
    CountryCode             CHAR(2)         NULL,       -- NULL = platform-wide default
    HostEarningPct          DECIMAL(5,2)    NOT NULL,   -- e.g. 70.00 means host keeps 70%
    IsActive                BIT             NOT NULL DEFAULT 1,
    EffectiveFrom           DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    CreatedAt               DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    CreatedByUserId         INT             NOT NULL,

    CONSTRAINT PK_PlatformEarningRules PRIMARY KEY (PlatformEarningRuleId),
    CONSTRAINT FK_PlatformEarningRules_Sites FOREIGN KEY (SiteId) REFERENCES dbo.Sites (SiteId),
    CONSTRAINT FK_PlatformEarningRules_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users (UserId),
    CONSTRAINT CK_PlatformEarningRules_Pct CHECK (HostEarningPct BETWEEN 0 AND 100)
);
GO

CREATE INDEX IX_PlatformEarningRules_SiteCountry ON dbo.PlatformEarningRules (SiteId, CountryCode);
GO

-- ============================================================
-- SESSIONS
-- ============================================================
IF OBJECT_ID('dbo.Sessions', 'U') IS NULL
CREATE TABLE dbo.Sessions (
    SessionId               INT             NOT NULL IDENTITY(1,1),
    SiteId                  INT             NOT NULL,
    ViewerUserId            INT             NOT NULL,
    HostUserId              INT             NOT NULL,
    VideoRoomId             NVARCHAR(200)   NOT NULL,
    TokenRatePerMinute      INT             NOT NULL,   -- Snapshot from host profile at session start
    TokensSpent             INT             NOT NULL DEFAULT 0,
    Status                  TINYINT         NOT NULL DEFAULT 1, -- 1=Active, 2=Ended, 3=Abandoned
    StartedAt               DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    EndedAt                 DATETIME2       NULL,
    EndReason               TINYINT         NULL,       -- 1=UserEnded, 2=TokensDepleted, 3=HostEnded, 4=Timeout

    CONSTRAINT PK_Sessions PRIMARY KEY (SessionId),
    CONSTRAINT FK_Sessions_Sites FOREIGN KEY (SiteId) REFERENCES dbo.Sites (SiteId),
    CONSTRAINT FK_Sessions_Viewer FOREIGN KEY (ViewerUserId) REFERENCES dbo.Users (UserId),
    CONSTRAINT FK_Sessions_Host FOREIGN KEY (HostUserId) REFERENCES dbo.Users (UserId),
    CONSTRAINT CK_Sessions_DifferentUsers CHECK (ViewerUserId <> HostUserId)
);
GO

CREATE INDEX IX_Sessions_ViewerUserId  ON dbo.Sessions (ViewerUserId);
CREATE INDEX IX_Sessions_HostUserId    ON dbo.Sessions (HostUserId);
CREATE INDEX IX_Sessions_Status        ON dbo.Sessions (Status);
CREATE INDEX IX_Sessions_StartedAt     ON dbo.Sessions (StartedAt);
GO

-- ============================================================
-- HOST EARNINGS
-- ============================================================
IF OBJECT_ID('dbo.HostEarnings', 'U') IS NULL
CREATE TABLE dbo.HostEarnings (
    HostEarningId               INT             NOT NULL IDENTITY(1,1),
    HostUserId                  INT             NOT NULL,
    SessionId                   INT             NOT NULL,
    PlatformEarningRuleId       INT             NOT NULL,
    TokensEarned                INT             NOT NULL,
    EarningRulePctSnapshot      DECIMAL(5,2)    NOT NULL,   -- Audit: what % applied at the time
    IsPaid                      BIT             NOT NULL DEFAULT 0,
    PaidViaWithdrawalId         INT             NULL,       -- FK added after WithdrawalRequests is created
    CreatedAt                   DATETIME2       NOT NULL DEFAULT GETUTCDATE(),

    CONSTRAINT PK_HostEarnings PRIMARY KEY (HostEarningId),
    CONSTRAINT FK_HostEarnings_Host FOREIGN KEY (HostUserId) REFERENCES dbo.Users (UserId),
    CONSTRAINT FK_HostEarnings_Sessions FOREIGN KEY (SessionId) REFERENCES dbo.Sessions (SessionId),
    CONSTRAINT FK_HostEarnings_EarningRule FOREIGN KEY (PlatformEarningRuleId) REFERENCES dbo.PlatformEarningRules (PlatformEarningRuleId),
    CONSTRAINT UQ_HostEarnings_SessionId UNIQUE (SessionId)  -- One earning record per session
);
GO

CREATE INDEX IX_HostEarnings_HostUserId ON dbo.HostEarnings (HostUserId);
CREATE INDEX IX_HostEarnings_IsPaid     ON dbo.HostEarnings (IsPaid);
GO

-- ============================================================
-- HOST BANK ACCOUNTS
-- ============================================================
IF OBJECT_ID('dbo.HostBankAccounts', 'U') IS NULL
CREATE TABLE dbo.HostBankAccounts (
    HostBankAccountId   INT             NOT NULL IDENTITY(1,1),
    HostUserId          INT             NOT NULL,
    BankName            NVARCHAR(100)   NOT NULL,
    AccountHolder       NVARCHAR(200)   NOT NULL,
    AccountNumber       NVARCHAR(50)    NOT NULL,   -- Encrypt at rest in application layer
    BranchCode          NVARCHAR(20)    NOT NULL,
    IsDefault           BIT             NOT NULL DEFAULT 0,
    IsVerified          BIT             NOT NULL DEFAULT 0,
    CreatedAt           DATETIME2       NOT NULL DEFAULT GETUTCDATE(),

    CONSTRAINT PK_HostBankAccounts PRIMARY KEY (HostBankAccountId),
    CONSTRAINT FK_HostBankAccounts_Users FOREIGN KEY (HostUserId) REFERENCES dbo.Users (UserId)
);
GO

CREATE INDEX IX_HostBankAccounts_HostUserId ON dbo.HostBankAccounts (HostUserId);
GO

-- ============================================================
-- WITHDRAWAL REQUESTS
-- ============================================================
IF OBJECT_ID('dbo.WithdrawalRequests', 'U') IS NULL
CREATE TABLE dbo.WithdrawalRequests (
    WithdrawalRequestId     INT             NOT NULL IDENTITY(1,1),
    HostUserId              INT             NOT NULL,
    HostBankAccountId       INT             NOT NULL,
    AmountZAR               DECIMAL(10,2)   NOT NULL,
    Status                  TINYINT         NOT NULL DEFAULT 1, -- 1=Pending, 2=Approved, 3=Paid, 4=Rejected
    ReviewedByUserId        INT             NULL,
    ReviewedAt              DATETIME2       NULL,
    PaidAt                  DATETIME2       NULL,
    Notes                   NVARCHAR(500)   NULL,
    CreatedAt               DATETIME2       NOT NULL DEFAULT GETUTCDATE(),

    CONSTRAINT PK_WithdrawalRequests PRIMARY KEY (WithdrawalRequestId),
    CONSTRAINT FK_WithdrawalRequests_Host FOREIGN KEY (HostUserId) REFERENCES dbo.Users (UserId),
    CONSTRAINT FK_WithdrawalRequests_BankAccount FOREIGN KEY (HostBankAccountId) REFERENCES dbo.HostBankAccounts (HostBankAccountId),
    CONSTRAINT FK_WithdrawalRequests_ReviewedBy FOREIGN KEY (ReviewedByUserId) REFERENCES dbo.Users (UserId),
    CONSTRAINT CK_WithdrawalRequests_Amount CHECK (AmountZAR > 0)
);
GO

CREATE INDEX IX_WithdrawalRequests_HostUserId ON dbo.WithdrawalRequests (HostUserId);
CREATE INDEX IX_WithdrawalRequests_Status     ON dbo.WithdrawalRequests (Status);
GO

-- ============================================================
-- BACK-FILL: HostEarnings.PaidViaWithdrawalId FK
-- (Added after WithdrawalRequests to avoid circular dependency)
-- ============================================================
ALTER TABLE dbo.HostEarnings
    ADD CONSTRAINT FK_HostEarnings_Withdrawal
    FOREIGN KEY (PaidViaWithdrawalId) REFERENCES dbo.WithdrawalRequests (WithdrawalRequestId);
GO

-- ============================================================
-- SEED: Default site
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM dbo.Sites WHERE SiteId = 1)
BEGIN
    SET IDENTITY_INSERT dbo.Sites ON;
    INSERT INTO dbo.Sites (SiteId, Name, IsActive, CreatedAt)
    VALUES (1, 'Connect', 1, GETUTCDATE());
    SET IDENTITY_INSERT dbo.Sites OFF;
END
GO

-- ============================================================
-- SEED: Default token packages (ZAR pricing)
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM dbo.TokenPackages WHERE SiteId = 1)
BEGIN
    INSERT INTO dbo.TokenPackages (SiteId, Name, TokenAmount, PriceZAR, IsActive)
    VALUES
        (1, 'Starter',   100,  49.99, 1),
        (1, 'Popular',   300, 129.99, 1),
        (1, 'Value',     750, 299.99, 1),
        (1, 'Premium',  1500, 549.99, 1);
END
GO

-- ============================================================
-- SEED: Default platform earning rule (70% to host)
-- Requires an admin user — insert manually after first admin is created
-- ============================================================
-- INSERT INTO dbo.PlatformEarningRules (SiteId, CountryCode, HostEarningPct, IsActive, EffectiveFrom, CreatedByUserId)
-- VALUES (1, NULL, 70.00, 1, GETUTCDATE(), <AdminUserId>);
-- GO

PRINT 'Schema created successfully.';

-- ============================================================
-- SESSION RECORDINGS
-- ============================================================
IF OBJECT_ID('dbo.SessionRecordings', 'U') IS NULL
CREATE TABLE dbo.SessionRecordings (
    SessionRecordingId  INT             NOT NULL IDENTITY(1,1),
    SessionId           INT             NOT NULL,
    VideoRoomId         NVARCHAR(200)   NOT NULL,
    RecordingId         NVARCHAR(200)   NULL,       -- Daily.co recording ID
    RecordingUrl        NVARCHAR(1000)  NULL,       -- Accessible URL (from R2 or Daily.co)
    Status              TINYINT         NOT NULL DEFAULT 1, -- 1=Pending, 2=Available, 3=Failed, 4=Deleted
    DurationSeconds     INT             NULL,
    FileSizeBytes       BIGINT          NULL,
    CreatedAt           DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    ExpiresAt           DATETIME2       NULL,       -- Auto-delete after retention period
    CONSTRAINT PK_SessionRecordings PRIMARY KEY (SessionRecordingId),
    CONSTRAINT FK_SessionRecordings_Sessions FOREIGN KEY (SessionId) REFERENCES dbo.Sessions (SessionId)
);
GO

CREATE INDEX IX_SessionRecordings_SessionId ON dbo.SessionRecordings (SessionId);
CREATE INDEX IX_SessionRecordings_ExpiresAt ON dbo.SessionRecordings (ExpiresAt);
GO
