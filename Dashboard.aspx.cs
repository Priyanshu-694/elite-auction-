using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using EliteAuctions.Models;
using EliteAuctions.Services;

namespace EliteAuctions
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                List<AuctionEvent> auctions = AuctionDataService.GetAuctions();
                DashboardStatistics statistics = AuctionDataService.GetDashboardStatistics();
                litActiveAuctionCount.Text = statistics.ActiveAuctions.ToString("N0");
                litScheduledAuctionCount.Text = statistics.ScheduledAuctions.ToString("N0");
                litPlayerCount.Text = statistics.PlayerCount.ToString("N0");
                litSportCount.Text = statistics.SportCount.ToString("N0");
                litTotalSpent.Text = Money.FormatCompact(statistics.TotalSpent);
                litTotalBudget.Text = Money.FormatCompact(statistics.TotalBudget);
                litTeamCount.Text = statistics.TeamCount.ToString("N0");

                rptTournaments.DataSource = auctions;
                rptTournaments.DataBind();

                rptDashboardTeams.DataSource = AuctionDataService.GetTeams(null);
                rptDashboardTeams.DataBind();

                AuctionEvent featuredAuction = auctions.Find(a => a.Status == "Live")
                    ?? auctions.Find(a => a.Status == "Lobby");
                if (featuredAuction != null)
                {
                    litLiveAuctionTitle.Text = Server.HtmlEncode(featuredAuction.Title);
                    litLiveAuctionStatus.Text = Server.HtmlEncode(featuredAuction.Status);
                    litLiveAuctionDescription.Text = Server.HtmlEncode(
                        featuredAuction.Status == "Live"
                            ? "This auction is currently accepting live bids."
                            : "This auction is open in the pre-auction lobby.");
                    hplLiveAuction.NavigateUrl = "LiveAuction.aspx?auction=" + featuredAuction.Id;
                    hplLiveAuction.Visible = featuredAuction.Status == "Live";
                    hplAuctionLobby.NavigateUrl = "AuctionLobby.aspx?code=" + Server.UrlEncode(featuredAuction.Code);
                    hplAuctionLobby.Visible = featuredAuction.Status != "Live";
                }
                else
                {
                    litLiveAuctionTitle.Text = "No live auction";
                    litLiveAuctionStatus.Text = "No live auction";
                    litLiveAuctionDescription.Text = "Create or schedule an auction to see it here.";
                    hplLiveAuction.Visible = false;
                    hplAuctionLobby.Visible = false;
                }
            }
        }
    }
}
