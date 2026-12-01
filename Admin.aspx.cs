using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.UI;
using EliteAuctions.Services;
using EliteAuctions.Models;
using System.Web.UI.WebControls;

namespace EliteAuctions
{
    public partial class Admin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                ddlAdminAuction.Items.Clear();
                foreach (AuctionEvent auction in AuctionDataService.GetAuctions())
                {
                    if (auction.Status == "Live" || auction.Status == "Paused"
                        || auction.Status == "Lobby" || auction.Status == "Scheduled")
                    {
                        ddlAdminAuction.Items.Add(new ListItem(auction.Title, auction.Id.ToString()));
                    }
                }

                if (ddlAdminAuction.Items.Count == 0)
                {
                    ddlAdminAuction.Items.Add(new ListItem("No open auctions", ""));
                    btnInsertPlayer.Enabled = false;
                }

                rptAdminBids.DataSource = AuctionDataService.GetRecentBids(null, null);
                rptAdminBids.DataBind();
                litNoAdminBids.Visible = rptAdminBids.Items.Count == 0;
                DashboardStatistics statistics = AuctionDataService.GetDashboardStatistics();
                litAdminActiveAuctions.Text = statistics.ActiveAuctions.ToString("N0");
                litAdminTeamCount.Text = statistics.TeamCount.ToString("N0");
                litAdminPlayerCount.Text = statistics.PlayerCount.ToString("N0");
            }
        }

        protected void btnInsertPlayer_Click(object sender, EventArgs e)
        {
            int auctionId;
            decimal basePrice;
            if (!Int32.TryParse(ddlAdminAuction.SelectedValue, out auctionId)
                || String.IsNullOrWhiteSpace(txtNewPlayerName.Text)
                || String.IsNullOrWhiteSpace(txtNewRole.Text)
                || !Decimal.TryParse(txtNewBasePrice.Text, out basePrice)
                || basePrice <= 0m)
            {
                ShowAlert("Enter an auction, player name, role, and positive base price.", "alert alert-danger");
                return;
            }

            try
            {
                AuctionDataService.AddPlayer(
                    auctionId,
                    txtNewPlayerName.Text.Trim(),
                    txtNewRole.Text.Trim(),
                    basePrice,
                    GetAdminUserId());
                ShowAlert("Player added to the selected auction's database queue.", "alert alert-success");
                txtNewPlayerName.Text = String.Empty;
                txtNewRole.Text = String.Empty;
            }
            catch (InvalidOperationException exception)
            {
                ShowAlert(exception.Message, "alert alert-danger");
            }
            catch (SqlException exception)
            {
                System.Diagnostics.Trace.TraceError("Adding a player from the admin console failed: {0}", exception);
                ShowAlert("The player could not be saved. Check the database connection and try again.", "alert alert-danger");
            }
        }

        protected void btnEmergencyAction_Click(object sender, EventArgs e)
        {
            int auctionId;
            if (!Int32.TryParse(ddlAdminAuction.SelectedValue, out auctionId))
            {
                ShowAlert("Select an auction before using an emergency action.", "alert alert-danger");
                return;
            }

            try
            {
                if (sender == btnPauseAuction)
                {
                    AuctionDataService.SetAuctionStatus(auctionId, "Paused", GetAdminUserId(), true);
                    ShowAlert("Auction bidding is paused.", "alert alert-warning");
                }
                else if (sender == btnResumeAuction)
                {
                    AuctionDataService.SetAuctionStatus(auctionId, "Live", GetAdminUserId(), true);
                    ShowAlert("Auction bidding is live again.", "alert alert-success");
                }
                else if (sender == btnResetCurrentLot)
                {
                    List<Player> activePlayers = AuctionDataService.GetPlayers(auctionId, null, "On Block");
                    if (activePlayers.Count == 0)
                    {
                        ShowAlert("There is no active player lot to reset.", "alert alert-warning");
                        return;
                    }

                    bool reset = AuctionDataService.ResetCurrentPlayerBids(
                        auctionId,
                        activePlayers[0].Id,
                        GetAdminUserId());
                    ShowAlert(
                        reset
                            ? "The leading bid was cleared. The bid audit history remains in the database."
                            : "There is no leading bid to clear for the active player.",
                        "alert alert-warning");
                }
            }
            catch (InvalidOperationException exception)
            {
                ShowAlert(exception.Message, "alert alert-danger");
            }
            catch (SqlException exception)
            {
                System.Diagnostics.Trace.TraceError("Auction emergency action failed: {0}", exception);
                ShowAlert("The emergency action could not be saved. Check the database connection and try again.", "alert alert-danger");
            }
        }

        private int GetAdminUserId()
        {
            int userId;
            if (!Int32.TryParse(Convert.ToString(Session["UserId"]), out userId))
            {
                throw new InvalidOperationException("Sign in as an administrator before changing auction status.");
            }

            return userId;
        }

        private void ShowAlert(string message, string cssClass)
        {
            pnlAdminAlert.Visible = true;
            pnlAdminAlert.CssClass = cssClass;
            litAdminAlert.Text = Server.HtmlEncode(message);
        }
    }
}
