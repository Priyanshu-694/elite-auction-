using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using EliteAuctions.Models;
using EliteAuctions.Services;

namespace EliteAuctions
{
    public partial class Budget : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlAuctionFilter.Items.Clear();
                ddlAuctionFilter.Items.Add(new ListItem("All auctions", "All"));
                foreach (AuctionEvent auction in AuctionDataService.GetAuctions())
                {
                    ddlAuctionFilter.Items.Add(new ListItem(auction.Title, auction.Id.ToString()));
                }

                BindBudget();
            }
        }

        protected void AuctionFilterChanged(object sender, EventArgs e)
        {
            BindBudget();
        }

        private void BindBudget()
        {
            int auctionId;
            int? selectedAuction = Int32.TryParse(ddlAuctionFilter.SelectedValue, out auctionId)
                ? (int?)auctionId
                : null;
            List<Team> teams = AuctionDataService.GetTeams(selectedAuction);
            decimal totalBudget = 0m;
            decimal totalSpent = 0m;
            foreach (Team team in teams)
            {
                totalBudget += team.TotalBudget;
                totalSpent += team.SpentBudget;
            }

            decimal remaining = totalBudget - totalSpent;
            decimal spentPercent = totalBudget > 0m ? totalSpent / totalBudget * 100m : 0m;
            litTotalPurse.Text = Money.FormatCompact(totalBudget);
            litSpentPurse.Text = Money.FormatCompact(totalSpent);
            litRemainingPurse.Text = Money.FormatCompact(remaining);
            litSpentPercent.Text = spentPercent.ToString("0.##") + "%";
            litTeamCount.Text = teams.Count.ToString("N0");
            gvBudget.DataSource = teams;
            gvBudget.DataBind();
        }
    }
}
