using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using EliteAuctions.Models;
using EliteAuctions.Services;

namespace EliteAuctions
{
    public partial class BidValidation : Page
    {
        public bool IsValidBid { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlAuctionTest.Items.Clear();
                foreach (AuctionEvent auction in AuctionDataService.GetAuctions())
                {
                    if (auction.Status == "Live")
                    {
                        ddlAuctionTest.Items.Add(new ListItem(auction.Title, auction.Id.ToString()));
                    }
                }

                if (ddlAuctionTest.Items.Count == 0)
                {
                    ddlAuctionTest.Items.Add(new ListItem("No live auctions", ""));
                }

                BindAuctionOptions();
            }
        }

        protected void AuctionChanged(object sender, EventArgs e)
        {
            BindAuctionOptions();
        }

        protected void btnTestValidation_Click(object sender, EventArgs e)
        {
            int auctionId;
            int playerId;
            int teamId;
            int bidderId;
            decimal bidAmount;
            if (!Int32.TryParse(ddlAuctionTest.SelectedValue, out auctionId)
                || !Int32.TryParse(ddlPlayerTest.SelectedValue, out playerId)
                || !Int32.TryParse(ddlTeamTest.SelectedValue, out teamId)
                || !Int32.TryParse(Convert.ToString(Session["UserId"]), out bidderId)
                || !Decimal.TryParse(txtSimulatedBid.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out bidAmount)
                || bidAmount <= 0m)
            {
                ShowResult(false, "Select an active auction, player, and team, and enter a positive bid amount.");
                return;
            }

            bool canBidForAnyTeam = Session["UserRole"] != null
                && Session["UserRole"].ToString() == "Admin";
            string validationMessage = AuctionDataService.ValidateBid(
                auctionId, playerId, teamId, bidAmount, bidderId, canBidForAnyTeam);
            ShowResult(validationMessage == null,
                validationMessage ?? "Bid passes the current auction, increment, purse, and squad-reserve checks.");
        }

        private void BindAuctionOptions()
        {
            int auctionId;
            if (!Int32.TryParse(ddlAuctionTest.SelectedValue, out auctionId))
            {
                ddlTeamTest.Items.Clear();
                ddlPlayerTest.Items.Clear();
                btnTestValidation.Enabled = false;
                ShowResult(false, "No live auction is currently available to validate a bid.");
                return;
            }

            ddlTeamTest.Items.Clear();
            bool canBidForAnyTeam = Session["UserRole"] != null
                && Session["UserRole"].ToString() == "Admin";
            int currentTeamId;
            bool hasCurrentTeam = Int32.TryParse(Convert.ToString(Session["TeamId"]), out currentTeamId);
            foreach (Team team in AuctionDataService.GetTeams(auctionId))
            {
                if (!canBidForAnyTeam && (!hasCurrentTeam || team.Id != currentTeamId))
                {
                    continue;
                }

                ddlTeamTest.Items.Add(new ListItem(
                    team.Name + " (Remaining: " + Money.Format(team.RemainingBudget) + ")",
                    team.Id.ToString()));
            }

            ddlPlayerTest.Items.Clear();
            foreach (Player player in AuctionDataService.GetPlayers(auctionId, null, "On Block"))
            {
                ddlPlayerTest.Items.Add(new ListItem(
                    player.Name + " - " + player.Role,
                    player.Id.ToString()));
                if (String.IsNullOrWhiteSpace(txtSimulatedBid.Text))
                {
                    txtSimulatedBid.Text = player.BasePrice.ToString(CultureInfo.InvariantCulture);
                }
            }

            btnTestValidation.Enabled = ddlTeamTest.Items.Count > 0 && ddlPlayerTest.Items.Count > 0;
            if (ddlTeamTest.Items.Count == 0 || ddlPlayerTest.Items.Count == 0)
            {
                ShowResult(false, "This auction needs a registered team and an active player lot before a bid can be tested.");
            }
        }

        private void ShowResult(bool isValid, string message)
        {
            IsValidBid = isValid;
            litValidationExplanation.Text = Server.HtmlEncode(message);
            pnlValidationResult.Visible = true;
        }
    }
}
