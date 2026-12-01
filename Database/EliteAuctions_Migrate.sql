USE EliteAuctionsDB;
GO

IF OBJECT_ID(N'dbo.Auctions', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Players', N'U') IS NULL
BEGIN
    RAISERROR(N'EliteAuctionsDB schema is not installed. Run EliteAuctions_Schema.sql first.', 16, 1);
    RETURN;
END
GO

IF COL_LENGTH(N'dbo.Auctions', N'TargetTeamCount') IS NULL
BEGIN
    ALTER TABLE dbo.Auctions
    ADD TargetTeamCount INT NOT NULL
        CONSTRAINT DF_Auctions_TargetTeamCount DEFAULT (8) WITH VALUES;
END
GO

IF COL_LENGTH(N'dbo.Auctions', N'ScheduledAt') IS NULL
BEGIN
    ALTER TABLE dbo.Auctions
    ADD ScheduledAt DATETIME NULL;
END
GO

IF COL_LENGTH(N'dbo.Players', N'SoldAt') IS NULL
BEGIN
    -- Existing sales remain undated; the application records this value for future settlements.
    ALTER TABLE dbo.Players
    ADD SoldAt DATETIME NULL;
END
GO
