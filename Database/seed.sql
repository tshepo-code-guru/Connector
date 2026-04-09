-- ============================================================
-- Connect Platform — Seed / Dummy Data for Development
-- Run AFTER schema.sql in SSMS.
-- Safe to re-run: all inserts are guarded by IF NOT EXISTS.
-- ============================================================

USE ConnectDb;
GO

-- Temp table to carry IDs across GO batches
IF OBJECT_ID('tempdb..#S') IS NOT NULL DROP TABLE #S;
CREATE TABLE #S (K NVARCHAR(60) PRIMARY KEY, V INT NOT NULL);
GO

-- ============================================================
-- USERS
-- OAuthProvider: 1=Google   Role: 1=Viewer 2=Host 3=Admin
-- Gender:        1=Male     2=Female
-- ============================================================

-- Admin
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE OAuthSubject = 'seed-admin-001')
    INSERT INTO dbo.Users (SiteId, OAuthProvider, OAuthSubject, Email, DisplayName, Role, Gender, DateOfBirth, AgeVerifiedSelf, CountryCode, IsActive, CreatedAt, LastLoginAt)
    VALUES (1, 1, 'seed-admin-001', 'admin@connect.dev', 'Tshepo (Admin)', 3, 1, '1990-05-15', 1, 'ZA', 1, '2026-01-01 08:00:00', '2026-04-09 09:00:00');
IF NOT EXISTS (SELECT 1 FROM #S WHERE K = 'admin')
    INSERT INTO #S SELECT 'admin', UserId FROM dbo.Users WHERE OAuthSubject = 'seed-admin-001';

-- Hosts
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE OAuthSubject = 'seed-host-001')
    INSERT INTO dbo.Users (SiteId, OAuthProvider, OAuthSubject, Email, DisplayName, Role, Gender, DateOfBirth, AgeVerifiedSelf, CountryCode, IsActive, CreatedAt, LastLoginAt)
    VALUES (1, 1, 'seed-host-001', 'ama@connect.dev', 'Amahle', 2, 2, '1998-03-22', 1, 'ZA', 1, '2026-01-05 10:00:00', '2026-04-08 18:30:00');
IF NOT EXISTS (SELECT 1 FROM #S WHERE K = 'host1')
    INSERT INTO #S SELECT 'host1', UserId FROM dbo.Users WHERE OAuthSubject = 'seed-host-001';

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE OAuthSubject = 'seed-host-002')
    INSERT INTO dbo.Users (SiteId, OAuthProvider, OAuthSubject, Email, DisplayName, Role, Gender, DateOfBirth, AgeVerifiedSelf, CountryCode, IsActive, CreatedAt, LastLoginAt)
    VALUES (1, 1, 'seed-host-002', 'lesedi@connect.dev', 'Lesedi', 2, 2, '2000-07-10', 1, 'ZA', 1, '2026-01-06 11:00:00', '2026-04-08 20:15:00');
IF NOT EXISTS (SELECT 1 FROM #S WHERE K = 'host2')
    INSERT INTO #S SELECT 'host2', UserId FROM dbo.Users WHERE OAuthSubject = 'seed-host-002';

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE OAuthSubject = 'seed-host-003')
    INSERT INTO dbo.Users (SiteId, OAuthProvider, OAuthSubject, Email, DisplayName, Role, Gender, DateOfBirth, AgeVerifiedSelf, CountryCode, IsActive, CreatedAt, LastLoginAt)
    VALUES (1, 1, 'seed-host-003', 'nomsa@connect.dev', 'Nomsa', 2, 2, '1997-11-30', 1, 'ZA', 1, '2026-01-07 09:30:00', '2026-04-09 07:45:00');
IF NOT EXISTS (SELECT 1 FROM #S WHERE K = 'host3')
    INSERT INTO #S SELECT 'host3', UserId FROM dbo.Users WHERE OAuthSubject = 'seed-host-003';

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE OAuthSubject = 'seed-host-004')
    INSERT INTO dbo.Users (SiteId, OAuthProvider, OAuthSubject, Email, DisplayName, Role, Gender, DateOfBirth, AgeVerifiedSelf, CountryCode, IsActive, CreatedAt, LastLoginAt)
    VALUES (1, 1, 'seed-host-004', 'zanele@connect.dev', 'Zanele', 2, 2, '1999-01-18', 1, 'ZA', 1, '2026-01-08 14:00:00', '2026-04-07 22:10:00');
IF NOT EXISTS (SELECT 1 FROM #S WHERE K = 'host4')
    INSERT INTO #S SELECT 'host4', UserId FROM dbo.Users WHERE OAuthSubject = 'seed-host-004';

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE OAuthSubject = 'seed-host-005')
    INSERT INTO dbo.Users (SiteId, OAuthProvider, OAuthSubject, Email, DisplayName, Role, Gender, DateOfBirth, AgeVerifiedSelf, CountryCode, IsActive, CreatedAt, LastLoginAt)
    VALUES (1, 1, 'seed-host-005', 'thandi@connect.dev', 'Thandi', 2, 2, '2001-09-05', 1, 'ZA', 1, '2026-01-10 16:00:00', '2026-04-08 15:00:00');
IF NOT EXISTS (SELECT 1 FROM #S WHERE K = 'host5')
    INSERT INTO #S SELECT 'host5', UserId FROM dbo.Users WHERE OAuthSubject = 'seed-host-005';

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE OAuthSubject = 'seed-host-006')
    INSERT INTO dbo.Users (SiteId, OAuthProvider, OAuthSubject, Email, DisplayName, Role, Gender, DateOfBirth, AgeVerifiedSelf, CountryCode, IsActive, CreatedAt, LastLoginAt)
    VALUES (1, 1, 'seed-host-006', 'nandi@connect.dev', 'Nandi', 2, 2, '1996-12-25', 1, 'ZA', 1, '2026-01-12 10:00:00', '2026-04-09 08:00:00');
IF NOT EXISTS (SELECT 1 FROM #S WHERE K = 'host6')
    INSERT INTO #S SELECT 'host6', UserId FROM dbo.Users WHERE OAuthSubject = 'seed-host-006';

-- Viewers
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE OAuthSubject = 'seed-viewer-001')
    INSERT INTO dbo.Users (SiteId, OAuthProvider, OAuthSubject, Email, DisplayName, Role, Gender, DateOfBirth, AgeVerifiedSelf, CountryCode, IsActive, CreatedAt, LastLoginAt)
    VALUES (1, 1, 'seed-viewer-001', 'viewer1@connect.dev', 'Sipho', 1, 1, '1993-06-20', 1, 'ZA', 1, '2026-02-01 10:00:00', '2026-04-09 08:30:00');
IF NOT EXISTS (SELECT 1 FROM #S WHERE K = 'viewer1')
    INSERT INTO #S SELECT 'viewer1', UserId FROM dbo.Users WHERE OAuthSubject = 'seed-viewer-001';

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE OAuthSubject = 'seed-viewer-002')
    INSERT INTO dbo.Users (SiteId, OAuthProvider, OAuthSubject, Email, DisplayName, Role, Gender, DateOfBirth, AgeVerifiedSelf, CountryCode, IsActive, CreatedAt, LastLoginAt)
    VALUES (1, 1, 'seed-viewer-002', 'viewer2@connect.dev', 'Lebo', 1, 1, '1988-04-12', 1, 'ZA', 1, '2026-02-05 11:00:00', '2026-04-08 20:00:00');
IF NOT EXISTS (SELECT 1 FROM #S WHERE K = 'viewer2')
    INSERT INTO #S SELECT 'viewer2', UserId FROM dbo.Users WHERE OAuthSubject = 'seed-viewer-002';

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE OAuthSubject = 'seed-viewer-003')
    INSERT INTO dbo.Users (SiteId, OAuthProvider, OAuthSubject, Email, DisplayName, Role, Gender, DateOfBirth, AgeVerifiedSelf, CountryCode, IsActive, CreatedAt, LastLoginAt)
    VALUES (1, 1, 'seed-viewer-003', 'viewer3@connect.dev', 'James', 1, 1, '1995-08-30', 1, 'GB', 1, '2026-02-10 09:00:00', '2026-04-07 19:00:00');
IF NOT EXISTS (SELECT 1 FROM #S WHERE K = 'viewer3')
    INSERT INTO #S SELECT 'viewer3', UserId FROM dbo.Users WHERE OAuthSubject = 'seed-viewer-003';

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE OAuthSubject = 'seed-viewer-004')
    INSERT INTO dbo.Users (SiteId, OAuthProvider, OAuthSubject, Email, DisplayName, Role, Gender, DateOfBirth, AgeVerifiedSelf, CountryCode, IsActive, CreatedAt, LastLoginAt)
    VALUES (1, 1, 'seed-viewer-004', 'viewer4@connect.dev', 'Marcus', 1, 1, '1991-02-14', 1, 'US', 1, '2026-02-15 12:00:00', '2026-04-06 22:00:00');
IF NOT EXISTS (SELECT 1 FROM #S WHERE K = 'viewer4')
    INSERT INTO #S SELECT 'viewer4', UserId FROM dbo.Users WHERE OAuthSubject = 'seed-viewer-004';

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE OAuthSubject = 'seed-viewer-005')
    INSERT INTO dbo.Users (SiteId, OAuthProvider, OAuthSubject, Email, DisplayName, Role, Gender, DateOfBirth, AgeVerifiedSelf, CountryCode, IsActive, CreatedAt, LastLoginAt)
    VALUES (1, 1, 'seed-viewer-005', 'viewer5@connect.dev', 'Kofi', 1, 1, '1994-11-03', 1, 'GH', 1, '2026-02-20 08:00:00', '2026-04-05 17:00:00');
IF NOT EXISTS (SELECT 1 FROM #S WHERE K = 'viewer5')
    INSERT INTO #S SELECT 'viewer5', UserId FROM dbo.Users WHERE OAuthSubject = 'seed-viewer-005';
GO

-- ============================================================
-- PLATFORM EARNING RULES  (admin must exist first)
-- Column: HostEarningPct  (not HostSharePct)
-- ============================================================
DECLARE @AdminId INT = (SELECT V FROM #S WHERE K = 'admin');

IF NOT EXISTS (SELECT 1 FROM dbo.PlatformEarningRules WHERE CountryCode IS NULL AND SiteId = 1)
    INSERT INTO dbo.PlatformEarningRules (SiteId, CountryCode, HostEarningPct, IsActive, EffectiveFrom, CreatedAt, CreatedByUserId)
    VALUES (1, NULL, 60.00, 1, '2026-01-01', GETUTCDATE(), @AdminId);
IF NOT EXISTS (SELECT 1 FROM #S WHERE K = 'rule_global')
    INSERT INTO #S SELECT 'rule_global', PlatformEarningRuleId
    FROM dbo.PlatformEarningRules WHERE CountryCode IS NULL AND SiteId = 1;

IF NOT EXISTS (SELECT 1 FROM dbo.PlatformEarningRules WHERE CountryCode = 'ZA' AND SiteId = 1)
    INSERT INTO dbo.PlatformEarningRules (SiteId, CountryCode, HostEarningPct, IsActive, EffectiveFrom, CreatedAt, CreatedByUserId)
    VALUES (1, 'ZA', 65.00, 1, '2026-01-01', GETUTCDATE(), @AdminId);
IF NOT EXISTS (SELECT 1 FROM #S WHERE K = 'rule_za')
    INSERT INTO #S SELECT 'rule_za', PlatformEarningRuleId
    FROM dbo.PlatformEarningRules WHERE CountryCode = 'ZA' AND SiteId = 1;
GO

-- ============================================================
-- USER PROFILES
-- ============================================================
DECLARE @AdminId  INT = (SELECT V FROM #S WHERE K = 'admin');
DECLARE @Host1Id  INT = (SELECT V FROM #S WHERE K = 'host1');
DECLARE @Host2Id  INT = (SELECT V FROM #S WHERE K = 'host2');
DECLARE @Host3Id  INT = (SELECT V FROM #S WHERE K = 'host3');
DECLARE @Host4Id  INT = (SELECT V FROM #S WHERE K = 'host4');
DECLARE @Host5Id  INT = (SELECT V FROM #S WHERE K = 'host5');
DECLARE @Host6Id  INT = (SELECT V FROM #S WHERE K = 'host6');
DECLARE @V1Id     INT = (SELECT V FROM #S WHERE K = 'viewer1');
DECLARE @V2Id     INT = (SELECT V FROM #S WHERE K = 'viewer2');
DECLARE @V3Id     INT = (SELECT V FROM #S WHERE K = 'viewer3');
DECLARE @V4Id     INT = (SELECT V FROM #S WHERE K = 'viewer4');
DECLARE @V5Id     INT = (SELECT V FROM #S WHERE K = 'viewer5');

IF NOT EXISTS (SELECT 1 FROM dbo.UserProfiles WHERE UserId = @AdminId)
    INSERT INTO dbo.UserProfiles (UserId, Bio, IsHostApproved, TokenRatePerMinute, UpdatedAt)
    VALUES (@AdminId, 'Platform administrator.', 0, 0, GETUTCDATE());

IF NOT EXISTS (SELECT 1 FROM dbo.UserProfiles WHERE UserId = @Host1Id)
    INSERT INTO dbo.UserProfiles (UserId, Bio, IsHostApproved, HostApprovedAt, HostApprovedByUserId, TokenRatePerMinute, UpdatedAt)
    VALUES (@Host1Id, 'Hey! I''m Amahle 🌟 Love deep convos, music, and good vibes. Let''s chat!', 1, '2026-01-06 12:00:00', @AdminId, 12, GETUTCDATE());

IF NOT EXISTS (SELECT 1 FROM dbo.UserProfiles WHERE UserId = @Host2Id)
    INSERT INTO dbo.UserProfiles (UserId, Bio, IsHostApproved, HostApprovedAt, HostApprovedByUserId, TokenRatePerMinute, UpdatedAt)
    VALUES (@Host2Id, 'Lesedi here 💃 Dancer, foodie, and lover of sunsets. Come say hi!', 1, '2026-01-07 10:00:00', @AdminId, 10, GETUTCDATE());

IF NOT EXISTS (SELECT 1 FROM dbo.UserProfiles WHERE UserId = @Host3Id)
    INSERT INTO dbo.UserProfiles (UserId, Bio, IsHostApproved, HostApprovedAt, HostApprovedByUserId, TokenRatePerMinute, UpdatedAt)
    VALUES (@Host3Id, 'Nomsa 🎨 Artist & dreamer. Let''s talk about life, art, and everything in between.', 1, '2026-01-08 11:00:00', @AdminId, 15, GETUTCDATE());

IF NOT EXISTS (SELECT 1 FROM dbo.UserProfiles WHERE UserId = @Host4Id)
    INSERT INTO dbo.UserProfiles (UserId, Bio, IsHostApproved, HostApprovedAt, HostApprovedByUserId, TokenRatePerMinute, UpdatedAt)
    VALUES (@Host4Id, 'Zanele here! ✨ Finance by day, fun by night. Love debates and chill vibes.', 1, '2026-01-09 09:00:00', @AdminId, 20, GETUTCDATE());

IF NOT EXISTS (SELECT 1 FROM dbo.UserProfiles WHERE UserId = @Host5Id)
    INSERT INTO dbo.UserProfiles (UserId, Bio, IsHostApproved, HostApprovedAt, HostApprovedByUserId, TokenRatePerMinute, UpdatedAt)
    VALUES (@Host5Id, 'Thandi 🌸 Yoga teacher & vegan chef. Let''s breathe and be present together.', 1, '2026-01-11 14:00:00', @AdminId, 8, GETUTCDATE());

IF NOT EXISTS (SELECT 1 FROM dbo.UserProfiles WHERE UserId = @Host6Id)
    INSERT INTO dbo.UserProfiles (UserId, Bio, IsHostApproved, HostApprovedAt, HostApprovedByUserId, TokenRatePerMinute, UpdatedAt)
    VALUES (@Host6Id, 'Nandi 🎤 Singer-songwriter. I''ll probably serenade you. Fair warning 😄', 1, '2026-01-13 10:00:00', @AdminId, 18, GETUTCDATE());

IF NOT EXISTS (SELECT 1 FROM dbo.UserProfiles WHERE UserId = @V1Id)
    INSERT INTO dbo.UserProfiles (UserId, Bio, IsHostApproved, TokenRatePerMinute, UpdatedAt) VALUES (@V1Id, NULL, 0, 0, GETUTCDATE());
IF NOT EXISTS (SELECT 1 FROM dbo.UserProfiles WHERE UserId = @V2Id)
    INSERT INTO dbo.UserProfiles (UserId, Bio, IsHostApproved, TokenRatePerMinute, UpdatedAt) VALUES (@V2Id, NULL, 0, 0, GETUTCDATE());
IF NOT EXISTS (SELECT 1 FROM dbo.UserProfiles WHERE UserId = @V3Id)
    INSERT INTO dbo.UserProfiles (UserId, Bio, IsHostApproved, TokenRatePerMinute, UpdatedAt) VALUES (@V3Id, NULL, 0, 0, GETUTCDATE());
IF NOT EXISTS (SELECT 1 FROM dbo.UserProfiles WHERE UserId = @V4Id)
    INSERT INTO dbo.UserProfiles (UserId, Bio, IsHostApproved, TokenRatePerMinute, UpdatedAt) VALUES (@V4Id, NULL, 0, 0, GETUTCDATE());
IF NOT EXISTS (SELECT 1 FROM dbo.UserProfiles WHERE UserId = @V5Id)
    INSERT INTO dbo.UserProfiles (UserId, Bio, IsHostApproved, TokenRatePerMinute, UpdatedAt) VALUES (@V5Id, NULL, 0, 0, GETUTCDATE());
GO

-- ============================================================
-- USER PHOTOS  (all pre-approved; picsum.photos placeholders)
-- ============================================================
DECLARE @Host1Id INT = (SELECT V FROM #S WHERE K = 'host1');
DECLARE @Host2Id INT = (SELECT V FROM #S WHERE K = 'host2');
DECLARE @Host3Id INT = (SELECT V FROM #S WHERE K = 'host3');
DECLARE @Host4Id INT = (SELECT V FROM #S WHERE K = 'host4');
DECLARE @Host5Id INT = (SELECT V FROM #S WHERE K = 'host5');
DECLARE @Host6Id INT = (SELECT V FROM #S WHERE K = 'host6');

IF NOT EXISTS (SELECT 1 FROM dbo.UserPhotos WHERE UserId = @Host1Id)
    INSERT INTO dbo.UserPhotos (UserId, ImageUrl, SortOrder, IsProfilePhoto, IsApproved, ApprovedAt, UploadedAt) VALUES
    (@Host1Id, 'https://picsum.photos/seed/ama1/400/500', 1, 1, 1, '2026-01-06 13:00:00', '2026-01-06 12:30:00'),
    (@Host1Id, 'https://picsum.photos/seed/ama2/400/500', 2, 0, 1, '2026-01-06 13:00:00', '2026-01-06 12:30:00');

IF NOT EXISTS (SELECT 1 FROM dbo.UserPhotos WHERE UserId = @Host2Id)
    INSERT INTO dbo.UserPhotos (UserId, ImageUrl, SortOrder, IsProfilePhoto, IsApproved, ApprovedAt, UploadedAt) VALUES
    (@Host2Id, 'https://picsum.photos/seed/les1/400/500', 1, 1, 1, '2026-01-07 11:00:00', '2026-01-07 10:30:00'),
    (@Host2Id, 'https://picsum.photos/seed/les2/400/500', 2, 0, 1, '2026-01-07 11:00:00', '2026-01-07 10:30:00'),
    (@Host2Id, 'https://picsum.photos/seed/les3/400/500', 3, 0, 1, '2026-01-07 11:00:00', '2026-01-07 10:30:00');

IF NOT EXISTS (SELECT 1 FROM dbo.UserPhotos WHERE UserId = @Host3Id)
    INSERT INTO dbo.UserPhotos (UserId, ImageUrl, SortOrder, IsProfilePhoto, IsApproved, ApprovedAt, UploadedAt) VALUES
    (@Host3Id, 'https://picsum.photos/seed/nom1/400/500', 1, 1, 1, '2026-01-08 12:00:00', '2026-01-08 11:30:00');

IF NOT EXISTS (SELECT 1 FROM dbo.UserPhotos WHERE UserId = @Host4Id)
    INSERT INTO dbo.UserPhotos (UserId, ImageUrl, SortOrder, IsProfilePhoto, IsApproved, ApprovedAt, UploadedAt) VALUES
    (@Host4Id, 'https://picsum.photos/seed/zan1/400/500', 1, 1, 1, '2026-01-09 10:00:00', '2026-01-09 09:30:00'),
    (@Host4Id, 'https://picsum.photos/seed/zan2/400/500', 2, 0, 1, '2026-01-09 10:00:00', '2026-01-09 09:30:00');

IF NOT EXISTS (SELECT 1 FROM dbo.UserPhotos WHERE UserId = @Host5Id)
    INSERT INTO dbo.UserPhotos (UserId, ImageUrl, SortOrder, IsProfilePhoto, IsApproved, ApprovedAt, UploadedAt) VALUES
    (@Host5Id, 'https://picsum.photos/seed/than1/400/500', 1, 1, 1, '2026-01-11 15:00:00', '2026-01-11 14:30:00'),
    (@Host5Id, 'https://picsum.photos/seed/than2/400/500', 2, 0, 1, '2026-01-11 15:00:00', '2026-01-11 14:30:00');

IF NOT EXISTS (SELECT 1 FROM dbo.UserPhotos WHERE UserId = @Host6Id)
    INSERT INTO dbo.UserPhotos (UserId, ImageUrl, SortOrder, IsProfilePhoto, IsApproved, ApprovedAt, UploadedAt) VALUES
    (@Host6Id, 'https://picsum.photos/seed/nan1/400/500', 1, 1, 1, '2026-01-13 11:00:00', '2026-01-13 10:30:00'),
    (@Host6Id, 'https://picsum.photos/seed/nan2/400/500', 2, 0, 1, '2026-01-13 11:00:00', '2026-01-13 10:30:00'),
    (@Host6Id, 'https://picsum.photos/seed/nan3/400/500', 3, 0, 1, '2026-01-13 11:00:00', '2026-01-13 10:30:00');
GO

-- ============================================================
-- TOKEN WALLETS
-- ============================================================
DECLARE @AdminId INT = (SELECT V FROM #S WHERE K = 'admin');
DECLARE @Host1Id INT = (SELECT V FROM #S WHERE K = 'host1');
DECLARE @Host2Id INT = (SELECT V FROM #S WHERE K = 'host2');
DECLARE @Host3Id INT = (SELECT V FROM #S WHERE K = 'host3');
DECLARE @Host4Id INT = (SELECT V FROM #S WHERE K = 'host4');
DECLARE @Host5Id INT = (SELECT V FROM #S WHERE K = 'host5');
DECLARE @Host6Id INT = (SELECT V FROM #S WHERE K = 'host6');
DECLARE @V1Id    INT = (SELECT V FROM #S WHERE K = 'viewer1');
DECLARE @V2Id    INT = (SELECT V FROM #S WHERE K = 'viewer2');
DECLARE @V3Id    INT = (SELECT V FROM #S WHERE K = 'viewer3');
DECLARE @V4Id    INT = (SELECT V FROM #S WHERE K = 'viewer4');
DECLARE @V5Id    INT = (SELECT V FROM #S WHERE K = 'viewer5');

IF NOT EXISTS (SELECT 1 FROM dbo.TokenWallets WHERE UserId = @AdminId)  INSERT INTO dbo.TokenWallets (UserId, Balance, UpdatedAt) VALUES (@AdminId, 0, GETUTCDATE());
IF NOT EXISTS (SELECT 1 FROM dbo.TokenWallets WHERE UserId = @Host1Id)  INSERT INTO dbo.TokenWallets (UserId, Balance, UpdatedAt) VALUES (@Host1Id, 0, GETUTCDATE());
IF NOT EXISTS (SELECT 1 FROM dbo.TokenWallets WHERE UserId = @Host2Id)  INSERT INTO dbo.TokenWallets (UserId, Balance, UpdatedAt) VALUES (@Host2Id, 0, GETUTCDATE());
IF NOT EXISTS (SELECT 1 FROM dbo.TokenWallets WHERE UserId = @Host3Id)  INSERT INTO dbo.TokenWallets (UserId, Balance, UpdatedAt) VALUES (@Host3Id, 0, GETUTCDATE());
IF NOT EXISTS (SELECT 1 FROM dbo.TokenWallets WHERE UserId = @Host4Id)  INSERT INTO dbo.TokenWallets (UserId, Balance, UpdatedAt) VALUES (@Host4Id, 0, GETUTCDATE());
IF NOT EXISTS (SELECT 1 FROM dbo.TokenWallets WHERE UserId = @Host5Id)  INSERT INTO dbo.TokenWallets (UserId, Balance, UpdatedAt) VALUES (@Host5Id, 0, GETUTCDATE());
IF NOT EXISTS (SELECT 1 FROM dbo.TokenWallets WHERE UserId = @Host6Id)  INSERT INTO dbo.TokenWallets (UserId, Balance, UpdatedAt) VALUES (@Host6Id, 0, GETUTCDATE());
-- Viewers get generous balances for testing
IF NOT EXISTS (SELECT 1 FROM dbo.TokenWallets WHERE UserId = @V1Id)     INSERT INTO dbo.TokenWallets (UserId, Balance, UpdatedAt) VALUES (@V1Id,  2000, GETUTCDATE());
IF NOT EXISTS (SELECT 1 FROM dbo.TokenWallets WHERE UserId = @V2Id)     INSERT INTO dbo.TokenWallets (UserId, Balance, UpdatedAt) VALUES (@V2Id,  1500, GETUTCDATE());
IF NOT EXISTS (SELECT 1 FROM dbo.TokenWallets WHERE UserId = @V3Id)     INSERT INTO dbo.TokenWallets (UserId, Balance, UpdatedAt) VALUES (@V3Id,   500, GETUTCDATE());
IF NOT EXISTS (SELECT 1 FROM dbo.TokenWallets WHERE UserId = @V4Id)     INSERT INTO dbo.TokenWallets (UserId, Balance, UpdatedAt) VALUES (@V4Id,   750, GETUTCDATE());
IF NOT EXISTS (SELECT 1 FROM dbo.TokenWallets WHERE UserId = @V5Id)     INSERT INTO dbo.TokenWallets (UserId, Balance, UpdatedAt) VALUES (@V5Id,   300, GETUTCDATE());
GO

-- ============================================================
-- HOST BANK ACCOUNTS
-- Columns: HostUserId, BankName, AccountHolder, AccountNumber,
--          BranchCode, IsDefault, IsVerified, CreatedAt
-- (No AccountType column — it doesn't exist on the entity)
-- ============================================================
DECLARE @Host1Id INT = (SELECT V FROM #S WHERE K = 'host1');
DECLARE @Host3Id INT = (SELECT V FROM #S WHERE K = 'host3');
DECLARE @Host4Id INT = (SELECT V FROM #S WHERE K = 'host4');

IF NOT EXISTS (SELECT 1 FROM dbo.HostBankAccounts WHERE HostUserId = @Host1Id)
    INSERT INTO dbo.HostBankAccounts (HostUserId, BankName, AccountHolder, AccountNumber, BranchCode, IsDefault, IsVerified, CreatedAt)
    VALUES (@Host1Id, 'FNB', 'Amahle Dlamini', '62012345678', '250655', 1, 1, '2026-01-10 10:00:00');
IF NOT EXISTS (SELECT 1 FROM #S WHERE K = 'bank1')
    INSERT INTO #S SELECT 'bank1', HostBankAccountId FROM dbo.HostBankAccounts WHERE HostUserId = @Host1Id;

IF NOT EXISTS (SELECT 1 FROM dbo.HostBankAccounts WHERE HostUserId = @Host3Id)
    INSERT INTO dbo.HostBankAccounts (HostUserId, BankName, AccountHolder, AccountNumber, BranchCode, IsDefault, IsVerified, CreatedAt)
    VALUES (@Host3Id, 'Standard Bank', 'Nomsa Khumalo', '00123456789', '051001', 1, 1, '2026-01-15 10:00:00');

IF NOT EXISTS (SELECT 1 FROM dbo.HostBankAccounts WHERE HostUserId = @Host4Id)
    INSERT INTO dbo.HostBankAccounts (HostUserId, BankName, AccountHolder, AccountNumber, BranchCode, IsDefault, IsVerified, CreatedAt)
    VALUES (@Host4Id, 'Absa', 'Zanele Mokoena', '4072345678', '632005', 1, 1, '2026-01-20 10:00:00');
GO

-- ============================================================
-- SESSIONS  (SiteId = 1, Status: 3=Completed)
-- EndReason: 1=ViewerEnded 2=BalanceDepleted
-- ============================================================
DECLARE @H1 INT = (SELECT V FROM #S WHERE K = 'host1');
DECLARE @H2 INT = (SELECT V FROM #S WHERE K = 'host2');
DECLARE @H3 INT = (SELECT V FROM #S WHERE K = 'host3');
DECLARE @H4 INT = (SELECT V FROM #S WHERE K = 'host4');
DECLARE @H5 INT = (SELECT V FROM #S WHERE K = 'host5');
DECLARE @H6 INT = (SELECT V FROM #S WHERE K = 'host6');
DECLARE @V1 INT = (SELECT V FROM #S WHERE K = 'viewer1');
DECLARE @V2 INT = (SELECT V FROM #S WHERE K = 'viewer2');
DECLARE @V3 INT = (SELECT V FROM #S WHERE K = 'viewer3');
DECLARE @V4 INT = (SELECT V FROM #S WHERE K = 'viewer4');
DECLARE @V5 INT = (SELECT V FROM #S WHERE K = 'viewer5');

IF NOT EXISTS (SELECT 1 FROM dbo.Sessions WHERE VideoRoomId = 'connect-seed-001')
INSERT INTO dbo.Sessions (SiteId, ViewerUserId, HostUserId, VideoRoomId, TokenRatePerMinute, TokensSpent, Status, EndReason, StartedAt, EndedAt)
VALUES
-- 14-11 days ago
(1, @V1, @H1, 'connect-seed-001', 12,  96,  3, 1, DATEADD(day,-14,GETUTCDATE()), DATEADD(day,-14,DATEADD(minute, 8,GETUTCDATE()))),
(1, @V2, @H2, 'connect-seed-002', 10,  50,  3, 1, DATEADD(day,-13,GETUTCDATE()), DATEADD(day,-13,DATEADD(minute, 5,GETUTCDATE()))),
(1, @V3, @H3, 'connect-seed-003', 15, 150,  3, 2, DATEADD(day,-12,GETUTCDATE()), DATEADD(day,-12,DATEADD(minute,10,GETUTCDATE()))),
(1, @V1, @H4, 'connect-seed-004', 20,  60,  3, 1, DATEADD(day,-12,GETUTCDATE()), DATEADD(day,-12,DATEADD(minute, 3,GETUTCDATE()))),
(1, @V4, @H1, 'connect-seed-005', 12, 120,  3, 2, DATEADD(day,-11,GETUTCDATE()), DATEADD(day,-11,DATEADD(minute,10,GETUTCDATE()))),
(1, @V2, @H5, 'connect-seed-006',  8,  40,  3, 1, DATEADD(day,-10,GETUTCDATE()), DATEADD(day,-10,DATEADD(minute, 5,GETUTCDATE()))),
(1, @V5, @H6, 'connect-seed-007', 18,  90,  3, 1, DATEADD(day,-10,GETUTCDATE()), DATEADD(day,-10,DATEADD(minute, 5,GETUTCDATE()))),
-- 9-6 days ago
(1, @V1, @H2, 'connect-seed-008', 10,  70,  3, 1, DATEADD(day, -9,GETUTCDATE()), DATEADD(day, -9,DATEADD(minute, 7,GETUTCDATE()))),
(1, @V3, @H1, 'connect-seed-009', 12,  84,  3, 1, DATEADD(day, -8,GETUTCDATE()), DATEADD(day, -8,DATEADD(minute, 7,GETUTCDATE()))),
(1, @V4, @H4, 'connect-seed-010', 20, 200,  3, 2, DATEADD(day, -8,GETUTCDATE()), DATEADD(day, -8,DATEADD(minute,10,GETUTCDATE()))),
(1, @V2, @H3, 'connect-seed-011', 15,  75,  3, 1, DATEADD(day, -7,GETUTCDATE()), DATEADD(day, -7,DATEADD(minute, 5,GETUTCDATE()))),
(1, @V5, @H5, 'connect-seed-012',  8,  24,  3, 1, DATEADD(day, -7,GETUTCDATE()), DATEADD(day, -7,DATEADD(minute, 3,GETUTCDATE()))),
(1, @V1, @H6, 'connect-seed-013', 18, 180,  3, 2, DATEADD(day, -6,GETUTCDATE()), DATEADD(day, -6,DATEADD(minute,10,GETUTCDATE()))),
-- 5-3 days ago
(1, @V2, @H1, 'connect-seed-014', 12,  48,  3, 1, DATEADD(day, -5,GETUTCDATE()), DATEADD(day, -5,DATEADD(minute, 4,GETUTCDATE()))),
(1, @V3, @H4, 'connect-seed-015', 20, 100,  3, 1, DATEADD(day, -5,GETUTCDATE()), DATEADD(day, -5,DATEADD(minute, 5,GETUTCDATE()))),
(1, @V4, @H2, 'connect-seed-016', 10,  80,  3, 1, DATEADD(day, -4,GETUTCDATE()), DATEADD(day, -4,DATEADD(minute, 8,GETUTCDATE()))),
(1, @V1, @H3, 'connect-seed-017', 15,  90,  3, 1, DATEADD(day, -4,GETUTCDATE()), DATEADD(day, -4,DATEADD(minute, 6,GETUTCDATE()))),
(1, @V5, @H4, 'connect-seed-018', 20,  60,  3, 1, DATEADD(day, -3,GETUTCDATE()), DATEADD(day, -3,DATEADD(minute, 3,GETUTCDATE()))),
-- Last 2 days
(1, @V2, @H6, 'connect-seed-019', 18, 126,  3, 1, DATEADD(day, -2,GETUTCDATE()), DATEADD(day, -2,DATEADD(minute, 7,GETUTCDATE()))),
(1, @V1, @H5, 'connect-seed-020',  8,  40,  3, 1, DATEADD(day, -2,GETUTCDATE()), DATEADD(day, -2,DATEADD(minute, 5,GETUTCDATE()))),
(1, @V3, @H1, 'connect-seed-021', 12,  60,  3, 1, DATEADD(day, -1,GETUTCDATE()), DATEADD(day, -1,DATEADD(minute, 5,GETUTCDATE()))),
(1, @V4, @H3, 'connect-seed-022', 15,  45,  3, 1, DATEADD(day, -1,GETUTCDATE()), DATEADD(day, -1,DATEADD(minute, 3,GETUTCDATE()))),
-- Today
(1, @V1, @H2, 'connect-seed-023', 10,  30,  3, 1, DATEADD(hour,-3,GETUTCDATE()),  DATEADD(hour,-3,DATEADD(minute, 3,GETUTCDATE()))),
(1, @V5, @H1, 'connect-seed-024', 12,  72,  3, 1, DATEADD(hour,-1,GETUTCDATE()),  DATEADD(hour,-1,DATEADD(minute, 6,GETUTCDATE())));
GO

-- ============================================================
-- HOST EARNINGS
-- Columns: HostUserId, SessionId, PlatformEarningRuleId,
--          TokensEarned, EarningRulePctSnapshot, IsPaid, CreatedAt
-- All ZA hosts → use rule_za (65%). Non-ZA would use rule_global.
-- ============================================================
DECLARE @RuleZA     INT = (SELECT V FROM #S WHERE K = 'rule_za');
DECLARE @RuleGlobal INT = (SELECT V FROM #S WHERE K = 'rule_global');

INSERT INTO dbo.HostEarnings (HostUserId, SessionId, PlatformEarningRuleId, TokensEarned, EarningRulePctSnapshot, IsPaid, CreatedAt)
SELECT
    s.HostUserId,
    s.SessionId,
    -- Use ZA rule for ZA hosts, global for others
    CASE WHEN u.CountryCode = 'ZA' THEN @RuleZA ELSE @RuleGlobal END,
    CAST(FLOOR(s.TokensSpent * CASE WHEN u.CountryCode = 'ZA' THEN 0.65 ELSE 0.60 END) AS INT),
    CASE WHEN u.CountryCode = 'ZA' THEN 65.00 ELSE 60.00 END,
    0,
    s.EndedAt
FROM dbo.Sessions s
JOIN dbo.Users u ON u.UserId = s.HostUserId
WHERE s.VideoRoomId LIKE 'connect-seed-%'
  AND NOT EXISTS (SELECT 1 FROM dbo.HostEarnings he WHERE he.SessionId = s.SessionId);
GO

-- ============================================================
-- WITHDRAWAL REQUESTS  (Amahle: one paid, one pending)
-- Columns: HostUserId, HostBankAccountId, AmountZAR, Status,
--          ReviewedByUserId, ReviewedAt, PaidAt, Notes, CreatedAt
-- Status: 1=Pending 2=Approved 3=Paid 4=Rejected
-- ============================================================
DECLARE @Host1Id  INT = (SELECT V FROM #S WHERE K = 'host1');
DECLARE @Bank1Id  INT = (SELECT V FROM #S WHERE K = 'bank1');
DECLARE @AdminId  INT = (SELECT V FROM #S WHERE K = 'admin');

IF @Bank1Id IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.WithdrawalRequests WHERE HostUserId = @Host1Id)
    INSERT INTO dbo.WithdrawalRequests (HostUserId, HostBankAccountId, AmountZAR, Status, ReviewedByUserId, ReviewedAt, PaidAt, Notes, CreatedAt)
    VALUES
        (@Host1Id, @Bank1Id, 250.00, 3, @AdminId, '2026-02-16 08:00:00', '2026-02-16 09:00:00', 'EFT processed.', '2026-02-15 10:00:00'),
        (@Host1Id, @Bank1Id, 180.00, 1, NULL,      NULL,                  NULL,                  NULL,             '2026-03-30 14:00:00');
GO

-- ============================================================
-- PENDING ITEMS (for Admin dashboard testing)
-- • One unapproved photo (Sipho)
-- • One pending host application (Bongi)
-- ============================================================
DECLARE @V1Id INT = (SELECT V FROM #S WHERE K = 'viewer1');

-- Pending photo for Sipho (viewer)
IF NOT EXISTS (SELECT 1 FROM dbo.UserPhotos WHERE UserId = @V1Id)
    INSERT INTO dbo.UserPhotos (UserId, ImageUrl, SortOrder, IsProfilePhoto, IsApproved, UploadedAt)
    VALUES (@V1Id, 'https://picsum.photos/seed/sipho1/400/500', 1, 1, 0, DATEADD(hour,-2,GETUTCDATE()));

-- Pending host (Bongi) — Role=2 but not yet approved
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE OAuthSubject = 'seed-host-pending-001')
BEGIN
    INSERT INTO dbo.Users (SiteId, OAuthProvider, OAuthSubject, Email, DisplayName, Role, Gender, DateOfBirth, AgeVerifiedSelf, CountryCode, IsActive, CreatedAt, LastLoginAt)
    VALUES (1, 1, 'seed-host-pending-001', 'bongi@connect.dev', 'Bongi (Pending)', 2, 2, '2002-05-20', 1, 'ZA', 1, DATEADD(day,-1,GETUTCDATE()), DATEADD(hour,-1,GETUTCDATE()));

    DECLARE @BongiId INT = SCOPE_IDENTITY();

    INSERT INTO dbo.TokenWallets (UserId, Balance, UpdatedAt)
    VALUES (@BongiId, 0, GETUTCDATE());

    INSERT INTO dbo.UserProfiles (UserId, Bio, IsHostApproved, TokenRatePerMinute, IdDocumentUrl, UpdatedAt)
    VALUES (@BongiId, 'Bongi here! Love to connect with people 🌺', 0, 10, 'https://example.com/id-placeholder.jpg', GETUTCDATE());

    INSERT INTO dbo.UserPhotos (UserId, ImageUrl, SortOrder, IsProfilePhoto, IsApproved, UploadedAt)
    VALUES (@BongiId, 'https://picsum.photos/seed/bongi1/400/500', 1, 1, 0, DATEADD(hour,-1,GETUTCDATE()));

    INSERT INTO #S VALUES ('host_pending', @BongiId);
END;

-- Clean up temp table
DROP TABLE #S;

PRINT 'Seed data inserted successfully.';
GO
