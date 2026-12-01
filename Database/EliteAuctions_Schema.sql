-- ==============================================================================
-- DATABASE CREATION SCRIPT: EliteAuctionsDB
-- Target Database System: Microsoft SQL Server (2016 or higher / LocalDB / Azure SQL)
-- Description: Independent relational database schema for Elite Auctions sports platform
-- Note: This script is a standalone deliverable and runs independently from the web frontend.
-- WARNING: This setup script drops and recreates application tables. For an existing database with data,
-- run EliteAuctions_Migrate.sql instead of rerunning this script.
-- ==============================================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'EliteAuctionsDB')
BEGIN
    CREATE DATABASE EliteAuctionsDB;
END
GO

USE EliteAuctionsDB;
GO

-- Drop tables in reverse dependency order if recreating
IF OBJECT_ID(N'dbo.Bids', N'U') IS NOT NULL DROP TABLE dbo.Bids;
IF OBJECT_ID(N'dbo.Players', N'U') IS NOT NULL DROP TABLE dbo.Players;
IF OBJECT_ID(N'dbo.Teams', N'U') IS NOT NULL DROP TABLE dbo.Teams;
IF OBJECT_ID(N'dbo.Auctions', N'U') IS NOT NULL DROP TABLE dbo.Auctions;
IF OBJECT_ID(N'dbo.Sports', N'U') IS NOT NULL DROP TABLE dbo.Sports;
IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL DROP TABLE dbo.Users;
GO

-- ==============================================================================
-- 1. Users Table
-- ==============================================================================
CREATE TABLE dbo.Users (
    UserId INT IDENTITY(1,1) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    PasswordHash NVARCHAR(256) NOT NULL,
    Role NVARCHAR(50) NOT NULL CONSTRAINT DF_Users_Role DEFAULT ('TeamOwner'),
    IsActive BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
    CreatedAt DATETIME NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (GETDATE()),
    CONSTRAINT PK_Users PRIMARY KEY CLUSTERED (UserId),
    CONSTRAINT UQ_Users_Email UNIQUE (Email)
);
GO

-- ==============================================================================
-- 2. Sports Disciplines Table
-- ==============================================================================
CREATE TABLE dbo.Sports (
    SportId INT IDENTITY(1,1) NOT NULL,
    SportName NVARCHAR(50) NOT NULL,
    Description NVARCHAR(255) NULL,
    CONSTRAINT PK_Sports PRIMARY KEY CLUSTERED (SportId),
    CONSTRAINT UQ_Sports_SportName UNIQUE (SportName)
);
GO

-- ==============================================================================
-- 3. Auctions / Tournaments Table
-- ==============================================================================
CREATE TABLE dbo.Auctions (
    AuctionId INT IDENTITY(1,1) NOT NULL,
    Title NVARCHAR(150) NOT NULL,
    SportId INT NOT NULL,
    OrganizerId INT NOT NULL,
    AccessCode NVARCHAR(20) NOT NULL,
    SalaryCapPerTeam DECIMAL(18, 2) NOT NULL,
    MinBidIncrement DECIMAL(18, 2) NOT NULL CONSTRAINT DF_Auctions_MinBidIncrement DEFAULT (100000.00),
    MaxSquadSize INT NOT NULL CONSTRAINT DF_Auctions_MaxSquadSize DEFAULT (18),
    MinSquadSize INT NOT NULL CONSTRAINT DF_Auctions_MinSquadSize DEFAULT (14),
    TimerSeconds INT NOT NULL CONSTRAINT DF_Auctions_TimerSeconds DEFAULT (30),
    TargetTeamCount INT NOT NULL CONSTRAINT DF_Auctions_TargetTeamCount DEFAULT (8),
    ScheduledAt DATETIME NULL,
    Status NVARCHAR(30) NOT NULL CONSTRAINT DF_Auctions_Status DEFAULT ('Scheduled'), -- 'Scheduled', 'Lobby', 'Live', 'Completed', 'Paused'
    CreatedAt DATETIME NOT NULL CONSTRAINT DF_Auctions_CreatedAt DEFAULT (GETDATE()),
    CONSTRAINT PK_Auctions PRIMARY KEY CLUSTERED (AuctionId),
    CONSTRAINT UQ_Auctions_AccessCode UNIQUE (AccessCode),
    CONSTRAINT FK_Auctions_Sports FOREIGN KEY (SportId) REFERENCES dbo.Sports (SportId),
    CONSTRAINT FK_Auctions_Users FOREIGN KEY (OrganizerId) REFERENCES dbo.Users (UserId)
);
GO

-- ==============================================================================
-- 4. Teams Table
-- ==============================================================================
CREATE TABLE dbo.Teams (
    TeamId INT IDENTITY(1,1) NOT NULL,
    AuctionId INT NOT NULL,
    OwnerId INT NULL,
    TeamName NVARCHAR(100) NOT NULL,
    ShortCode NVARCHAR(10) NOT NULL,
    LogoColor NVARCHAR(20) NOT NULL CONSTRAINT DF_Teams_LogoColor DEFAULT ('#2563EB'),
    TotalBudget DECIMAL(18, 2) NOT NULL,
    SpentBudget DECIMAL(18, 2) NOT NULL CONSTRAINT DF_Teams_SpentBudget DEFAULT (0.00),
    CreatedAt DATETIME NOT NULL CONSTRAINT DF_Teams_CreatedAt DEFAULT (GETDATE()),
    CONSTRAINT PK_Teams PRIMARY KEY CLUSTERED (TeamId),
    CONSTRAINT FK_Teams_Auctions FOREIGN KEY (AuctionId) REFERENCES dbo.Auctions (AuctionId) ON DELETE CASCADE,
    CONSTRAINT FK_Teams_Users FOREIGN KEY (OwnerId) REFERENCES dbo.Users (UserId)
);
GO

-- ==============================================================================
-- 5. Players Table
-- ==============================================================================
CREATE TABLE dbo.Players (
    PlayerId INT IDENTITY(1,1) NOT NULL,
    AuctionId INT NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    SportId INT NOT NULL,
    RoleOrPosition NVARCHAR(50) NOT NULL,
    BasePrice DECIMAL(18, 2) NOT NULL,
    SoldPrice DECIMAL(18, 2) NOT NULL CONSTRAINT DF_Players_SoldPrice DEFAULT (0.00),
    SoldAt DATETIME NULL,
    WinningTeamId INT NULL,
    Status NVARCHAR(30) NOT NULL CONSTRAINT DF_Players_Status DEFAULT ('Upcoming'), -- 'Upcoming', 'On Block', 'Sold', 'Unsold'
    Stats NVARCHAR(255) NULL,
    LotOrder INT NOT NULL CONSTRAINT DF_Players_LotOrder DEFAULT (1),
    CreatedAt DATETIME NOT NULL CONSTRAINT DF_Players_CreatedAt DEFAULT (GETDATE()),
    CONSTRAINT PK_Players PRIMARY KEY CLUSTERED (PlayerId),
    CONSTRAINT FK_Players_Auctions FOREIGN KEY (AuctionId) REFERENCES dbo.Auctions (AuctionId) ON DELETE CASCADE,
    CONSTRAINT FK_Players_Sports FOREIGN KEY (SportId) REFERENCES dbo.Sports (SportId),
    CONSTRAINT FK_Players_Teams FOREIGN KEY (WinningTeamId) REFERENCES dbo.Teams (TeamId)
);
GO

-- ==============================================================================
-- 6. Bids Audit Log Table
-- ==============================================================================
CREATE TABLE dbo.Bids (
    BidId INT IDENTITY(1,1) NOT NULL,
    AuctionId INT NOT NULL,
    PlayerId INT NOT NULL,
    TeamId INT NOT NULL,
    BidAmount DECIMAL(18, 2) NOT NULL,
    BidTimestamp DATETIME NOT NULL CONSTRAINT DF_Bids_BidTimestamp DEFAULT (GETDATE()),
    IsWinning BIT NOT NULL CONSTRAINT DF_Bids_IsWinning DEFAULT (0),
    CONSTRAINT PK_Bids PRIMARY KEY CLUSTERED (BidId),
    CONSTRAINT FK_Bids_Auctions FOREIGN KEY (AuctionId) REFERENCES dbo.Auctions (AuctionId),
    CONSTRAINT FK_Bids_Players FOREIGN KEY (PlayerId) REFERENCES dbo.Players (PlayerId),
    CONSTRAINT FK_Bids_Teams FOREIGN KEY (TeamId) REFERENCES dbo.Teams (TeamId)
);
GO

-- Indexes for performance
CREATE NONCLUSTERED INDEX IX_Players_AuctionId_Status ON dbo.Players (AuctionId, Status);
CREATE NONCLUSTERED INDEX IX_Bids_PlayerId ON dbo.Bids (PlayerId);
CREATE NONCLUSTERED INDEX IX_Teams_AuctionId ON dbo.Teams (AuctionId);
GO

-- ==============================================================================
-- SEED SAMPLE DATA FOR TESTING
-- ==============================================================================

-- 1. Insert Sports
INSERT INTO dbo.Sports (SportName, Description) VALUES
(N'Cricket', N'Batting, Bowling, Wicket Keeping, All-Rounders'),
(N'Football', N'Forwards, Midfielders, Defenders, Goalkeepers'),
(N'Badminton', N'Singles, Doubles, Mixed Doubles Specialists'),
(N'Basketball', N'Point Guards, Shooting Guards, Forwards, Centers');
GO

-- 2. Insert Users
INSERT INTO dbo.Users (FullName, Email, PasswordHash, Role) VALUES
(N'Platform Administrator', N'admin@eliteauctions.com', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'Admin'),
(N'Marcus Sterling', N'marcus@apexpredators.com', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'TeamOwner'),
(N'Elena Rostov', N'elena@vanguardtitans.com', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'TeamOwner'),
(N'David Chen', N'david@phoenixstrikers.com', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'TeamOwner'),
(N'Samantha Ray', N'samantha@ironclad.com', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'TeamOwner');
GO

-- 3. Insert Tournament
INSERT INTO dbo.Auctions (Title, SportId, OrganizerId, AccessCode, SalaryCapPerTeam, MinBidIncrement, MaxSquadSize, MinSquadSize, TimerSeconds, Status) VALUES
(N'Premier Cricket League 2026', 1, 1, N'PCL-9921', 50000000.00, 100000.00, 18, 14, 30, N'Live'),
(N'Global Super Futsal Draft', 2, 1, N'GSF-4412', 25000000.00, 50000.00, 12, 10, 45, N'Scheduled'),
(N'National Badminton Pro Circuit', 3, 1, N'NBP-1029', 12000000.00, 25000.00, 8, 6, 30, N'Completed');
GO

-- 4. Insert Teams
INSERT INTO dbo.Teams (AuctionId, OwnerId, TeamName, ShortCode, LogoColor, TotalBudget, SpentBudget) VALUES
(1, 2, N'Apex Predators', N'APX', N'#2563EB', 50000000.00, 32500000.00),
(1, 3, N'Vanguard Titans', N'VGD', N'#10B981', 50000000.00, 29000000.00),
(1, 4, N'Phoenix Strikers', N'PHX', N'#EF4444', 50000000.00, 41200000.00),
(1, 5, N'Iron Clad Warriors', N'ICW', N'#F59E0B', 50000000.00, 21000000.00);
GO

-- 5. Insert Players
INSERT INTO dbo.Players (AuctionId, FullName, SportId, RoleOrPosition, BasePrice, SoldPrice, SoldAt, WinningTeamId, Status, Stats, LotOrder) VALUES
(1, N'Aarav Sharma', 1, N'Top-Order Batsman', 2000000.00, 8500000.00, DATEADD(DAY, -1, GETDATE()), 1, N'Sold', N'Avg: 48.5 | Strike Rate: 142.1', 101),
(1, N'Liam O''Connor', 1, N'Fast Bowler', 1500000.00, 6200000.00, DATEADD(DAY, -2, GETDATE()), 2, N'Sold', N'Wickets: 34 | Econ: 6.8', 102),
(1, N'Zayn Malik', 1, N'All-Rounder', 2500000.00, 4200000.00, NULL, NULL, N'On Block', N'Runs: 1,450 | Wickets: 28', 103),
(1, N'Carlos Santana', 1, N'Wicket Keeper', 1200000.00, 0.00, NULL, NULL, N'Upcoming', N'Dismissals: 42 | SR: 135.0', 104),
(1, N'Vikram Reddy', 1, N'Spin Specialist', 1000000.00, 0.00, NULL, NULL, N'Upcoming', N'Econ: 6.1 | Wickets: 22', 105),
(1, N'Ethan Brooks', 1, N'Finisher Batsman', 1800000.00, 0.00, NULL, NULL, N'Unsold', N'SR: 158.4 | Avg: 31.2', 106);
GO

-- 6. Insert Bids
INSERT INTO dbo.Bids (AuctionId, PlayerId, TeamId, BidAmount, BidTimestamp, IsWinning) VALUES
(1, 3, 3, 4200000.00, DATEADD(SECOND, -15, GETDATE()), 1),
(1, 3, 1, 4000000.00, DATEADD(SECOND, -45, GETDATE()), 0),
(1, 3, 2, 3800000.00, DATEADD(MINUTE, -1, GETDATE()), 0),
(1, 3, 3, 3500000.00, DATEADD(MINUTE, -2, GETDATE()), 0);
GO
