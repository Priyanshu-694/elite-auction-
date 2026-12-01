using System;
using System.Collections.Generic;
using System.Web.UI;
using EliteAuctions.Models;
using EliteAuctions.Services;

namespace EliteAuctions
{
    public partial class AuctionOutcome : Page
    {
        public string OutcomeStatus { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int auctionId;
                int playerId;
                if (!Int32.TryParse(Request.QueryString["auction"], out auctionId)
                    || !Int32.TryParse(Request.QueryString["playerId"], out playerId))
                {
                    ShowError("The auction result could not be identified.");
                    return;
                }

                List<Player> players = AuctionDataService.GetPlayers(auctionId, null, null);
                Player player = players.Find(item => item.Id == playerId);
                if (player == null || (player.Status != "Sold" && player.Status != "Unsold"))
                {
                    ShowError("This player does not have a completed auction result.");
                    return;
                }

                OutcomeStatus = player.Status;
                litOutcomeStatus.Text = Server.HtmlEncode(player.Status.ToUpperInvariant());
                litPlayerName.Text = Server.HtmlEncode(player.Name);
                litLotAndRole.Text = "Lot #" + player.LotOrder + " · " + Server.HtmlEncode(player.Role);
                litAvatarInitials.Text = Server.HtmlEncode(GetInitials(player.Name));
                litWinningFranchise.Text = player.Status == "Sold"
                    ? Server.HtmlEncode(player.CurrentTeam)
                    : "No winning team";
                litFinalPrice.Text = player.Status == "Sold"
                    ? Money.Format(player.CurrentBid)
                    : "₹0 (Unsold)";
                litPurseImpact.Text = player.Status == "Sold"
                    ? "Deducted from " + Server.HtmlEncode(player.CurrentTeam) + " budget"
                    : "No purse was deducted";
                pnlOutcome.Visible = true;
            }
        }

        private void ShowError(string message)
        {
            pnlOutcomeError.Visible = true;
            litOutcomeError.Text = Server.HtmlEncode(message);
            pnlOutcome.Visible = false;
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
