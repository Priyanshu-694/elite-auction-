using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using EliteAuctions.Models;
using EliteAuctions.Services;

namespace EliteAuctions
{
    public partial class LiveAuction : Page
    {
        private int CurrentAuctionId
        {
            get { return ViewState["CurrentAuctionId"] != null ? (int)ViewState["CurrentAuctionId"] : 0; }
            set { ViewState["CurrentAuctionId"] = value; }
        }

        private int CurrentPlayerId
        {
            get { return ViewState["CurrentPlayerId"] != null ? (int)ViewState["CurrentPlayerId"] : 0; }
            set { ViewState["CurrentPlayerId"] = value; }
        }

        private decimal CurrentBidAmount
        {
            get { return ViewState["CurrentBidAmount"] != null ? (decimal)ViewState["CurrentBidAmount"] : 0m; }
            set { ViewState["CurrentBidAmount"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int auctionId;
                AuctionEvent auction = Int32.TryParse(Request.QueryString["auction"], out auctionId)
                    ? AuctionDataService.GetAuctionById(auctionId)
                    : null;

                if (auction == null && Session["AuctionId"] != null
                    && Int32.TryParse(Session["AuctionId"].ToString(), out auctionId))
                {
                    auction = AuctionDataService.GetAuctionById(auctionId);
                }

                if (auction == null)
                {
                    foreach (AuctionEvent candidate in AuctionDataService.GetAuctions())
                    {
                        if (candidate.Status == "Live")
                        {
                            auction = candidate;
                            break;
                        }
                    }
                }

                if (auction == null || auction.Status != "Live")
                {
                    ShowError(auction == null
                        ? "There is no live auction. Open an auction lobby and launch a room first."
                        : "This auction is not accepting bids. Check its current status in the lobby.");
                    return;
                }

                CurrentAuctionId = auction.Id;
                Session["AuctionId"] = auction.Id;
                litAuctionTitle.Text = Server.HtmlEncode(auction.Title);
                litTeamCount.Text = auction.TotalTeams.ToString();
                litTimerSeconds.Text = auction.TimerSeconds.ToString();
                btnBidRaiseMinimum.Text = "+ " + Money.Format(auction.MinBidIncrement) + " Raise";
                btnBidRaiseDouble.Text = "+ " + Money.Format(auction.MinBidIncrement * 2m) + " Raise";
                pnlAuctioneerActions.Visible = IsAuctionManager(auction);

                Player activePlayer = AuctionDataService.EnsureCurrentPlayer(auction.Id);
                if (activePlayer == null)
                {
                    ShowError("This auction has no players left to put up for bidding.");
                    return;
                }

                CurrentPlayerId = activePlayer.Id;
                BindLiveData(activePlayer);
                pnlLiveContent.Visible = true;
            }
        }

        private void BindLiveData(Player activePlayer)
        {
            List<Team> teams = AuctionDataService.GetTeams(CurrentAuctionId);
            int currentTeamId;
            bool canBidForAnyTeam = Session["UserRole"] != null
                && Session["UserRole"].ToString() == "Admin";
            if (!canBidForAnyTeam)
            {
                if (!Int32.TryParse(Convert.ToString(Session["TeamId"]), out currentTeamId))
                {
                    teams.Clear();
                }
                else
                {
                    teams.RemoveAll(team => team.Id != currentTeamId);
                }
            }

            ddlActiveBiddingTeam.Items.Clear();
            foreach (Team team in teams)
            {
                ddlActiveBiddingTeam.Items.Add(new ListItem(
                    team.Name + " (Remaining: " + Money.Format(team.RemainingBudget) + ")",
                    team.Id.ToString()));
            }

            ddlActiveBiddingTeam.Enabled = teams.Count > 0;
            btnBidRaiseMinimum.Enabled = teams.Count > 0;
            btnBidRaiseDouble.Enabled = teams.Count > 0;

            List<BidRecord> bids = AuctionDataService.GetRecentBids(CurrentAuctionId, activePlayer.Id);
            BidRecord leadingBid = bids.Find(bid => bid.IsWinning);
            CurrentBidAmount = leadingBid == null ? activePlayer.BasePrice : leadingBid.Amount;

            litLotNumber.Text = activePlayer.LotOrder.ToString();
            litPlayerName.Text = Server.HtmlEncode(activePlayer.Name);
            litPlayerInitials.Text = Server.HtmlEncode(GetInitials(activePlayer.Name));
            litPlayerSportRole.Text = Server.HtmlEncode(activePlayer.Sport + " · " + activePlayer.Role);
            litPlayerStats.Text = Server.HtmlEncode(activePlayer.Stats);
            litCurrentBid.Text = Money.Format(CurrentBidAmount);
            litWinningTeam.Text = leadingBid == null
                ? "No bids yet"
                : Server.HtmlEncode(leadingBid.TeamName);

            rptLiveTeams.DataSource = teams;
            rptLiveTeams.DataBind();
            rptBidHistory.DataSource = bids;
            rptBidHistory.DataBind();
        }

        protected void btnBidRaiseMinimum_Click(object sender, EventArgs e)
        {
            PlaceBid(1m);
        }

        protected void btnBidRaiseDouble_Click(object sender, EventArgs e)
        {
            PlaceBid(2m);
        }

        private void PlaceBid(decimal incrementMultiplier)
        {
            int teamId;
            int bidderId;
            if (CurrentAuctionId <= 0 || CurrentPlayerId <= 0
                || !Int32.TryParse(ddlActiveBiddingTeam.SelectedValue, out teamId)
                || !Int32.TryParse(Convert.ToString(Session["UserId"]), out bidderId))
            {
                ShowBidError("Sign in and select your registered team before placing a bid.");
                return;
            }

            try
            {
                AuctionEvent auction = AuctionDataService.GetAuctionById(CurrentAuctionId);
                Player activePlayer = AuctionDataService.GetPlayers(CurrentAuctionId, null, "On Block")
                    .Find(player => player.Id == CurrentPlayerId);
                if (auction == null || auction.Status != "Live" || activePlayer == null)
                {
                    ShowBidError("The live lot has changed. Refresh the auction before bidding again.");
                    return;
                }

                bool canBidForAnyTeam = Session["UserRole"] != null
                    && Session["UserRole"].ToString() == "Admin";
                AuctionDataService.PlaceBid(
                    CurrentAuctionId,
                    CurrentPlayerId,
                    teamId,
                    activePlayer.CurrentBid + auction.MinBidIncrement * incrementMultiplier,
                    bidderId,
                    canBidForAnyTeam);
                pnlBidAlert.Visible = true;
                pnlBidAlert.CssClass = "alert alert-success";
                litBidAlertText.Text = "Bid recorded successfully.";
                Player currentPlayer = AuctionDataService.GetPlayers(CurrentAuctionId, null, null)
                    .Find(player => player.Id == CurrentPlayerId);
                if (currentPlayer != null)
                {
                    BindLiveData(currentPlayer);
                }
            }
            catch (InvalidOperationException exception)
            {
                ShowBidError(exception.Message);
            }
        }

        protected void btnHammerSold_Click(object sender, EventArgs e)
        {
            SettleCurrentPlayer(true);
        }

        protected void btnPassUnsold_Click(object sender, EventArgs e)
        {
            SettleCurrentPlayer(false);
        }

        private void SettleCurrentPlayer(bool sold)
        {
            if (CurrentAuctionId <= 0 || CurrentPlayerId <= 0)
            {
                ShowBidError("There is no active player to settle.");
                return;
            }

            try
            {
                AuctionEvent auction = AuctionDataService.GetAuctionById(CurrentAuctionId);
                if (auction == null || !IsAuctionManager(auction))
                {
                    ShowBidError("Only the auction organizer or an administrator can settle a player.");
                    return;
                }

                int actorId;
                if (!Int32.TryParse(Convert.ToString(Session["UserId"]), out actorId))
                {
                    ShowBidError("Sign in before settling a player.");
                    return;
                }

                bool actingAsAdministrator = Convert.ToString(Session["UserRole"]) == "Admin";
                AuctionDataService.SettleCurrentPlayer(
                    CurrentAuctionId,
                    CurrentPlayerId,
                    sold,
                    actorId,
                    actingAsAdministrator);
                Response.Redirect(
                    "AuctionOutcome.aspx?auction=" + CurrentAuctionId + "&playerId=" + CurrentPlayerId);
            }
            catch (InvalidOperationException exception)
            {
                ShowBidError(exception.Message);
            }
        }

        private bool IsAuctionManager(AuctionEvent auction)
        {
            if (auction == null)
            {
                return false;
            }

            if (Convert.ToString(Session["UserRole"]) == "Admin")
            {
                return true;
            }

            int userId;
            return Int32.TryParse(Convert.ToString(Session["UserId"]), out userId)
                && userId == auction.OrganizerId;
        }

        private void ShowError(string message)
        {
            litLiveError.Text = Server.HtmlEncode(message);
            pnlLiveError.Visible = true;
            pnlLiveContent.Visible = false;
        }

        private static string GetInitials(string name)
        {
            if (String.IsNullOrWhiteSpace(name))
            {
                return "?";
            }

            string[] parts = name.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 1
                ? parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)
                : parts[0].Substring(0, 1);
        }

        private void ShowBidError(string message)
        {
            pnlBidAlert.Visible = true;
            pnlBidAlert.CssClass = "alert alert-danger";
            litBidAlertText.Text = Server.HtmlEncode(message);
        }
    }
}
