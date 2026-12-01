using System;
using System.Collections.Generic;
using System.Web.UI;
using EliteAuctions.Services;

namespace EliteAuctions
{
    public partial class Players : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindFilters();
                BindPlayers();
            }
        }

        protected void FilterChanged(object sender, EventArgs e)
        {
            BindPlayers();
        }

        private void BindPlayers()
        {
            int auctionId;
            int? selectedAuction = Int32.TryParse(ddlAuctionFilter.SelectedValue, out auctionId)
                ? (int?)auctionId
                : null;
            string sport = ddlSportFilter.SelectedValue == "All" ? null : ddlSportFilter.SelectedValue;
            string status = ddlStatusFilter.SelectedValue == "All" ? null : ddlStatusFilter.SelectedValue;
            List<EliteAuctions.Models.Player> players = AuctionDataService.GetPlayers(selectedAuction, sport, status);
            litTotalPool.Text = players.Count.ToString("N0");
            gvPlayers.DataSource = players;
            gvPlayers.DataBind();
        }

        private void BindFilters()
        {
            ddlAuctionFilter.Items.Clear();
            ddlAuctionFilter.Items.Add(new System.Web.UI.WebControls.ListItem("All auctions", "All"));
            foreach (EliteAuctions.Models.AuctionEvent auction in AuctionDataService.GetAuctions())
            {
                ddlAuctionFilter.Items.Add(new System.Web.UI.WebControls.ListItem(auction.Title, auction.Id.ToString()));
            }

            ddlSportFilter.Items.Clear();
            ddlSportFilter.Items.Add(new System.Web.UI.WebControls.ListItem("All disciplines", "All"));
            foreach (string sport in AuctionDataService.GetSports())
            {
                ddlSportFilter.Items.Add(new System.Web.UI.WebControls.ListItem(sport, sport));
            }

            ddlStatusFilter.Items.Clear();
            ddlStatusFilter.Items.Add(new System.Web.UI.WebControls.ListItem("All statuses", "All"));
            foreach (string status in AuctionDataService.GetPlayerStatuses())
            {
                ddlStatusFilter.Items.Add(new System.Web.UI.WebControls.ListItem(status, status));
            }
        }
    }
}
