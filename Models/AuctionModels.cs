using System;

namespace EliteAuctions.Models
{
    public class Player
    {
        public int Id { get; set; }
        public int LotOrder { get; set; }
        public string Name { get; set; }
        public string Sport { get; set; }
        public string Role { get; set; } // e.g. Batsman, Striker, Point Guard
        public decimal BasePrice { get; set; }
        public decimal CurrentBid { get; set; }
        public string CurrentTeam { get; set; }
        public string Status { get; set; } // "Upcoming", "On Block", "Sold", "Unsold"
        public DateTime? SoldAt { get; set; }
        public string ImageUrl { get; set; }
        public string Stats { get; set; }
    }

    public class Team
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Owner { get; set; }
        public decimal TotalBudget { get; set; }
        public decimal SpentBudget { get; set; }
        public decimal RemainingBudget => TotalBudget - SpentBudget;
        public int PlayersCount { get; set; }
        public int MaxPlayers { get; set; }
        public string LogoColor { get; set; }
    }

    public class AuctionEvent
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Sport { get; set; }
        public string Code { get; set; }
        public string Organizer { get; set; }
        public string Status { get; set; } // "Live", "Scheduled", "Completed"
        public DateTime StartTime { get; set; }
        public int TotalTeams { get; set; }
        public int TotalPlayers { get; set; }
        public decimal PursePerTeam { get; set; }
        public int OrganizerId { get; set; }
        public decimal MinBidIncrement { get; set; }
        public int MaxSquadSize { get; set; }
        public int MinSquadSize { get; set; }
        public int TimerSeconds { get; set; }
        public int TargetTeams { get; set; }
        public DateTime? ScheduledAt { get; set; }
    }

    public class BidRecord
    {
        public int Id { get; set; }
        public int PlayerId { get; set; }
        public string PlayerName { get; set; }
        public string TeamName { get; set; }
        public decimal Amount { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsWinning { get; set; }
    }

    public class DashboardStatistics
    {
        public int ActiveAuctions { get; set; }
        public int ScheduledAuctions { get; set; }
        public int PlayerCount { get; set; }
        public int SportCount { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal TotalBudget { get; set; }
        public int TeamCount { get; set; }
    }

    public class AuctionCreationRequest
    {
        public string Title { get; set; }
        public string Sport { get; set; }
        public string AccessCode { get; set; }
        public int OrganizerId { get; set; }
        public decimal SalaryCapPerTeam { get; set; }
        public decimal MinBidIncrement { get; set; }
        public int MaxSquadSize { get; set; }
        public int MinSquadSize { get; set; }
        public int TimerSeconds { get; set; }
        public int TargetTeams { get; set; }
        public DateTime? ScheduledAt { get; set; }
    }

    public class AuctionPlayer
    {
        public AuctionEvent Auction { get; set; }
        public Player Player { get; set; }
    }
}
