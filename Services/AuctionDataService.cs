using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using EliteAuctions.Models;

namespace EliteAuctions.Services
{
    public static class AuctionDataService
    {
        private const int PasswordIterations = 210000;

        public static List<AuctionEvent> GetAuctions()
        {
            const string sql = @"
                SELECT a.AuctionId, a.Title, s.SportName, a.AccessCode, u.FullName AS Organizer,
                       a.OrganizerId, a.Status, a.ScheduledAt,
                       COALESCE(a.ScheduledAt, a.CreatedAt) AS StartTime,
                       a.SalaryCapPerTeam, a.MinBidIncrement, a.MaxSquadSize, a.MinSquadSize,
                       a.TimerSeconds, a.TargetTeamCount,
                       (SELECT COUNT(*) FROM dbo.Teams t WHERE t.AuctionId = a.AuctionId) AS TotalTeams,
                       (SELECT COUNT(*) FROM dbo.Players p WHERE p.AuctionId = a.AuctionId) AS TotalPlayers
                FROM dbo.Auctions a
                INNER JOIN dbo.Sports s ON s.SportId = a.SportId
                INNER JOIN dbo.Users u ON u.UserId = a.OrganizerId
                ORDER BY a.CreatedAt DESC, a.AuctionId DESC;";

            List<AuctionEvent> auctions = new List<AuctionEvent>();
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    auctions.Add(ReadAuction(reader));
                }
            }

            return auctions;
        }

        public static AuctionEvent GetAuctionByCode(string code)
        {
            return GetAuction(
                @"SELECT a.AuctionId, a.Title, s.SportName, a.AccessCode, u.FullName AS Organizer,
                         a.OrganizerId, a.Status, a.ScheduledAt,
                         COALESCE(a.ScheduledAt, a.CreatedAt) AS StartTime,
                         a.SalaryCapPerTeam, a.MinBidIncrement, a.MaxSquadSize, a.MinSquadSize,
                         a.TimerSeconds, a.TargetTeamCount,
                         (SELECT COUNT(*) FROM dbo.Teams t WHERE t.AuctionId = a.AuctionId) AS TotalTeams,
                         (SELECT COUNT(*) FROM dbo.Players p WHERE p.AuctionId = a.AuctionId) AS TotalPlayers
                  FROM dbo.Auctions a
                  INNER JOIN dbo.Sports s ON s.SportId = a.SportId
                  INNER JOIN dbo.Users u ON u.UserId = a.OrganizerId
                  WHERE a.AccessCode = @Code;",
                "@Code",
                SqlDbType.NVarChar,
                20,
                code);
        }

        public static AuctionEvent GetAuctionById(int auctionId)
        {
            return GetAuction(
                @"SELECT a.AuctionId, a.Title, s.SportName, a.AccessCode, u.FullName AS Organizer,
                         a.OrganizerId, a.Status, a.ScheduledAt,
                         COALESCE(a.ScheduledAt, a.CreatedAt) AS StartTime,
                         a.SalaryCapPerTeam, a.MinBidIncrement, a.MaxSquadSize, a.MinSquadSize,
                         a.TimerSeconds, a.TargetTeamCount,
                         (SELECT COUNT(*) FROM dbo.Teams t WHERE t.AuctionId = a.AuctionId) AS TotalTeams,
                         (SELECT COUNT(*) FROM dbo.Players p WHERE p.AuctionId = a.AuctionId) AS TotalPlayers
                  FROM dbo.Auctions a
                  INNER JOIN dbo.Sports s ON s.SportId = a.SportId
                  INNER JOIN dbo.Users u ON u.UserId = a.OrganizerId
                  WHERE a.AuctionId = @AuctionId;",
                "@AuctionId",
                SqlDbType.Int,
                0,
                auctionId);
        }

        public static int JoinAuction(int auctionId, int ownerId, string teamName)
        {
            if (ownerId <= 0)
            {
                throw new ArgumentOutOfRangeException("ownerId");
            }

            if (String.IsNullOrWhiteSpace(teamName) || teamName.Trim().Length > 100)
            {
                throw new ArgumentException("Enter a team name of 1 to 100 characters.", "teamName");
            }

            using (SqlConnection connection = OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                using (SqlCommand command = new SqlCommand(
                    "SELECT Role, IsActive FROM dbo.Users WITH (UPDLOCK, HOLDLOCK) WHERE UserId = @OwnerId;",
                    connection, transaction))
                {
                    command.Parameters.Add("@OwnerId", SqlDbType.Int).Value = ownerId;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read() || !Convert.ToBoolean(reader["IsActive"]))
                        {
                            throw new InvalidOperationException("An active account is required to join an auction.");
                        }

                        string role = Convert.ToString(reader["Role"]);
                        if (role != "TeamOwner" && role != "Admin")
                        {
                            throw new InvalidOperationException("Only a team owner can register a team for an auction.");
                        }
                    }
                }

                decimal teamBudget;
                int targetTeams;
                string status;
                using (SqlCommand command = new SqlCommand(
                    @"SELECT SalaryCapPerTeam, TargetTeamCount, Status
                      FROM dbo.Auctions WITH (UPDLOCK, HOLDLOCK)
                      WHERE AuctionId = @AuctionId;", connection, transaction))
                {
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("The selected auction does not exist.");
                        }

                        teamBudget = Convert.ToDecimal(reader["SalaryCapPerTeam"]);
                        targetTeams = Convert.ToInt32(reader["TargetTeamCount"]);
                        status = Convert.ToString(reader["Status"]);
                    }
                }

                if (status != "Lobby" && status != "Scheduled")
                {
                    throw new InvalidOperationException("This auction is no longer accepting new teams.");
                }

                using (SqlCommand command = new SqlCommand(
                    "SELECT TeamId FROM dbo.Teams WHERE AuctionId = @AuctionId AND OwnerId = @OwnerId;",
                    connection, transaction))
                {
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    command.Parameters.Add("@OwnerId", SqlDbType.Int).Value = ownerId;
                    object existingTeam = command.ExecuteScalar();
                    if (existingTeam != null && existingTeam != DBNull.Value)
                    {
                        transaction.Commit();
                        return Convert.ToInt32(existingTeam);
                    }
                }

                using (SqlCommand command = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Teams WHERE AuctionId = @AuctionId;",
                    connection, transaction))
                {
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    if (Convert.ToInt32(command.ExecuteScalar()) >= targetTeams)
                    {
                        throw new InvalidOperationException("This auction has reached its team capacity.");
                    }
                }

                using (SqlCommand command = new SqlCommand(
                    @"INSERT INTO dbo.Teams (AuctionId, OwnerId, TeamName, ShortCode, TotalBudget)
                      OUTPUT INSERTED.TeamId
                      VALUES (@AuctionId, @OwnerId, @TeamName, @ShortCode, @TotalBudget);",
                    connection, transaction))
                {
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    command.Parameters.Add("@OwnerId", SqlDbType.Int).Value = ownerId;
                    command.Parameters.Add("@TeamName", SqlDbType.NVarChar, 100).Value = teamName;
                    command.Parameters.Add("@ShortCode", SqlDbType.NVarChar, 10).Value = GenerateShortCode();
                    command.Parameters.Add("@TotalBudget", SqlDbType.Decimal).Value = teamBudget;
                    int teamId = Convert.ToInt32(command.ExecuteScalar());
                    transaction.Commit();
                    return teamId;
                }
            }
        }

        public static List<Team> GetTeams(int? auctionId)
        {
            const string sql = @"
                SELECT t.TeamId, t.TeamName, t.ShortCode, COALESCE(u.FullName, N'Unassigned') AS Owner,
                       t.TotalBudget,
                       COALESCE(SUM(CASE WHEN p.Status = N'Sold' THEN p.SoldPrice ELSE 0 END), 0) AS SpentBudget,
                       COUNT(CASE WHEN p.Status = N'Sold' THEN 1 END) AS PlayersCount,
                       a.MaxSquadSize, t.LogoColor
                FROM dbo.Teams t
                INNER JOIN dbo.Auctions a ON a.AuctionId = t.AuctionId
                LEFT JOIN dbo.Users u ON u.UserId = t.OwnerId
                LEFT JOIN dbo.Players p ON p.WinningTeamId = t.TeamId
                WHERE (@AuctionId IS NULL OR t.AuctionId = @AuctionId)
                GROUP BY t.TeamId, t.TeamName, t.ShortCode, u.FullName, t.TotalBudget,
                         a.MaxSquadSize, t.LogoColor
                ORDER BY t.TeamName;";

            List<Team> teams = new List<Team>();
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddNullableInt(command, "@AuctionId", auctionId);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        teams.Add(new Team
                        {
                            Id = Convert.ToInt32(reader["TeamId"]),
                            Name = Convert.ToString(reader["TeamName"]),
                            ShortName = Convert.ToString(reader["ShortCode"]),
                            Owner = Convert.ToString(reader["Owner"]),
                            TotalBudget = Convert.ToDecimal(reader["TotalBudget"]),
                            SpentBudget = Convert.ToDecimal(reader["SpentBudget"]),
                            PlayersCount = Convert.ToInt32(reader["PlayersCount"]),
                            MaxPlayers = Convert.ToInt32(reader["MaxSquadSize"]),
                            LogoColor = Convert.ToString(reader["LogoColor"])
                        });
                    }
                }
            }

            return teams;
        }

        public static List<Player> GetPlayers(int? auctionId, string sport, string status)
        {
            const string sql = @"
                SELECT p.PlayerId, p.LotOrder, p.FullName, s.SportName, p.RoleOrPosition, p.BasePrice, p.SoldAt,
                       COALESCE((SELECT TOP (1) b.BidAmount FROM dbo.Bids b
                                 WHERE b.PlayerId = p.PlayerId AND b.IsWinning = 1
                                 ORDER BY b.BidTimestamp DESC, b.BidId DESC),
                                CASE WHEN p.Status = N'On Block' THEN p.BasePrice ELSE p.SoldPrice END) AS CurrentBid,
                       COALESCE(wt.TeamName,
                                (SELECT TOP (1) bidTeam.TeamName FROM dbo.Bids b
                                 INNER JOIN dbo.Teams bidTeam ON bidTeam.TeamId = b.TeamId
                                 WHERE b.PlayerId = p.PlayerId AND b.IsWinning = 1
                                 ORDER BY b.BidTimestamp DESC, b.BidId DESC),
                                N'None') AS CurrentTeam,
                       p.Status, COALESCE(p.Stats, N'') AS Stats
                FROM dbo.Players p
                INNER JOIN dbo.Sports s ON s.SportId = p.SportId
                LEFT JOIN dbo.Teams wt ON wt.TeamId = p.WinningTeamId
                WHERE (@AuctionId IS NULL OR p.AuctionId = @AuctionId)
                  AND (@Sport IS NULL OR s.SportName = @Sport)
                  AND (@Status IS NULL OR p.Status = @Status)
                ORDER BY p.LotOrder, p.PlayerId;";

            List<Player> players = new List<Player>();
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddNullableInt(command, "@AuctionId", auctionId);
                AddNullableText(command, "@Sport", sport, 50);
                AddNullableText(command, "@Status", status, 30);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        players.Add(new Player
                        {
                            Id = Convert.ToInt32(reader["PlayerId"]),
                            LotOrder = Convert.ToInt32(reader["LotOrder"]),
                            Name = Convert.ToString(reader["FullName"]),
                            Sport = Convert.ToString(reader["SportName"]),
                            Role = Convert.ToString(reader["RoleOrPosition"]),
                            BasePrice = Convert.ToDecimal(reader["BasePrice"]),
                            CurrentBid = Convert.ToDecimal(reader["CurrentBid"]),
                            CurrentTeam = Convert.ToString(reader["CurrentTeam"]),
                            Status = Convert.ToString(reader["Status"]),
                            SoldAt = reader["SoldAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["SoldAt"]),
                            Stats = Convert.ToString(reader["Stats"])
                        });
                    }
                }
            }

            return players;
        }

        public static List<string> GetSports()
        {
            List<string> sports = new List<string>();
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand("SELECT SportName FROM dbo.Sports ORDER BY SportName;", connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    sports.Add(Convert.ToString(reader["SportName"]));
                }
            }

            return sports;
        }

        public static List<string> GetPlayerStatuses()
        {
            List<string> statuses = new List<string>();
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(
                "SELECT DISTINCT Status FROM dbo.Players ORDER BY Status;", connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    statuses.Add(Convert.ToString(reader["Status"]));
                }
            }

            return statuses;
        }

        public static List<BidRecord> GetRecentBids(int? auctionId, int? playerId)
        {
            const string sql = @"
                SELECT TOP (50) b.BidId, b.PlayerId, p.FullName, t.TeamName,
                       b.BidAmount, b.BidTimestamp, b.IsWinning
                FROM dbo.Bids b
                INNER JOIN dbo.Players p ON p.PlayerId = b.PlayerId
                INNER JOIN dbo.Teams t ON t.TeamId = b.TeamId
                WHERE (@AuctionId IS NULL OR b.AuctionId = @AuctionId)
                  AND (@PlayerId IS NULL OR b.PlayerId = @PlayerId)
                ORDER BY b.BidTimestamp DESC, b.BidId DESC;";

            List<BidRecord> bids = new List<BidRecord>();
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddNullableInt(command, "@AuctionId", auctionId);
                AddNullableInt(command, "@PlayerId", playerId);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        bids.Add(new BidRecord
                        {
                            Id = Convert.ToInt32(reader["BidId"]),
                            PlayerId = Convert.ToInt32(reader["PlayerId"]),
                            PlayerName = Convert.ToString(reader["FullName"]),
                            TeamName = Convert.ToString(reader["TeamName"]),
                            Amount = Convert.ToDecimal(reader["BidAmount"]),
                            Timestamp = Convert.ToDateTime(reader["BidTimestamp"]),
                            IsWinning = Convert.ToBoolean(reader["IsWinning"])
                        });
                    }
                }
            }

            return bids;
        }

        public static DashboardStatistics GetDashboardStatistics()
        {
            const string sql = @"
                SELECT
                    (SELECT COUNT(*) FROM dbo.Auctions WHERE Status = N'Live') AS ActiveAuctions,
                    (SELECT COUNT(*) FROM dbo.Auctions WHERE Status IN (N'Scheduled', N'Lobby')) AS ScheduledAuctions,
                    (SELECT COUNT(*) FROM dbo.Players) AS PlayerCount,
                    (SELECT COUNT(*) FROM dbo.Sports) AS SportCount,
                    (SELECT COALESCE(SUM(SoldPrice), 0) FROM dbo.Players WHERE Status = N'Sold') AS TotalSpent,
                    (SELECT COALESCE(SUM(TotalBudget), 0) FROM dbo.Teams) AS TotalBudget,
                    (SELECT COUNT(*) FROM dbo.Teams) AS TeamCount;";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                if (!reader.Read())
                {
                    return new DashboardStatistics();
                }

                return new DashboardStatistics
                {
                    ActiveAuctions = Convert.ToInt32(reader["ActiveAuctions"]),
                    ScheduledAuctions = Convert.ToInt32(reader["ScheduledAuctions"]),
                    PlayerCount = Convert.ToInt32(reader["PlayerCount"]),
                    SportCount = Convert.ToInt32(reader["SportCount"]),
                    TotalSpent = Convert.ToDecimal(reader["TotalSpent"]),
                    TotalBudget = Convert.ToDecimal(reader["TotalBudget"]),
                    TeamCount = Convert.ToInt32(reader["TeamCount"])
                };
            }
        }

        public static int CreateAuction(AuctionCreationRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }

            if (String.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length > 150
                || String.IsNullOrWhiteSpace(request.Sport)
                || String.IsNullOrWhiteSpace(request.AccessCode) || request.AccessCode.Trim().Length > 20
                || request.OrganizerId <= 0
                || request.SalaryCapPerTeam <= 0m
                || request.MinBidIncrement <= 0m || request.MinBidIncrement > request.SalaryCapPerTeam
                || request.MaxSquadSize <= 0
                || request.MinSquadSize < 0 || request.MinSquadSize > request.MaxSquadSize
                || request.TimerSeconds <= 0
                || request.TargetTeams <= 0)
            {
                throw new ArgumentException("Auction details contain invalid values.", "request");
            }

            const string sql = @"
                INSERT INTO dbo.Auctions
                    (Title, SportId, OrganizerId, AccessCode, SalaryCapPerTeam, MinBidIncrement,
                     MaxSquadSize, MinSquadSize, TimerSeconds, TargetTeamCount, ScheduledAt, Status)
                OUTPUT INSERTED.AuctionId
                SELECT @Title, SportId, @OrganizerId, @AccessCode, @SalaryCap, @MinBidIncrement,
                       @MaxSquadSize, @MinSquadSize, @TimerSeconds, @TargetTeams, @ScheduledAt, N'Scheduled'
                FROM dbo.Sports
                WHERE SportName = @Sport
                  AND EXISTS (
                      SELECT 1 FROM dbo.Users
                      WHERE UserId = @OrganizerId AND IsActive = 1
                        AND Role IN (N'Admin', N'Organizer', N'TeamOwner'));";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = request.Title;
                command.Parameters.Add("@OrganizerId", SqlDbType.Int).Value = request.OrganizerId;
                command.Parameters.Add("@AccessCode", SqlDbType.NVarChar, 20).Value = request.AccessCode;
                command.Parameters.Add("@SalaryCap", SqlDbType.Decimal).Value = request.SalaryCapPerTeam;
                command.Parameters.Add("@MinBidIncrement", SqlDbType.Decimal).Value = request.MinBidIncrement;
                command.Parameters.Add("@MaxSquadSize", SqlDbType.Int).Value = request.MaxSquadSize;
                command.Parameters.Add("@MinSquadSize", SqlDbType.Int).Value = request.MinSquadSize;
                command.Parameters.Add("@TimerSeconds", SqlDbType.Int).Value = request.TimerSeconds;
                command.Parameters.Add("@TargetTeams", SqlDbType.Int).Value = request.TargetTeams;
                command.Parameters.Add("@ScheduledAt", SqlDbType.DateTime).Value =
                    request.ScheduledAt.HasValue ? (object)request.ScheduledAt.Value : DBNull.Value;
                command.Parameters.Add("@Sport", SqlDbType.NVarChar, 50).Value = request.Sport;
                object result = command.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                {
                    throw new InvalidOperationException("The selected sport or active organizer account does not exist.");
                }

                return Convert.ToInt32(result);
            }
        }

        public static string GenerateAccessCode()
        {
            return "EA-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpperInvariant();
        }

        private static string GenerateShortCode()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();
        }

        public static int AddPlayer(int auctionId, string name, string role, decimal basePrice, int actorId)
        {
            if (auctionId <= 0)
            {
                throw new ArgumentOutOfRangeException("auctionId");
            }

            if (String.IsNullOrWhiteSpace(name) || name.Trim().Length > 100)
            {
                throw new ArgumentException("Enter a player name of 1 to 100 characters.", "name");
            }

            if (String.IsNullOrWhiteSpace(role) || role.Trim().Length > 50)
            {
                throw new ArgumentException("Enter a player role of 1 to 50 characters.", "role");
            }

            if (basePrice <= 0m)
            {
                throw new ArgumentOutOfRangeException("basePrice");
            }

            using (SqlConnection connection = OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                using (SqlCommand command = new SqlCommand(
                    "SELECT Role, IsActive FROM dbo.Users WITH (UPDLOCK, HOLDLOCK) WHERE UserId = @ActorId;",
                    connection, transaction))
                {
                    command.Parameters.Add("@ActorId", SqlDbType.Int).Value = actorId;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read() || !Convert.ToBoolean(reader["IsActive"])
                            || Convert.ToString(reader["Role"]) != "Admin")
                        {
                            throw new InvalidOperationException("An active administrator account is required to add players.");
                        }
                    }
                }

                int sportId;
                using (SqlCommand command = new SqlCommand(
                    @"SELECT SportId FROM dbo.Auctions WITH (UPDLOCK, HOLDLOCK)
                      WHERE AuctionId = @AuctionId AND Status IN (N'Scheduled', N'Lobby', N'Live');",
                    connection, transaction))
                {
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    object result = command.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                    {
                        throw new InvalidOperationException("The selected auction is unavailable or no longer accepts players.");
                    }

                    sportId = Convert.ToInt32(result);
                }

                using (SqlCommand command = new SqlCommand(
                    @"INSERT INTO dbo.Players (AuctionId, FullName, SportId, RoleOrPosition, BasePrice, Status, LotOrder)
                      OUTPUT INSERTED.PlayerId
                      SELECT @AuctionId, @FullName, @SportId, @Role, @BasePrice, N'Upcoming',
                             COALESCE(MAX(LotOrder) + 1, 1)
                      FROM dbo.Players WHERE AuctionId = @AuctionId;",
                    connection, transaction))
                {
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    command.Parameters.Add("@SportId", SqlDbType.Int).Value = sportId;
                    command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = name.Trim();
                    command.Parameters.Add("@Role", SqlDbType.NVarChar, 50).Value = role.Trim();
                    command.Parameters.Add("@BasePrice", SqlDbType.Decimal).Value = basePrice;
                    int playerId = Convert.ToInt32(command.ExecuteScalar());
                    transaction.Commit();
                    return playerId;
                }
            }
        }

        public static Player EnsureCurrentPlayer(int auctionId)
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                using (SqlCommand command = new SqlCommand(
                    "SELECT Status FROM dbo.Auctions WITH (UPDLOCK, HOLDLOCK) WHERE AuctionId = @AuctionId;",
                    connection, transaction))
                {
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    object status = command.ExecuteScalar();
                    if (status == null || status == DBNull.Value)
                    {
                        throw new InvalidOperationException("The selected auction does not exist.");
                    }

                    if (Convert.ToString(status) != "Live")
                    {
                        throw new InvalidOperationException("The auction must be live before its player queue can advance.");
                    }
                }

                int? playerId = null;
                using (SqlCommand command = new SqlCommand(
                    @"SELECT TOP (1) PlayerId FROM dbo.Players WITH (UPDLOCK, HOLDLOCK)
                      WHERE AuctionId = @AuctionId AND Status = N'On Block'
                      ORDER BY LotOrder, PlayerId;", connection, transaction))
                {
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        playerId = Convert.ToInt32(result);
                    }
                }

                if (!playerId.HasValue)
                {
                    using (SqlCommand command = new SqlCommand(
                        @"SELECT TOP (1) PlayerId FROM dbo.Players WITH (UPDLOCK, HOLDLOCK)
                          WHERE AuctionId = @AuctionId AND Status = N'Upcoming'
                          ORDER BY LotOrder, PlayerId;", connection, transaction))
                    {
                        command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            playerId = Convert.ToInt32(result);
                        }
                    }

                    if (playerId.HasValue)
                    {
                        using (SqlCommand command = new SqlCommand(
                            "UPDATE dbo.Players SET Status = N'On Block' WHERE PlayerId = @PlayerId;", connection, transaction))
                        {
                            command.Parameters.Add("@PlayerId", SqlDbType.Int).Value = playerId.Value;
                            command.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        using (SqlCommand command = new SqlCommand(
                            "UPDATE dbo.Auctions SET Status = N'Completed' WHERE AuctionId = @AuctionId AND Status = N'Live';",
                            connection, transaction))
                        {
                            command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                            command.ExecuteNonQuery();
                        }
                    }
                }

                transaction.Commit();
                return playerId.HasValue ? GetPlayerById(auctionId, playerId.Value) : null;
            }
        }

        public static void PlaceBid(int auctionId, int playerId, int teamId, decimal bidAmount, int bidderId, bool canBidForAnyTeam)
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                decimal minimumIncrement;
                int minimumSquad;
                int maximumSquad;
                string auctionStatus;
                using (SqlCommand command = new SqlCommand(
                    "SELECT Status, MinBidIncrement, MinSquadSize, MaxSquadSize FROM dbo.Auctions WITH (UPDLOCK, HOLDLOCK) WHERE AuctionId = @AuctionId;",
                    connection, transaction))
                {
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("The selected auction does not exist.");
                        }

                        auctionStatus = Convert.ToString(reader["Status"]);
                        minimumIncrement = Convert.ToDecimal(reader["MinBidIncrement"]);
                        minimumSquad = Convert.ToInt32(reader["MinSquadSize"]);
                        maximumSquad = Convert.ToInt32(reader["MaxSquadSize"]);
                    }
                }

                if (auctionStatus != "Live")
                {
                    throw new InvalidOperationException("Bidding is only available while the auction is live.");
                }

                decimal basePrice;
                decimal currentBid;
                string playerStatus;
                using (SqlCommand command = new SqlCommand(
                    @"SELECT p.BasePrice, p.Status,
                             COALESCE((SELECT TOP (1) b.BidAmount FROM dbo.Bids b
                                       WHERE b.PlayerId = p.PlayerId AND b.IsWinning = 1
                                       ORDER BY b.BidTimestamp DESC, b.BidId DESC),
                                      p.BasePrice) AS CurrentBid
                      FROM dbo.Players p WITH (UPDLOCK, HOLDLOCK)
                      WHERE p.PlayerId = @PlayerId AND p.AuctionId = @AuctionId;",
                    connection, transaction))
                {
                    command.Parameters.Add("@PlayerId", SqlDbType.Int).Value = playerId;
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("The selected player does not belong to this auction.");
                        }

                        playerStatus = Convert.ToString(reader["Status"]);
                        basePrice = Convert.ToDecimal(reader["BasePrice"]);
                        currentBid = Convert.ToDecimal(reader["CurrentBid"]);
                    }
                }

                if (playerStatus != "On Block")
                {
                    throw new InvalidOperationException("Bids can only be placed on the player currently on the block.");
                }

                decimal requiredAmount = HasWinningBid(connection, transaction, playerId)
                    ? currentBid + minimumIncrement
                    : basePrice;
                if (bidAmount < requiredAmount)
                {
                    throw new InvalidOperationException("The bid must be at least " + Money.Format(requiredAmount) + ".");
                }

                ValidateTeamBudget(connection, transaction, auctionId, playerId, teamId, bidAmount,
                    minimumSquad, maximumSquad, bidderId, canBidForAnyTeam);

                using (SqlCommand command = new SqlCommand(
                    "UPDATE dbo.Bids SET IsWinning = 0 WHERE PlayerId = @PlayerId AND IsWinning = 1;",
                    connection, transaction))
                {
                    command.Parameters.Add("@PlayerId", SqlDbType.Int).Value = playerId;
                    command.ExecuteNonQuery();
                }

                using (SqlCommand command = new SqlCommand(
                    @"INSERT INTO dbo.Bids (AuctionId, PlayerId, TeamId, BidAmount, IsWinning)
                      VALUES (@AuctionId, @PlayerId, @TeamId, @BidAmount, 1);", connection, transaction))
                {
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    command.Parameters.Add("@PlayerId", SqlDbType.Int).Value = playerId;
                    command.Parameters.Add("@TeamId", SqlDbType.Int).Value = teamId;
                    command.Parameters.Add("@BidAmount", SqlDbType.Decimal).Value = bidAmount;
                    command.ExecuteNonQuery();
                }

                transaction.Commit();
            }
        }

        public static string ValidateBid(int auctionId, int playerId, int teamId, decimal bidAmount, int bidderId, bool canBidForAnyTeam)
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                decimal minimumIncrement;
                int minimumSquad;
                int maximumSquad;
                using (SqlCommand command = new SqlCommand(
                    "SELECT Status, MinBidIncrement, MinSquadSize, MaxSquadSize FROM dbo.Auctions WITH (UPDLOCK, HOLDLOCK) WHERE AuctionId = @AuctionId;",
                    connection, transaction))
                {
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read() || Convert.ToString(reader["Status"]) != "Live")
                        {
                            return "Select a live auction to test a bid.";
                        }

                        minimumIncrement = Convert.ToDecimal(reader["MinBidIncrement"]);
                        minimumSquad = Convert.ToInt32(reader["MinSquadSize"]);
                        maximumSquad = Convert.ToInt32(reader["MaxSquadSize"]);
                    }
                }

                decimal basePrice;
                decimal currentBid;
                string playerStatus;
                using (SqlCommand command = new SqlCommand(
                    @"SELECT p.BasePrice, p.Status,
                             COALESCE((SELECT TOP (1) b.BidAmount FROM dbo.Bids b
                                       WHERE b.PlayerId = p.PlayerId AND b.IsWinning = 1
                                       ORDER BY b.BidTimestamp DESC, b.BidId DESC),
                                      p.BasePrice) AS CurrentBid
                      FROM dbo.Players p WHERE p.PlayerId = @PlayerId AND p.AuctionId = @AuctionId;",
                    connection, transaction))
                {
                    command.Parameters.Add("@PlayerId", SqlDbType.Int).Value = playerId;
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return "The selected player is not part of this auction.";
                        }

                        playerStatus = Convert.ToString(reader["Status"]);
                        basePrice = Convert.ToDecimal(reader["BasePrice"]);
                        currentBid = Convert.ToDecimal(reader["CurrentBid"]);
                    }
                }

                if (playerStatus != "On Block")
                {
                    return "Only the player currently on the block can receive bids.";
                }

                decimal requiredAmount = HasWinningBid(connection, transaction, playerId)
                    ? currentBid + minimumIncrement
                    : basePrice;
                if (bidAmount < requiredAmount)
                {
                    return "The minimum valid bid is " + Money.Format(requiredAmount) + ".";
                }

                try
                {
                    ValidateTeamBudget(connection, transaction, auctionId, playerId, teamId, bidAmount,
                        minimumSquad, maximumSquad, bidderId, canBidForAnyTeam);
                }
                catch (InvalidOperationException exception)
                {
                    return exception.Message;
                }

                transaction.Commit();
                return null;
            }
        }

        public static void SettleCurrentPlayer(int auctionId, int playerId, bool sold, int actorId, bool actingAsAdministrator)
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                int organizerId;
                string auctionStatus;
                using (SqlCommand command = new SqlCommand(
                    "SELECT Status, OrganizerId FROM dbo.Auctions WITH (UPDLOCK, HOLDLOCK) WHERE AuctionId = @AuctionId;",
                    connection, transaction))
                {
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("The selected auction does not exist.");
                        }

                        auctionStatus = Convert.ToString(reader["Status"]);
                        organizerId = Convert.ToInt32(reader["OrganizerId"]);
                    }
                }

                if (auctionStatus != "Live")
                {
                    throw new InvalidOperationException("Only a live auction can settle a player.");
                }

                using (SqlCommand command = new SqlCommand(
                    "SELECT Role, IsActive FROM dbo.Users WHERE UserId = @ActorId;",
                    connection, transaction))
                {
                    command.Parameters.Add("@ActorId", SqlDbType.Int).Value = actorId;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read() || !Convert.ToBoolean(reader["IsActive"]))
                        {
                            throw new InvalidOperationException("An active account is required to settle a player.");
                        }

                        string role = Convert.ToString(reader["Role"]);
                        if (actingAsAdministrator && role != "Admin")
                        {
                            throw new InvalidOperationException("Only an administrator can use administrator controls.");
                        }

                        if (!actingAsAdministrator && organizerId != actorId)
                        {
                            throw new InvalidOperationException("Only the auction organizer or an administrator can settle a player.");
                        }
                    }
                }

                int? winningTeamId = null;
                decimal winningAmount = 0m;
                if (sold)
                {
                    using (SqlCommand command = new SqlCommand(
                        @"SELECT TOP (1) TeamId, BidAmount FROM dbo.Bids WITH (UPDLOCK, HOLDLOCK)
                          WHERE PlayerId = @PlayerId AND AuctionId = @AuctionId AND IsWinning = 1
                          ORDER BY BidTimestamp DESC, BidId DESC;", connection, transaction))
                    {
                        command.Parameters.Add("@PlayerId", SqlDbType.Int).Value = playerId;
                        command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                winningTeamId = Convert.ToInt32(reader["TeamId"]);
                                winningAmount = Convert.ToDecimal(reader["BidAmount"]);
                            }
                        }
                    }

                    if (!winningTeamId.HasValue)
                    {
                        throw new InvalidOperationException("A player can only be marked sold after a winning bid.");
                    }
                }

                string status = sold ? "Sold" : "Unsold";
                using (SqlCommand command = new SqlCommand(
                    @"UPDATE dbo.Players
                      SET Status = @Status, SoldPrice = @SoldPrice,
                          SoldAt = CASE WHEN @Status = N'Sold' THEN GETDATE() ELSE NULL END,
                          WinningTeamId = @WinningTeamId
                      WHERE PlayerId = @PlayerId AND AuctionId = @AuctionId AND Status = N'On Block';",
                    connection, transaction))
                {
                    command.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = status;
                    command.Parameters.Add("@SoldPrice", SqlDbType.Decimal).Value =
                        status == "Sold" ? (object)winningAmount : 0m;
                    command.Parameters.Add("@WinningTeamId", SqlDbType.Int).Value =
                        status == "Sold" ? (object)winningTeamId.Value : DBNull.Value;
                    command.Parameters.Add("@PlayerId", SqlDbType.Int).Value = playerId;
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    if (command.ExecuteNonQuery() != 1)
                    {
                        throw new InvalidOperationException("This player is no longer the active lot.");
                    }
                }

                if (!sold)
                {
                    using (SqlCommand command = new SqlCommand(
                        "UPDATE dbo.Bids SET IsWinning = 0 WHERE AuctionId = @AuctionId AND PlayerId = @PlayerId AND IsWinning = 1;",
                        connection, transaction))
                    {
                        command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                        command.Parameters.Add("@PlayerId", SqlDbType.Int).Value = playerId;
                        command.ExecuteNonQuery();
                    }
                }

                using (SqlCommand command = new SqlCommand(
                    @"UPDATE t SET SpentBudget =
                          COALESCE((SELECT SUM(p.SoldPrice) FROM dbo.Players p
                                    WHERE p.WinningTeamId = t.TeamId AND p.Status = N'Sold'), 0)
                      FROM dbo.Teams t WHERE t.AuctionId = @AuctionId;", connection, transaction))
                {
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    command.ExecuteNonQuery();
                }

                using (SqlCommand command = new SqlCommand(
                    @"IF NOT EXISTS (
                          SELECT 1 FROM dbo.Players
                          WHERE AuctionId = @AuctionId AND Status IN (N'Upcoming', N'On Block')
                      )
                      BEGIN
                          UPDATE dbo.Auctions SET Status = N'Completed'
                          WHERE AuctionId = @AuctionId AND Status = N'Live';
                      END;",
                    connection, transaction))
                {
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    command.ExecuteNonQuery();
                }

                transaction.Commit();
            }
        }

        public static void SetAuctionStatus(int auctionId, string status, int actorId, bool actingAsAdministrator)
        {
            if (status != "Lobby" && status != "Live" && status != "Paused" && status != "Completed")
            {
                throw new ArgumentOutOfRangeException("status");
            }

            if (actorId <= 0)
            {
                throw new ArgumentOutOfRangeException("actorId");
            }

            using (SqlConnection connection = OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                string currentStatus;
                int organizerId;
                int teamCount;
                int playerCount;
                using (SqlCommand command = new SqlCommand(
                    @"SELECT a.Status, a.OrganizerId,
                             (SELECT COUNT(*) FROM dbo.Teams t WHERE t.AuctionId = a.AuctionId) AS TeamCount,
                             (SELECT COUNT(*) FROM dbo.Players p WHERE p.AuctionId = a.AuctionId) AS PlayerCount
                      FROM dbo.Auctions a WITH (UPDLOCK, HOLDLOCK)
                      WHERE a.AuctionId = @AuctionId;",
                    connection, transaction))
                {
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("The selected auction no longer exists.");
                        }

                        currentStatus = Convert.ToString(reader["Status"]);
                        organizerId = Convert.ToInt32(reader["OrganizerId"]);
                        teamCount = Convert.ToInt32(reader["TeamCount"]);
                        playerCount = Convert.ToInt32(reader["PlayerCount"]);
                    }
                }

                using (SqlCommand command = new SqlCommand(
                    "SELECT Role, IsActive FROM dbo.Users WHERE UserId = @ActorId;",
                    connection, transaction))
                {
                    command.Parameters.Add("@ActorId", SqlDbType.Int).Value = actorId;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read() || !Convert.ToBoolean(reader["IsActive"]))
                        {
                            throw new InvalidOperationException("An active account is required to change auction status.");
                        }

                        string role = Convert.ToString(reader["Role"]);
                        if (actingAsAdministrator && role != "Admin")
                        {
                            throw new InvalidOperationException("Only an administrator can use administrator controls.");
                        }

                        if (!actingAsAdministrator && (organizerId != actorId || status != "Live"))
                        {
                            throw new InvalidOperationException("Only the auction organizer or an administrator can launch the auction.");
                        }
                    }
                }

                if (currentStatus == status)
                {
                    transaction.Commit();
                    return;
                }

                bool allowedTransition =
                    (status == "Lobby" && currentStatus == "Scheduled")
                    || (status == "Live" && (currentStatus == "Scheduled" || currentStatus == "Lobby"
                        || currentStatus == "Paused"))
                    || (status == "Paused" && currentStatus == "Live")
                    || (status == "Completed" && (currentStatus == "Live" || currentStatus == "Paused"));
                if (!allowedTransition)
                {
                    throw new InvalidOperationException(
                        "The auction cannot move from " + currentStatus + " to " + status + ".");
                }

                if (status == "Live" && currentStatus != "Paused" && (teamCount == 0 || playerCount == 0))
                {
                    throw new InvalidOperationException(
                        "Add at least one team and one player before launching the auction.");
                }

                using (SqlCommand command = new SqlCommand(
                    "UPDATE dbo.Auctions SET Status = @Status WHERE AuctionId = @AuctionId;",
                    connection, transaction))
                {
                    command.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = status;
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    command.ExecuteNonQuery();
                }

                transaction.Commit();
            }
        }

        public static bool ResetCurrentPlayerBids(int auctionId, int playerId, int actorId)
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                using (SqlCommand command = new SqlCommand(
                    "SELECT Role, IsActive FROM dbo.Users WITH (UPDLOCK, HOLDLOCK) WHERE UserId = @ActorId;",
                    connection, transaction))
                {
                    command.Parameters.Add("@ActorId", SqlDbType.Int).Value = actorId;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read() || !Convert.ToBoolean(reader["IsActive"])
                            || Convert.ToString(reader["Role"]) != "Admin")
                        {
                            throw new InvalidOperationException("An active administrator account is required to reset bids.");
                        }
                    }
                }

                int changed;
                using (SqlCommand command = new SqlCommand(
                    @"UPDATE dbo.Bids SET IsWinning = 0
                      WHERE AuctionId = @AuctionId AND PlayerId = @PlayerId AND IsWinning = 1
                        AND EXISTS (SELECT 1 FROM dbo.Players WITH (UPDLOCK, HOLDLOCK)
                                    WHERE PlayerId = @PlayerId AND AuctionId = @AuctionId AND Status = N'On Block');",
                    connection, transaction))
                {
                    command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                    command.Parameters.Add("@PlayerId", SqlDbType.Int).Value = playerId;
                    changed = command.ExecuteNonQuery();
                }

                transaction.Commit();
                return changed > 0;
            }
        }

        public static int RegisterUser(string fullName, string email, string password, string role)
        {
            if (String.IsNullOrWhiteSpace(fullName) || fullName.Trim().Length > 100)
            {
                throw new ArgumentException("Enter a name of 1 to 100 characters.", "fullName");
            }

            if (String.IsNullOrWhiteSpace(email) || email.Trim().Length > 150)
            {
                throw new ArgumentException("Enter an email address of 1 to 150 characters.", "email");
            }

            if (String.IsNullOrWhiteSpace(password) || password.Length < 6 || password.Length > 256)
            {
                throw new ArgumentException("Password must contain 6 to 256 characters.", "password");
            }

            if (role != "TeamOwner" && role != "Organizer" && role != "Player")
            {
                throw new ArgumentOutOfRangeException("role", "Public registration cannot create administrator accounts.");
            }

            byte[] salt = new byte[16];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }

            byte[] passwordHash;
            using (Rfc2898DeriveBytes deriveBytes = new Rfc2898DeriveBytes(password, salt, PasswordIterations))
            {
                passwordHash = deriveBytes.GetBytes(32);
            }

            string storedHash = String.Format(
                CultureInfo.InvariantCulture,
                "PBKDF2-SHA1${0}${1}${2}",
                PasswordIterations,
                Convert.ToBase64String(salt),
                Convert.ToBase64String(passwordHash));

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(
                @"INSERT INTO dbo.Users (FullName, Email, PasswordHash, Role)
                  OUTPUT INSERTED.UserId VALUES (@FullName, @Email, @PasswordHash, @Role);", connection))
            {
                command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName.Trim();
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email.Trim();
                command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 256).Value = storedHash;
                command.Parameters.Add("@Role", SqlDbType.NVarChar, 50).Value = role;
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public static AuctionUser AuthenticateUser(string email, string password)
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(
                @"SELECT UserId, FullName, Email, PasswordHash, Role
                  FROM dbo.Users WHERE Email = @Email AND IsActive = 1;", connection))
            {
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read() || !VerifyPassword(password, Convert.ToString(reader["PasswordHash"])))
                    {
                        return null;
                    }

                    return new AuctionUser
                    {
                        Id = Convert.ToInt32(reader["UserId"]),
                        Name = Convert.ToString(reader["FullName"]),
                        Email = Convert.ToString(reader["Email"]),
                        Role = Convert.ToString(reader["Role"])
                    };
                }
            }
        }

        private static bool VerifyPassword(string password, string storedHash)
        {
            if (storedHash.StartsWith("PBKDF2-SHA1$", StringComparison.Ordinal))
            {
                string[] parts = storedHash.Split('$');
                if (parts.Length != 4)
                {
                    return false;
                }

                int iterations;
                byte[] salt;
                byte[] expectedHash;
                if (!Int32.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out iterations)
                    || iterations < 10000
                    || iterations > 1000000
                    || !TryFromBase64(parts[2], out salt)
                    || !TryFromBase64(parts[3], out expectedHash))
                {
                    return false;
                }

                using (Rfc2898DeriveBytes deriveBytes = new Rfc2898DeriveBytes(password, salt, iterations))
                {
                    return FixedTimeEquals(deriveBytes.GetBytes(expectedHash.Length), expectedHash);
                }
            }

            using (SHA256 sha = SHA256.Create())
            {
                byte[] actual = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                string legacyHash = BitConverter.ToString(actual).Replace("-", String.Empty).ToLowerInvariant();
                return String.Equals(legacyHash, storedHash, StringComparison.OrdinalIgnoreCase);
            }
        }

        private static bool TryFromBase64(string value, out byte[] bytes)
        {
            try
            {
                bytes = Convert.FromBase64String(value);
                return bytes.Length > 0;
            }
            catch (FormatException)
            {
                bytes = new byte[0];
                return false;
            }
        }

        private static bool FixedTimeEquals(byte[] left, byte[] right)
        {
            if (left.Length != right.Length)
            {
                return false;
            }

            int difference = 0;
            for (int index = 0; index < left.Length; index++)
            {
                difference |= left[index] ^ right[index];
            }

            return difference == 0;
        }

        private static void ValidateTeamBudget(
            SqlConnection connection,
            SqlTransaction transaction,
            int auctionId,
            int playerId,
            int teamId,
            decimal bidAmount,
            int minimumSquad,
            int maximumSquad,
            int bidderId,
            bool canBidForAnyTeam)
        {
            using (SqlCommand command = new SqlCommand(
                "SELECT Role, IsActive FROM dbo.Users WHERE UserId = @BidderId;",
                connection, transaction))
            {
                command.Parameters.Add("@BidderId", SqlDbType.Int).Value = bidderId;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read() || !Convert.ToBoolean(reader["IsActive"]))
                    {
                        throw new InvalidOperationException("An active account is required to place a bid.");
                    }

                    if (canBidForAnyTeam && Convert.ToString(reader["Role"]) != "Admin")
                    {
                        throw new InvalidOperationException("Only an administrator can bid on behalf of any team.");
                    }
                }
            }

            const string sql = @"
                SELECT t.OwnerId, t.TotalBudget,
                       COALESCE((SELECT SUM(p.SoldPrice) FROM dbo.Players p
                                 WHERE p.WinningTeamId = t.TeamId AND p.Status = N'Sold'), 0) AS SpentBudget,
                       (SELECT COUNT(*) FROM dbo.Players p
                        WHERE p.WinningTeamId = t.TeamId AND p.Status = N'Sold') AS PlayersCount,
                       COALESCE((SELECT SUM(b.BidAmount) FROM dbo.Bids b
                                 INNER JOIN dbo.Players p ON p.PlayerId = b.PlayerId
                                 WHERE b.TeamId = t.TeamId AND b.IsWinning = 1
                                   AND p.Status = N'On Block' AND p.PlayerId <> @PlayerId), 0) AS OtherCommitments,
                       COALESCE((SELECT MIN(p.BasePrice) FROM dbo.Players p
                                 WHERE p.AuctionId = @AuctionId AND p.PlayerId <> @PlayerId
                                   AND p.Status IN (N'Upcoming', N'On Block')), 0) AS MinimumAvailableBasePrice
                FROM dbo.Teams t WITH (UPDLOCK, HOLDLOCK)
                WHERE t.TeamId = @TeamId AND t.AuctionId = @AuctionId;";

            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add("@TeamId", SqlDbType.Int).Value = teamId;
                command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                command.Parameters.Add("@PlayerId", SqlDbType.Int).Value = playerId;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException("The selected team does not belong to this auction.");
                    }

                    decimal budget = Convert.ToDecimal(reader["TotalBudget"]);
                    if (!canBidForAnyTeam
                        && (reader["OwnerId"] == DBNull.Value || Convert.ToInt32(reader["OwnerId"]) != bidderId))
                    {
                        throw new InvalidOperationException("You can only bid for your own registered team.");
                    }

                    decimal spent = Convert.ToDecimal(reader["SpentBudget"]);
                    int players = Convert.ToInt32(reader["PlayersCount"]);
                    decimal otherCommitments = Convert.ToDecimal(reader["OtherCommitments"]);
                    decimal minimumBasePrice = Convert.ToDecimal(reader["MinimumAvailableBasePrice"]);
                    if (players >= maximumSquad)
                    {
                        throw new InvalidOperationException("This team has already reached its maximum squad size.");
                    }

                    int playersStillRequired = Math.Max(0, minimumSquad - players - 1);
                    decimal minimumReserve = playersStillRequired * minimumBasePrice;
                    decimal available = budget - spent - otherCommitments - bidAmount;
                    if (available < minimumReserve)
                    {
                        throw new InvalidOperationException(
                            "This bid would leave less than the required squad reserve of " +
                            Money.Format(minimumReserve) + ".");
                    }
                }
            }
        }

        private static bool HasWinningBid(SqlConnection connection, SqlTransaction transaction, int playerId)
        {
            using (SqlCommand command = new SqlCommand(
                "SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Bids WHERE PlayerId = @PlayerId AND IsWinning = 1) THEN 1 ELSE 0 END;",
                connection, transaction))
            {
                command.Parameters.Add("@PlayerId", SqlDbType.Int).Value = playerId;
                return Convert.ToInt32(command.ExecuteScalar()) == 1;
            }
        }

        private static Player GetPlayerById(int auctionId, int playerId)
        {
            const string sql = @"
                SELECT p.PlayerId, p.LotOrder, p.FullName, s.SportName, p.RoleOrPosition, p.BasePrice, p.SoldAt,
                       COALESCE((SELECT TOP (1) b.BidAmount FROM dbo.Bids b
                                 WHERE b.PlayerId = p.PlayerId AND b.IsWinning = 1
                                 ORDER BY b.BidTimestamp DESC, b.BidId DESC),
                                CASE WHEN p.Status = N'On Block' THEN p.BasePrice ELSE p.SoldPrice END) AS CurrentBid,
                       COALESCE(t.TeamName,
                                (SELECT TOP (1) bidTeam.TeamName FROM dbo.Bids b
                                 INNER JOIN dbo.Teams bidTeam ON bidTeam.TeamId = b.TeamId
                                 WHERE b.PlayerId = p.PlayerId AND b.IsWinning = 1
                                 ORDER BY b.BidTimestamp DESC, b.BidId DESC),
                                N'None') AS CurrentTeam,
                       p.Status, COALESCE(p.Stats, N'') AS Stats
                FROM dbo.Players p
                INNER JOIN dbo.Sports s ON s.SportId = p.SportId
                LEFT JOIN dbo.Teams t ON t.TeamId = p.WinningTeamId
                WHERE p.AuctionId = @AuctionId AND p.PlayerId = @PlayerId;";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@AuctionId", SqlDbType.Int).Value = auctionId;
                command.Parameters.Add("@PlayerId", SqlDbType.Int).Value = playerId;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return new Player
                    {
                        Id = Convert.ToInt32(reader["PlayerId"]),
                        LotOrder = Convert.ToInt32(reader["LotOrder"]),
                        Name = Convert.ToString(reader["FullName"]),
                        Sport = Convert.ToString(reader["SportName"]),
                        Role = Convert.ToString(reader["RoleOrPosition"]),
                        BasePrice = Convert.ToDecimal(reader["BasePrice"]),
                        CurrentBid = Convert.ToDecimal(reader["CurrentBid"]),
                        CurrentTeam = Convert.ToString(reader["CurrentTeam"]),
                        Status = Convert.ToString(reader["Status"]),
                        SoldAt = reader["SoldAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["SoldAt"]),
                        Stats = Convert.ToString(reader["Stats"])
                    };
                }
            }
        }

        private static AuctionEvent GetAuction(string sql, string parameterName, SqlDbType parameterType, int size, object value)
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                SqlParameter parameter = size > 0
                    ? command.Parameters.Add(parameterName, parameterType, size)
                    : command.Parameters.Add(parameterName, parameterType);
                parameter.Value = value;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.Read() ? ReadAuction(reader) : null;
                }
            }
        }

        private static AuctionEvent ReadAuction(SqlDataReader reader)
        {
            return new AuctionEvent
            {
                Id = Convert.ToInt32(reader["AuctionId"]),
                Title = Convert.ToString(reader["Title"]),
                Sport = Convert.ToString(reader["SportName"]),
                Code = Convert.ToString(reader["AccessCode"]),
                Organizer = Convert.ToString(reader["Organizer"]),
                OrganizerId = Convert.ToInt32(reader["OrganizerId"]),
                Status = Convert.ToString(reader["Status"]),
                StartTime = Convert.ToDateTime(reader["StartTime"]),
                TotalTeams = Convert.ToInt32(reader["TotalTeams"]),
                TotalPlayers = Convert.ToInt32(reader["TotalPlayers"]),
                PursePerTeam = Convert.ToDecimal(reader["SalaryCapPerTeam"]),
                MinBidIncrement = Convert.ToDecimal(reader["MinBidIncrement"]),
                MaxSquadSize = Convert.ToInt32(reader["MaxSquadSize"]),
                MinSquadSize = Convert.ToInt32(reader["MinSquadSize"]),
                TimerSeconds = Convert.ToInt32(reader["TimerSeconds"]),
                TargetTeams = Convert.ToInt32(reader["TargetTeamCount"]),
                ScheduledAt = reader["ScheduledAt"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(reader["ScheduledAt"])
            };
        }

        private static SqlConnection OpenConnection()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["EliteAuctions"];
            if (settings == null || String.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new ConfigurationErrorsException("The EliteAuctions connection string is missing.");
            }

            SqlConnection connection = new SqlConnection(settings.ConnectionString);
            connection.Open();
            return connection;
        }

        private static void AddNullableInt(SqlCommand command, string name, int? value)
        {
            command.Parameters.Add(name, SqlDbType.Int).Value = value.HasValue
                ? (object)value.Value
                : DBNull.Value;
        }

        private static void AddNullableText(SqlCommand command, string name, string value, int size)
        {
            command.Parameters.Add(name, SqlDbType.NVarChar, size).Value = String.IsNullOrWhiteSpace(value)
                ? (object)DBNull.Value
                : value;
        }
    }

    public class AuctionUser
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }
}
