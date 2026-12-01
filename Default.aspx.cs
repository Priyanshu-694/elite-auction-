using System;
using System.Collections.Generic;
using System.Web.UI;
using EliteAuctions.Models;
using EliteAuctions.Services;

namespace EliteAuctions
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                List<string> sports = AuctionDataService.GetSports();
                rptSports.DataSource = sports;
                rptSports.DataBind();
                litSportCount.Text = sports.Count.ToString();

                AuctionEvent liveAuction = null;
                foreach (AuctionEvent auction in AuctionDataService.GetAuctions())
                {
                    if (auction.Status == "Live")
                    {
                        liveAuction = auction;
                        break;
                    }
                }

                if (liveAuction == null)
                {
                    pnlLivePreview.Visible = false;
                    litLivePreviewEmpty.Visible = true;
                    litDefaultTimer.Text = "—";
                    litSamplePurse.Text = "—";
                    return;
                }

                litDefaultTimer.Text = liveAuction.TimerSeconds + "s";
                litSamplePurse.Text = Money.FormatCompact(liveAuction.PursePerTeam);
                hplLiveRoom.NavigateUrl = "LiveAuction.aspx?auction=" + liveAuction.Id;
                Player currentPlayer = AuctionDataService.GetPlayers(liveAuction.Id, null, "On Block")
                    .Find(player => player.Status == "On Block");
                if (currentPlayer == null)
                {
                    pnlLivePreview.Visible = false;
                    litLivePreviewEmpty.Visible = true;
                    return;
                }

                litPreviewLot.Text = currentPlayer.LotOrder.ToString();
                litPreviewPlayerName.Text = Server.HtmlEncode(currentPlayer.Name);
                litPreviewSportRole.Text = Server.HtmlEncode(currentPlayer.Sport + " · " + currentPlayer.Role);
                litPreviewInitials.Text = Server.HtmlEncode(GetInitials(currentPlayer.Name));
                litPreviewBasePrice.Text = Money.Format(currentPlayer.BasePrice);
                List<BidRecord> bids = AuctionDataService.GetRecentBids(liveAuction.Id, currentPlayer.Id);
                BidRecord leadingBid = bids.Find(bid => bid.IsWinning);
                litPreviewCurrentBid.Text = Money.Format(leadingBid == null ? currentPlayer.BasePrice : leadingBid.Amount);
                litPreviewWinningTeam.Text = leadingBid == null
                    ? "No bids yet"
                    : Server.HtmlEncode(leadingBid.TeamName);
            }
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
    }
}