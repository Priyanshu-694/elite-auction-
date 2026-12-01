using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using EliteAuctions.Models;
using EliteAuctions.Services;

namespace EliteAuctions
{
    public partial class Teams : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAuctions();
                BindTeams();
            }
        }

        protected void AuctionFilterChanged(object sender, EventArgs e)
        {
            BindTeams();
        }

        private void BindAuctions()
        {
            ddlAuctionFilter.Items.Clear();
            ddlAuctionFilter.Items.Add(new ListItem("All auctions", "All"));
            foreach (AuctionEvent auction in AuctionDataService.GetAuctions())
            {
                ddlAuctionFilter.Items.Add(new ListItem(auction.Title, auction.Id.ToString()));
            }
        }

        private void BindTeams()
        {
            int auctionId;
            int? selectedAuction = Int32.TryParse(ddlAuctionFilter.SelectedValue, out auctionId)
                ? (int?)auctionId
                : null;
            List<Team> teams = AuctionDataService.GetTeams(selectedAuction);
            rptTeamsList.DataSource = teams;
            rptTeamsList.DataBind();
            litNoTeams.Visible = teams.Count == 0;
        }
    }
}
