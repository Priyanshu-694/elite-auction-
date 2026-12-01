using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using EliteAuctions.Models;
using EliteAuctions.Services;

namespace EliteAuctions
{
    public partial class Results : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAuctions();
                BindResults();
            }
        }

        protected void AuctionFilterChanged(object sender, EventArgs e)
        {
            BindResults();
        }

        protected void btnExportLedger_Click(object sender, EventArgs e)
        {
            List<Player> players = GetResultPlayers();
            Response.Clear();
            Response.ContentType = "text/csv";
            Response.AddHeader("Content-Disposition", "attachment; filename=auction-results.csv");
            Response.Write("Lot,Player,Sport,Role,Base Price,Hammer Price,Winning Team,Sale Time,Status\r\n");
            foreach (Player player in players)
            {
                Response.Write(String.Join(",", new[]
                {
                    Csv(player.LotOrder.ToString()),
                    Csv(player.Name),
                    Csv(player.Sport),
                    Csv(player.Role),
                    Csv(player.BasePrice.ToString(System.Globalization.CultureInfo.InvariantCulture)),
                    Csv(player.CurrentBid.ToString(System.Globalization.CultureInfo.InvariantCulture)),
                    Csv(player.CurrentTeam),
                    Csv(player.SoldAt.HasValue
                        ? player.SoldAt.Value.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture)
                        : String.Empty),
                    Csv(player.Status)
                }) + "\r\n");
            }

            Response.Flush();
            Response.SuppressContent = true;
            Context.ApplicationInstance.CompleteRequest();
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

        private List<Player> GetResultPlayers()
        {
            int auctionId;
            int? selectedAuction = Int32.TryParse(ddlAuctionFilter.SelectedValue, out auctionId)
                ? (int?)auctionId
                : null;
            List<Player> players = AuctionDataService.GetPlayers(selectedAuction, null, null);
            players.RemoveAll(player => player.Status != "Sold" && player.Status != "Unsold");
            return players;
        }

        private void BindResults()
        {
            gvResults.DataSource = GetResultPlayers();
            gvResults.DataBind();
        }

        private static string Csv(string value)
        {
            return "\"" + (value ?? String.Empty).Replace("\"", "\"\"") + "\"";
        }
    }
}
